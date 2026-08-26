<#
.SYNOPSIS
    Creates or updates the PayrollPH database on a SQL Server instance.

.DESCRIPTION
    Runs a .sql script (default: 01_CreateDatabase.sql) against SQL Server using
    the System.Data.SqlClient provider that ships with the Windows .NET Framework,
    so no sqlcmd / SqlServer PowerShell module is required.

    The script is split into batches on lines containing only "GO" (the SSMS /
    sqlcmd batch separator) and each batch is executed on a single shared
    connection, so "USE <db>" statements carry across batches.

    Safe to run repeatedly: 01_CreateDatabase.sql is written to be idempotent.

.PARAMETER Server
    SQL Server instance. Default: .\SQLEXPRESS

.PARAMETER ScriptPath
    Path to the .sql create script. Required.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File SetupDatabase.ps1 `
        -Server ".\SQLEXPRESS" -ScriptPath ".\01_CreateDatabase.sql"
#>
#Requires -Version 5.0
[CmdletBinding()]
param(
    [string]$Server = ".\SQLEXPRESS",
    [Parameter(Mandatory = $true)][string]$ScriptPath,
    [string]$Database = "master",
    [int]$ConnectRetrySeconds = 90
)

$ErrorActionPreference = 'Stop'

function Write-Info($m) { Write-Host "[PayrollPH DB] $m" }

if (-not (Test-Path -LiteralPath $ScriptPath)) {
    Write-Error "SQL script not found: $ScriptPath"
    exit 2
}

# System.Data.SqlClient lives in System.Data.dll (present on every Windows machine).
Add-Type -AssemblyName System.Data | Out-Null

$connString = "Server=$Server;Database=$Database;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5;"

# SQL Server may have just been installed/started, so retry the initial connect.
$deadline = (Get-Date).AddSeconds($ConnectRetrySeconds)
$conn = $null
Write-Info "Connecting to '$Server' ..."
while ($true) {
    try {
        $conn = New-Object System.Data.SqlClient.SqlConnection $connString
        $conn.Open()
        break
    }
    catch {
        if ($conn) { $conn.Dispose(); $conn = $null }
        if ((Get-Date) -ge $deadline) {
            Write-Error "Could not connect to SQL Server at '$Server' within $ConnectRetrySeconds seconds. $($_.Exception.Message)"
            exit 3
        }
        Start-Sleep -Seconds 3
    }
}
Write-Info "Connected."

try {
    $sql = Get-Content -LiteralPath $ScriptPath -Raw

    # Split into batches on lines that contain only GO (case-insensitive).
    # The trailing \r? is required because the script uses CRLF line endings:
    # in .NET multiline mode $ matches before \n, i.e. *after* the \r.
    $batches = [System.Text.RegularExpressions.Regex]::Split($sql, '(?im)^[\t ]*GO[\t ]*\r?$')

    $executed = 0
    foreach ($batch in $batches) {
        if ([string]::IsNullOrWhiteSpace($batch)) { continue }
        $cmd = $conn.CreateCommand()
        try {
            $cmd.CommandText = $batch
            $cmd.CommandTimeout = 300
            [void]$cmd.ExecuteNonQuery()
            $executed++
        }
        finally {
            $cmd.Dispose()
        }
    }

    Write-Info "Executed $executed batch(es). The PayrollPH database is ready."
    exit 0
}
catch {
    Write-Error "Database setup failed: $($_.Exception.Message)"
    exit 4
}
finally {
    if ($conn) { $conn.Close(); $conn.Dispose() }
}
