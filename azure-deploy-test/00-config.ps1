# ============================================================
# HD Scheduler - NEW Azure Account Test Deployment
# Central configuration (dot-source this from other scripts)
# ============================================================
# This file holds every setting for the NEW, separate deployment.
# It does NOT touch the existing hds-dev-* resources or the old
# subscription. Edit values here if you want different names.
# ============================================================

# ---- New Azure account / subscription ----
$AzureUser       = "ensatelearning@gmail.com"
$TenantId        = "bc771e28-fb7f-4dab-b6b0-621393a2b4bd"   # ensatelearninggmail.onmicrosoft.com
$SubscriptionId  = "bf63bf6c-c223-4cfa-b381-b0e25997147c"

# ---- Region ----
# App Service + SQL go to Central India. Azure Static Web Apps is
# not offered in Central India, so its (metadata) region is East Asia
# the closest SWA region to India. Content is served globally via CDN.
$Location        = "centralindia"
$SwaLocation     = "eastasia"
# App Service F1 (Free) Linux plans are rejected in Central India on this
# subscription ("Plan with requested features is not supported in current
# region"), so the App Service Plan + Web App go to the nearest region that
# reliably provisions F1 Linux. SQL stays in $Location; SWA stays in $SwaLocation.
# On subscription bf63bf6c-... Southeast Asia has an F1 quota of 0
# ("Operation cannot be completed without additional quota"). East Asia
# accepts F1 but is Hong Kong, where Google's Gemini API refuses calls
# ("User location is not supported for the API use"), which breaks the AI
# assistant. South India accepts F1 and is served by Gemini.
$AppLocation     = "southindia"

# ---- Resource group (NEW, separate from EnsateBlogRG) ----
$ResourceGroup   = "HDSchedulerTestRG"

# ---- Resource names (hds-test-* so they never collide with hds-dev-*) ----
$AppServicePlan  = "hds-test-plan-2"       # South India (the first plan, hds-test-plan, was East Asia)
# "hds-test-api" is globally taken by the earlier talipot.in deployment, so this
# subscription uses a suffixed name.
$WebAppName      = "hds-test-api-ngx6lu"   # -> https://hds-test-api-ngx6lu.azurewebsites.net
$StaticWebApp    = "hds-test-frontend"
$DatabaseName    = "hds-test-db"

# SQL Server logical name must be GLOBALLY unique. A random suffix is
# generated once and cached in .deployment-state.json so every script
# uses the same server name.
$SqlAdminUser    = "hdstestadmin"
$SqlAdminPassword= "HdsTest@2026!"          # change if you like (>=8 chars, complexity required)

# ---- Minimal / free SKUs (online testing only) ----
$AppPlanSku      = "F1"                      # Free App Service tier  ($0)
$SwaSku          = "Free"                    # Free Static Web Apps    ($0)
# SQL uses the Azure SQL Database free offer (serverless, auto-pause).
# Pass -UseBasicTier to create-infrastructure to fall back to Basic (~$5/mo).

# ------------------------------------------------------------
# State file: remembers the globally-unique SQL server name
# ------------------------------------------------------------
$StateFile = Join-Path $PSScriptRoot ".deployment-state.json"

function Get-SqlServerName {
    if (Test-Path $StateFile) {
        $state = Get-Content $StateFile -Raw | ConvertFrom-Json
        if ($state.SqlServerName) { return $state.SqlServerName }
    }
    $suffix = -join ((48..57) + (97..122) | Get-Random -Count 6 | ForEach-Object {[char]$_})
    $name = "hds-test-sql-$suffix"
    @{ SqlServerName = $name } | ConvertTo-Json | Set-Content $StateFile
    return $name
}

$SqlServerName   = Get-SqlServerName
$SqlServerFqdn   = "$SqlServerName.database.windows.net"

# Connection string used by the API (also written to the Web App settings)
$ConnectionString = "Server=tcp:$SqlServerFqdn,1433;Initial Catalog=$DatabaseName;Persist Security Info=False;User ID=$SqlAdminUser;Password=$SqlAdminPassword;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=60;"

# ------------------------------------------------------------
# Local copy of the test database (backup / restore, steps 07-09)
# ------------------------------------------------------------
# The default local SQL Server instance (Windows auth). LocalDB on this
# machine is SQL 2016, too old to import an Azure SQL .bacpac, so the
# full local instance (SQL 2019) is used instead.
$LocalSqlServer  = "localhost"
$LocalDatabase   = "HDSchedulerTest"
$BackupDir       = Join-Path $PSScriptRoot "backups"   # .bacpac files (gitignored)

# sqlcmd connection arguments for the Azure test DB, or the local copy.
function Get-SqlcmdTarget([switch]$Local) {
    if ($Local) { return @('-S', $LocalSqlServer, '-E', '-C', '-d', $LocalDatabase) }
    return @('-S', $SqlServerFqdn, '-U', $SqlAdminUser, '-P', $SqlAdminPassword, '-d', $DatabaseName)
}

function Write-Header($text) {
    Write-Host ""
    Write-Host "=====================================================" -ForegroundColor Cyan
    Write-Host $text -ForegroundColor Cyan
    Write-Host "=====================================================" -ForegroundColor Cyan
}

function Assert-LastExit($msg) {
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  [ERROR] $msg" -ForegroundColor Red
        exit 1
    }
}
