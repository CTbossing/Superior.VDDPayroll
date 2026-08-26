# PayrollPH Installer

Builds a single self-contained Windows setup executable
(`PayrollPH-Setup-<version>.exe`) using [Inno Setup 6](https://jrsoftware.org/isinfo.php).

## What the installer does

- Installs the self-contained app (no .NET runtime required on the target PC)
  into `C:\Program Files\PayrollPH`.
- Creates Start Menu shortcuts (app, "Setup PayrollPH Database", uninstaller)
  and an optional Desktop icon.
- **Detects SQL Server Express.** If the `SQLEXPRESS` instance is missing, it can
  download and silently install **SQL Server 2022 Express** (default instance
  name `SQLEXPRESS`, matching `appsettings.json`).
- **Creates/updates the `PayrollPH` database** by running
  `Database/Create/01_CreateDatabase.sql`. The script is idempotent, so this is
  safe to run repeatedly.

The database steps are optional checkboxes on a wizard page and both are on by
default (SQL install only when the instance is not already present).

## Prerequisites (build machine only)

- .NET 10 SDK (`dotnet`)
- Inno Setup 6 — install with:
  ```bash
  winget install JRSoftware.InnoSetup
  ```

## Build

From the repo root:

```bash
powershell -ExecutionPolicy Bypass -File installer/build-installer.ps1
```

Options:

```bash
# stamp a version (also used in the output filename)
powershell -ExecutionPolicy Bypass -File installer/build-installer.ps1 -Version 1.2.0

# reuse an existing publish instead of rebuilding
powershell -ExecutionPolicy Bypass -File installer/build-installer.ps1 -SkipPublish
```

Output: `installer/Output/PayrollPH-Setup-<version>.exe`

## Files

| File | Purpose |
| --- | --- |
| `PayrollPH.iss` | Inno Setup script (files, shortcuts, SQL/DB logic). |
| `SetupDatabase.ps1` | Runs the SQL create script via `System.Data.SqlClient` (no `sqlcmd` needed). Split-on-`GO` batch execution with connect retry. |
| `build-installer.ps1` | Publishes the app and compiles the installer. |

## Notes / requirements on the target PC

- **64-bit Windows 10 or later.** The app is published for `win-x64`.
- **Admin rights** are required (Program Files + SQL Server install).
- Installing SQL Server Express needs an **internet connection** and can take
  several minutes.
- The connection string in `appsettings.json` points at
  `Server=.\SQLEXPRESS;Database=PayrollPH;Trusted_Connection=True`. To target a
  different server, edit `appsettings.json` in the install folder (requires admin)
  and re-run "Setup PayrollPH Database" from the Start Menu with a matching
  `-Server` value.
- The SQL Server Express download URL is defined at the top of `PayrollPH.iss`
  (`SqlExpressUrl`). Update it there if Microsoft changes the link.
