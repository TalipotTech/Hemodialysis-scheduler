# ============================================================
# Step 3 - Create schema + seed data in the new Azure SQL DB
# ============================================================
# Requires sqlcmd:  winget install Microsoft.SqlServerCommandLineTools
# Runs the SQL Server scripts from ..\Database\SqlServer in order, then the
# two AI migrations from ..\Backend\Migrations.
# ============================================================
. "$PSScriptRoot\00-config.ps1"

Write-Header "Step 3: Initialise database $DatabaseName"

$sqlDir = Join-Path $PSScriptRoot "..\Database\SqlServer"
if (-not (Test-Path $sqlDir)) {
    Write-Host "  [ERROR] Cannot find $sqlDir" -ForegroundColor Red
    exit 1
}

# Run in filename order: 01_CreateSchema, 02_SeedData, 03_*, 04_*
$scripts = @(Get-ChildItem -Path $sqlDir -Filter *.sql | Sort-Object Name)

# The AI assistant's tables (AISettings, AIUsageLogs, AIFeatureSuggestions,
# AutocompleteCache) are NOT in ..\Database\SqlServer - they live in the
# backend's own migrations folder. Without them every /api/ai/* call returns
# 500 and the assistant silently produces no answer. Both are idempotent.
$aiDir = Join-Path $PSScriptRoot "..\Backend\Migrations"
foreach ($name in @("001_AI_Integration.sql", "002_AI_Feature_Suggestions.sql")) {
    $path = Join-Path $aiDir $name
    if (Test-Path $path) { $scripts += Get-Item $path }
    else { Write-Host "  [WARN] AI migration not found: $path" -ForegroundColor Yellow }
}

if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) {
    Write-Host "  [ERROR] sqlcmd not found. Install it with:" -ForegroundColor Red
    Write-Host "          winget install Microsoft.SqlServerCommandLineTools" -ForegroundColor Yellow
    exit 1
}

foreach ($s in $scripts) {
    Write-Host "  Running $($s.Name)..." -ForegroundColor Gray

    # Azure SQL Database rejects "USE [db]" (Msg 40508) - you cannot switch
    # databases on a single connection. The shared schema scripts begin with
    # "USE [hds-dev-db];" for on-prem use, but here sqlcmd already connects
    # directly to $DatabaseName. Strip USE lines into a temp copy so the
    # original (shared) .sql files are never modified.
    $tmp = Join-Path $env:TEMP "hdstest_$($s.Name)"
    (Get-Content $s.FullName) | Where-Object { $_ -notmatch '^\s*USE\s+\[' } | Set-Content -Path $tmp -Encoding utf8

    # Serverless free-tier DBs can be slow to accept the first connection
    # (resume/scale). sqlcmd's default login timeout is only a few seconds,
    # so use -l 60 and retry a few times before giving up.
    $sqlExit = 1
    for ($attempt = 1; $attempt -le 4; $attempt++) {
        sqlcmd -S $SqlServerFqdn -U $SqlAdminUser -P $SqlAdminPassword -d $DatabaseName -l 60 -b -i $tmp
        $sqlExit = $LASTEXITCODE
        if ($sqlExit -eq 0) { break }
        Write-Host "    [retry $attempt/4] connection/login failed, waiting 20s for the serverless DB to wake..." -ForegroundColor Yellow
        Start-Sleep -Seconds 20
    }
    Remove-Item -Force $tmp -ErrorAction SilentlyContinue
    if ($sqlExit -ne 0) {
        Write-Host "  [ERROR] $($s.Name) failed. If this is a 'firewall' error, add your IP:" -ForegroundColor Red
        Write-Host "    az sql server firewall-rule create --resource-group $ResourceGroup --server $SqlServerName --name MyIP --start-ip-address <YOUR_IP> --end-ip-address <YOUR_IP>" -ForegroundColor Yellow
        exit 1
    }
    Write-Host "    [OK] $($s.Name)" -ForegroundColor Green
}

Write-Header "Database initialised"
Write-Host "Default logins (change after testing):" -ForegroundColor White
Write-Host "  admin / Admin@123   |   doctor1 / Doctor@123   |   nurse1 / Nurse@123" -ForegroundColor Gray
Write-Host ""
Write-Host "Next: .\04-deploy-backend.ps1" -ForegroundColor Cyan
