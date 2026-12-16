# ============================================================
# Step 8 (on demand) - Back up the Azure test DB to this machine
# ============================================================
# 1. Exports the Azure test database (schema + ALL data) to
#    backups\<db>-<timestamp>.bacpac with sqlpackage.
# 2. Refreshes the local copy ($LocalDatabase on $LocalSqlServer) from
#    that file, so the data can be browsed/queried locally and is safe
#    if the Azure subscription runs out of credit or is deleted.
#
# Usage:
#   .\08-backup-database.ps1               # export + refresh local copy
#   .\08-backup-database.ps1 -NoLocalCopy  # only write the .bacpac
#
# The Azure database is only READ. The local copy is REPLACED by the
# new backup (older .bacpac files are kept in backups\).
# Requires sqlpackage:  dotnet tool install -g microsoft.sqlpackage
# ============================================================
param(
    [switch]$NoLocalCopy
)

. "$PSScriptRoot\00-config.ps1"

Write-Header "Step 8: Back up $DatabaseName ($SqlServerName) -> local"

if (-not (Get-Command sqlpackage -ErrorAction SilentlyContinue)) {
    Write-Host "  [ERROR] sqlpackage not found. Install it with:" -ForegroundColor Red
    Write-Host "          dotnet tool install -g microsoft.sqlpackage" -ForegroundColor Yellow
    exit 1
}

if (-not (Test-Path $BackupDir)) { New-Item -ItemType Directory -Path $BackupDir | Out-Null }
$bacpac = Join-Path $BackupDir ("{0}-{1}.bacpac" -f $DatabaseName, (Get-Date -Format 'yyyyMMdd-HHmmss'))

Write-Host "Exporting Azure database (a paused serverless DB takes ~1 min to wake)..." -ForegroundColor Yellow
sqlpackage /Action:Export `
    /SourceServerName:$SqlServerFqdn /SourceDatabaseName:$DatabaseName `
    /SourceUser:$SqlAdminUser /SourcePassword:$SqlAdminPassword `
    /SourceTimeout:120 /TargetFile:$bacpac /Quiet:True
Assert-LastExit "sqlpackage export failed."
Write-Host ("  [OK] {0} ({1:N0} KB)" -f $bacpac, ((Get-Item $bacpac).Length / 1KB)) -ForegroundColor Green

if ($NoLocalCopy) {
    Write-Host "Skipped the local copy (-NoLocalCopy)." -ForegroundColor Gray
    exit 0
}

# The local copy is a mirror of the latest backup, so replace it without asking.
& "$PSScriptRoot\09-restore-database.ps1" -Local -BacpacFile $bacpac -Force
Assert-LastExit "Backup file was written, but refreshing the local copy failed."
