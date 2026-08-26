; ============================================================================
;  PayrollPH - Inno Setup installer script
;  Produces a single self-contained setup .exe that:
;    * installs the published (self-contained) app into Program Files
;    * creates Start Menu / optional Desktop shortcuts and an uninstaller
;    * optionally downloads + installs SQL Server Express (instance SQLEXPRESS)
;    * optionally creates/updates the PayrollPH database
;
;  Build with:  installer\build-installer.ps1   (recommended)
;  or manually: ISCC.exe /DMyAppVersion=1.0.0 installer\PayrollPH.iss
; ============================================================================

; ---- Overridable defines (passed in by build-installer.ps1 via /D) ---------
#ifndef MyAppVersion
  #define MyAppVersion "1.0.0"
#endif
#ifndef PublishDir
  #define PublishDir "..\PayrollPH.Winforms\bin\Release\net10.0-windows\publish\win-x64"
#endif

#define MyAppName      "PayrollPH"
#define MyAppPublisher "PayrollPH"
#define MyAppExeName   "PayrollPH.Winforms.exe"

; Direct download of the SQL Server 2022 Express installer bootstrapper.
; If this link ever changes, update it here (or pass /DSqlExpressUrl=...).
#ifndef SqlExpressUrl
  #define SqlExpressUrl "https://download.microsoft.com/download/5/1/4/5145fe04-4d30-4b85-b0d1-39533663a2f1/SQL2022-SSEI-Expr.exe"
#endif

[Setup]
; NOTE: keep AppId stable across versions so upgrades replace in place.
AppId={{8F2A6E14-3B7C-4D59-9E21-6C5B4A3F2D10}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
SetupIconFile=..\PayrollPH.Winforms\app.ico
WizardImageFile=WizardImage.bmp
WizardSmallImageFile=WizardSmallImage.bmp
UninstallDisplayIcon={app}\{#MyAppExeName}
OutputDir=Output
OutputBaseFilename=PayrollPH-Setup-{#MyAppVersion}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
; The app is published self-contained for win-x64, so require 64-bit Windows.
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
; Admin is required to write to Program Files and to install SQL Server Express.
PrivilegesRequired=admin

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; The entire self-contained publish output.
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion
; Database setup helper + create script (kept in {app}\Database for re-runs).
Source: "SetupDatabase.ps1"; DestDir: "{app}\Database"; Flags: ignoreversion
Source: "..\Database\Create\01_CreateDatabase.sql"; DestDir: "{app}\Database"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Setup {#MyAppName} Database"; Filename: "powershell.exe"; Parameters: "-NoProfile -ExecutionPolicy Bypass -File ""{app}\Database\SetupDatabase.ps1"" -Server "".\SQLEXPRESS"" -ScriptPath ""{app}\Database\01_CreateDatabase.sql"""; Comment: "Create or update the PayrollPH database on .\SQLEXPRESS"
; No Start Menu uninstaller shortcut (avoids accidental uninstall);
; uninstall stays available via Windows "Apps & features" / Control Panel.
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

; ============================================================================
[Code]
var
  DbPage: TInputOptionWizardPage;
  DownloadPage: TDownloadWizardPage;

{ True if a SQL Server instance named SQLEXPRESS is registered on this machine. }
function SqlExpressInstalled(): Boolean;
var
  Value: String;
begin
  Result :=
    RegQueryStringValue(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL', 'SQLEXPRESS', Value) or
    RegQueryStringValue(HKLM32, 'SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL', 'SQLEXPRESS', Value);
end;

procedure InitializeWizard();
begin
  DbPage := CreateInputOptionPage(wpSelectTasks,
    'Database Setup',
    'Configure SQL Server Express and the PayrollPH database',
    'PayrollPH stores its data in a SQL Server database named ''PayrollPH'' on the ''.\SQLEXPRESS'' instance.' + #13#10 + #13#10 +
    'Select what the installer should set up. Installing SQL Server Express requires an internet connection and can take several minutes.',
    False, False);
  DbPage.Add('Download and install SQL Server Express (only if not already present)');
  DbPage.Add('Create or update the PayrollPH database after installation');

  { Sensible defaults: only offer to install SQL if it is missing; always
    offer to (idempotently) create the database. }
  DbPage.Values[0] := not SqlExpressInstalled();
  DbPage.Values[1] := True;

  DownloadPage := CreateDownloadPage(
    'Downloading SQL Server Express',
    'Please wait while the SQL Server Express installer is downloaded...', nil);
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;

  { When leaving the Database Setup page, download the SQL Express bootstrapper
    if the user asked for it and it is not already installed. }
  if (CurPageID = DbPage.ID) and DbPage.Values[0] and (not SqlExpressInstalled()) then
  begin
    DownloadPage.Clear;
    DownloadPage.Add('{#SqlExpressUrl}', 'SQL2022-SSEI-Expr.exe', '');
    DownloadPage.Show;
    try
      try
        DownloadPage.Download;
        Result := True;
      except
        if DownloadPage.AbortedByUser then
        begin
          Log('SQL Express download aborted by user.');
          Result := False;
        end
        else
        begin
          SuppressibleMsgBox(
            'Could not download SQL Server Express:' + #13#10 + AddPeriod(GetExceptionMessage) + #13#10 + #13#10 +
            'Setup will continue, but you will need to install SQL Server Express manually.',
            mbError, MB_OK, IDOK);
          Result := True;
        end;
      end;
    finally
      DownloadPage.Hide;
    end;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  ResultCode: Integer;
  SseiPath: String;
  PsArgs: String;
begin
  if CurStep <> ssPostInstall then
    Exit;

  { 1) Install SQL Server Express if requested and not already present. }
  if DbPage.Values[0] and (not SqlExpressInstalled()) then
  begin
    SseiPath := ExpandConstant('{tmp}\SQL2022-SSEI-Expr.exe');
    if FileExists(SseiPath) then
    begin
      WizardForm.StatusLabel.Caption := 'Installing SQL Server Express (this can take several minutes)...';
      WizardForm.Refresh;
      { A quiet Basic install creates the default instance named SQLEXPRESS. }
      if not Exec(SseiPath,
           '/ACTION=Install /QUIET /HIDEPROGRESSBAR /IACCEPTSQLSERVERLICENSETERMS',
           '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
        SuppressibleMsgBox(
          'Could not start the SQL Server Express installer.' + #13#10 +
          'You can install it manually and then run "Setup PayrollPH Database" from the Start Menu.',
          mbError, MB_OK, IDOK)
      else if ResultCode <> 0 then
        SuppressibleMsgBox(
          Format('SQL Server Express setup returned code %d.', [ResultCode]) + #13#10 +
          'The database step below may fail until SQL Server is installed correctly.',
          mbInformation, MB_OK, IDOK);
    end;
  end;

  { 2) Create / update the PayrollPH database (idempotent). }
  if DbPage.Values[1] then
  begin
    WizardForm.StatusLabel.Caption := 'Setting up the PayrollPH database...';
    WizardForm.Refresh;
    PsArgs :=
      '-NoProfile -ExecutionPolicy Bypass -File "' + ExpandConstant('{app}\Database\SetupDatabase.ps1') + '"' +
      ' -Server ".\SQLEXPRESS"' +
      ' -ScriptPath "' + ExpandConstant('{app}\Database\01_CreateDatabase.sql') + '"';
    if not Exec('powershell.exe', PsArgs, '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
      SuppressibleMsgBox(
        'Could not run the database setup script.' + #13#10 +
        'You can run "Setup PayrollPH Database" from the Start Menu after installation.',
        mbError, MB_OK, IDOK)
    else if ResultCode <> 0 then
      SuppressibleMsgBox(
        Format('Database setup finished with code %d.', [ResultCode]) + #13#10 +
        'You can re-run it later from the Start Menu ("Setup PayrollPH Database").',
        mbInformation, MB_OK, IDOK);
  end;
end;
