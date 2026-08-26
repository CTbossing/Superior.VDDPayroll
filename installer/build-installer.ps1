<#
.SYNOPSIS
    Publishes PayrollPH (self-contained win-x64) and compiles the setup .exe.

.DESCRIPTION
    1. Runs `dotnet publish` with the FolderProfile publish profile.
    2. Locates the Inno Setup 6 compiler (ISCC.exe).
    3. Compiles installer\PayrollPH.iss into installer\Output\PayrollPH-Setup-<version>.exe

.PARAMETER Version
    Version stamped into the installer and output filename. Default: 1.0.0

.PARAMETER Configuration
    Build configuration. Default: Release

.PARAMETER SkipPublish
    Skip `dotnet publish` and reuse an existing publish output.

.EXAMPLE
    .\build-installer.ps1
    .\build-installer.ps1 -Version 1.2.0
    .\build-installer.ps1 -SkipPublish
#>
[CmdletBinding()]
param(
    [string]$Version = "1.0.0",
    [string]$Configuration = "Release",
    [switch]$SkipPublish
)

$ErrorActionPreference = 'Stop'

$root       = Split-Path -Parent $MyInvocation.MyCommand.Path      # ...\installer
$repo       = Split-Path -Parent $root                             # repo root
$proj       = Join-Path $repo "PayrollPH.Winforms\PayrollPH.Winforms.csproj"
$publishDir = Join-Path $repo "PayrollPH.Winforms\bin\$Configuration\net10.0-windows\publish\win-x64"
$iss        = Join-Path $root "PayrollPH.iss"

function Find-ISCC {
    $candidates = @(
        (Join-Path $env:LOCALAPPDATA "Programs\Inno Setup 6\ISCC.exe"),
        (Join-Path ${env:ProgramFiles(x86)} "Inno Setup 6\ISCC.exe"),
        (Join-Path $env:ProgramFiles "Inno Setup 6\ISCC.exe")
    )
    foreach ($c in $candidates) { if (Test-Path $c) { return $c } }
    $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }
    throw "ISCC.exe (Inno Setup 6 compiler) not found. Install it with: winget install JRSoftware.InnoSetup"
}

if (-not $SkipPublish) {
    Write-Host "==> Publishing $Configuration (self-contained win-x64)..." -ForegroundColor Cyan
    dotnet publish $proj -c $Configuration -p:PublishProfile=FolderProfile --nologo
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed (exit $LASTEXITCODE)." }
}

if (-not (Test-Path (Join-Path $publishDir "PayrollPH.Winforms.exe"))) {
    throw "Publish output not found at:`n  $publishDir`nRun the script without -SkipPublish first."
}

$iscc = Find-ISCC
Write-Host "==> Compiling installer with:`n    $iscc" -ForegroundColor Cyan
& $iscc "/DMyAppVersion=$Version" "/DPublishDir=$publishDir" $iss
if ($LASTEXITCODE -ne 0) { throw "ISCC failed (exit $LASTEXITCODE)." }

$out = Join-Path $root "Output\PayrollPH-Setup-$Version.exe"
Write-Host ""
Write-Host "==> Installer created:" -ForegroundColor Green
Write-Host "    $out"
