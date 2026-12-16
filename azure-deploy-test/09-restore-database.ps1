# ============================================================
# Step 9 (on demand) - Restore a backup (.bacpac) into a database
# ============================================================
# Restores schema + data from a .bacpac written by 08-backup-database.ps1.
#
#   Target = Azure test DB (default)   -> $DatabaseName on $SqlServerFqdn
#   Target = local copy (-Local)       -> $LocalDatabase on $LocalSqlServer
#
# Usage:
#   .\09-restore-database.ps1                       # latest backup -> Azure
#   .\09-restore-database.ps1 -BacpacFile <path>    # a specific backup
#   .\09-restore-database.ps1 -Local                # latest backup -> local copy
#
# MOVING TO A NEW SUBSCRIPTION (credits used up / subscription deleted):
#   1. Point 00-config.ps1 at the new subscription, delete
#      .deployment-state.json                        (see README)
#   2. .\01-login.ps1 ; .\02-create-infrastructure.ps1
#   3. .\09-restore-database.ps1      <- INSTEAD of 03-init-database.ps1
#   4. .\04-deploy-backend.ps1 ; .\05-deploy-frontend.ps1
#   (06 is not needed: the backup already holds the real password hashes.)
#
# DESTRUCTIVE: a .bacpac can only be imported into an EMPTY database. If
# the target already has tables, everything in it is deleted first - you
# are asked to confirm unless -Force is given.
# Requires sqlpackage:  dotnet tool install -g microsoft.sqlpackage
# ============================================================
param(
    [string]$BacpacFile,   # default: newest file in backups\
    [switch]$Local,        # restore into the local copy instead of Azure
    [switch]$Force         # do not ask before wiping a non-empty target
)

. "$PSScriptRoot\00-config.ps1"

if (-not (Get-Command sqlpackage -ErrorAction SilentlyContinue)) {
    Write-Host "  [ERROR] sqlpackage not found. Install it with:" -ForegroundColor Red
    Write-Host "          dotnet tool install -g microsoft.sqlpackage" -ForegroundColor Yellow
    exit 1
}

if (-not $BacpacFile) {
    $latest = Get-ChildItem -Path $BackupDir -Filter *.bacpac -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not $latest) {
        Write-Host "  [ERROR] No .bacpac found in $BackupDir. Run .\08-backup-database.ps1 first." -ForegroundColor Red
        exit 1
    }
    $BacpacFile = $latest.FullName
}
if (-not (Test-Path $BacpacFile)) {
    Write-Host "  [ERROR] Backup file not found: $BacpacFile" -ForegroundColor Red
    exit 1
}
$BacpacFile = (Resolve-Path $BacpacFile).Path

$where = if ($Local) { "$LocalSqlServer / $LocalDatabase (local)" } else { "$SqlServerFqdn / $DatabaseName (Azure)" }
Write-Header "Step 9: Restore backup -> $where"
Write-Host "Backup file: $BacpacFile" -ForegroundColor Gray

function Confirm-Wipe($what) {
    if ($Force) { return }
    Write-Host "  $what already contains data. ALL of it will be deleted and replaced by the backup." -ForegroundColor Yellow
    $answer = Read-Host "  Type YES to continue"
    if ($answer -cne 'YES') {
        Write-Host "  Cancelled - nothing was changed." -ForegroundColor Gray
        exit 1
    }
}

if ($Local) {
    # ---- Local copy: drop the database if it exists, then import (creates it) ----
    $exists = sqlcmd -S $LocalSqlServer -E -C -l 30 -b -h -1 -W -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.databases WHERE name = N'$LocalDatabase';"
    Assert-LastExit "Could not connect to the local SQL Server ($LocalSqlServer)."
    if ([int]("$exists".Trim()) -gt 0) {
        Confirm-Wipe "Local database [$LocalDatabase]"
        Write-Host "Dropping existing local database [$LocalDatabase]..." -ForegroundColor Yellow
        sqlcmd -S $LocalSqlServer -E -C -l 30 -b -Q "ALTER DATABASE [$LocalDatabase] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$LocalDatabase];"
        Assert-LastExit "Could not drop the local database."
    }
    Write-Host "Importing into local database [$LocalDatabase]..." -ForegroundColor Yellow
    sqlpackage /Action:Import /SourceFile:$BacpacFile `
        /TargetServerName:$LocalSqlServer /TargetDatabaseName:$LocalDatabase `
        /TargetTrustServerCertificate:True /Quiet:True
    Assert-LastExit "sqlpackage import (local) failed."
}
else {
    # ---- Azure: keep the database itself (and its free-offer settings), empty it, import ----
    $target = Get-SqlcmdTarget
    $count = $null
    for ($attempt = 1; $attempt -le 4; $attempt++) {
        $count = sqlcmd @target -l 60 -b -h -1 -W -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.objects WHERE is_ms_shipped = 0 AND type IN ('U','V','P','FN','IF','TF');"
        if ($LASTEXITCODE -eq 0) { break }
        Write-Host "    [retry $attempt/4] waiting 20s for the serverless DB to wake..." -ForegroundColor Yellow
        Start-Sleep -Seconds 20
    }
    Assert-LastExit "Could not connect to $SqlServerFqdn. Has 02-create-infrastructure.ps1 been run (and is your IP in the firewall)?"

    if ([int]("$count".Trim()) -gt 0) {
        Confirm-Wipe "Azure database [$DatabaseName] on $SqlServerName"
        Write-Host "Emptying [$DatabaseName] (dropping all tables, views, procedures, functions)..." -ForegroundColor Yellow
        sqlcmd @target -l 60 -b -I -x -i (Join-Path $PSScriptRoot "drop-all-objects.sql")
        Assert-LastExit "Could not empty the Azure database."
    }

    Write-Host "Importing into Azure database [$DatabaseName] (can take a few minutes)..." -ForegroundColor Yellow
    sqlpackage /Action:Import /SourceFile:$BacpacFile `
        /TargetServerName:$SqlServerFqdn /TargetDatabaseName:$DatabaseName `
        /TargetUser:$SqlAdminUser /TargetPassword:$SqlAdminPassword `
        /TargetTimeout:120 /Quiet:True
    Assert-LastExit "sqlpackage import (Azure) failed."
}

# ---- Show what landed ----
$check = @"
SET NOCOUNT ON;
SELECT t.name AS [Table], SUM(p.rows) AS [Rows]
FROM sys.tables t JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0,1)
GROUP BY t.name ORDER BY t.name;
"@
$target = Get-SqlcmdTarget -Local:$Local
sqlcmd @target -l 60 -b -W -Q $check
Assert-LastExit "Restore finished, but the row-count check failed."
Write-Host "  [OK] Restored into $where" -ForegroundColor Green
