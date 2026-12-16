# ============================================================
# Step 2 - Create the MINIMAL Azure infrastructure (new RG)
# ============================================================
#   Resource Group     : HDSchedulerTestRG          (NEW, isolated)
#   SQL Server + DB     : free serverless offer  ($0, auto-pause)
#                         or Basic (~$5/mo) with -UseBasicTier
#   App Service Plan    : F1 Free Linux          ($0)
#   Web App (API)       : DOTNETCORE:8.0
#   Static Web App      : Free SKU               ($0)
# ============================================================
param(
    [switch]$UseBasicTier   # fall back to SQL Basic (~$5/mo) if the free offer is unavailable/used
)

. "$PSScriptRoot\00-config.ps1"

Write-Header "Step 2: Create infrastructure (region: $Location)"
Write-Host "Resource group : $ResourceGroup" -ForegroundColor Gray
Write-Host "SQL server     : $SqlServerName" -ForegroundColor Gray
Write-Host "Database       : $DatabaseName" -ForegroundColor Gray
Write-Host "App plan / app : $AppServicePlan ($AppPlanSku, $AppLocation) / $WebAppName" -ForegroundColor Gray
Write-Host "Static web app : $StaticWebApp ($SwaSku, $SwaLocation)" -ForegroundColor Gray
Write-Host ""

# --- 0. Resource group ---
Write-Host "[1/6] Resource group..." -ForegroundColor Yellow
az group create --name $ResourceGroup --location $Location | Out-Null
Assert-LastExit "Could not create resource group."
Write-Host "  [OK] $ResourceGroup" -ForegroundColor Green

# --- 1. SQL logical server ---
Write-Host "[2/6] SQL Server..." -ForegroundColor Yellow
$exists = az sql server show --name $SqlServerName --resource-group $ResourceGroup 2>$null
if (-not $exists) {
    az sql server create `
        --name $SqlServerName `
        --resource-group $ResourceGroup `
        --location $Location `
        --admin-user $SqlAdminUser `
        --admin-password $SqlAdminPassword | Out-Null
    Assert-LastExit "Could not create SQL Server."
    Write-Host "  [OK] $SqlServerName created" -ForegroundColor Green
} else {
    Write-Host "  [OK] $SqlServerName already exists" -ForegroundColor Green
}

# --- 2. Firewall: allow Azure services + your current public IP ---
Write-Host "[3/6] SQL firewall rules..." -ForegroundColor Yellow
az sql server firewall-rule create `
    --resource-group $ResourceGroup --server $SqlServerName `
    --name "AllowAzureServices" `
    --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0 | Out-Null
try {
    $myIp = (Invoke-WebRequest -Uri "https://api.ipify.org" -UseBasicParsing).Content.Trim()
    az sql server firewall-rule create `
        --resource-group $ResourceGroup --server $SqlServerName `
        --name "MyDevMachine" `
        --start-ip-address $myIp --end-ip-address $myIp | Out-Null
    Write-Host "  [OK] Allowed Azure services + your IP ($myIp)" -ForegroundColor Green
} catch {
    Write-Host "  [WARN] Could not auto-detect your public IP. Add it manually before running 03-init-database.ps1." -ForegroundColor Yellow
}

# --- 3. SQL database ---
Write-Host "[4/6] SQL Database..." -ForegroundColor Yellow
$dbExists = az sql db show --name $DatabaseName --server $SqlServerName --resource-group $ResourceGroup 2>$null
if (-not $dbExists) {
    if ($UseBasicTier) {
        Write-Host "  Creating Basic tier database (~`$5/month)..." -ForegroundColor Gray
        az sql db create `
            --resource-group $ResourceGroup --server $SqlServerName --name $DatabaseName `
            --service-objective Basic --max-size 2GB --backup-storage-redundancy Local | Out-Null
        Assert-LastExit "Could not create Basic database."
    } else {
        Write-Host "  Creating FREE serverless database (Azure SQL free offer, auto-pause)..." -ForegroundColor Gray
        az sql db create `
            --resource-group $ResourceGroup --server $SqlServerName --name $DatabaseName `
            --edition GeneralPurpose --compute-model Serverless --family Gen5 --capacity 2 `
            --use-free-limit --free-limit-exhaustion-behavior AutoPause `
            --backup-storage-redundancy Local 2>$null
        if ($LASTEXITCODE -ne 0) {
            Write-Host "  [WARN] Free offer unavailable (already used on this subscription, or CLI too old)." -ForegroundColor Yellow
            Write-Host "         Falling back to Basic tier (~`$5/month)..." -ForegroundColor Yellow
            az sql db create `
                --resource-group $ResourceGroup --server $SqlServerName --name $DatabaseName `
                --service-objective Basic --max-size 2GB --backup-storage-redundancy Local | Out-Null
            Assert-LastExit "Could not create database (Basic fallback also failed)."
        }
    }
    Write-Host "  [OK] $DatabaseName created" -ForegroundColor Green
} else {
    Write-Host "  [OK] $DatabaseName already exists" -ForegroundColor Green
}

# --- 4. App Service Plan (F1 Free, Linux) ---
Write-Host "[5/6] App Service Plan ($AppPlanSku)..." -ForegroundColor Yellow
$planExists = az appservice plan show --name $AppServicePlan --resource-group $ResourceGroup 2>$null
if (-not $planExists) {
    az appservice plan create `
        --name $AppServicePlan --resource-group $ResourceGroup `
        --location $AppLocation --is-linux --sku $AppPlanSku | Out-Null
    Assert-LastExit "Could not create App Service Plan."
    Write-Host "  [OK] $AppServicePlan created" -ForegroundColor Green
} else {
    Write-Host "  [OK] $AppServicePlan already exists" -ForegroundColor Green
}

# --- 5. Web App + config ---
Write-Host "[6/6] Web App + Static Web App..." -ForegroundColor Yellow
$webExists = az webapp show --name $WebAppName --resource-group $ResourceGroup 2>$null
if (-not $webExists) {
    az webapp create `
        --name $WebAppName --resource-group $ResourceGroup `
        --plan $AppServicePlan --runtime "DOTNETCORE:10.0" | Out-Null
    Assert-LastExit "Could not create Web App (the name may be taken globally - edit `$WebAppName in 00-config.ps1)."
    # 'az webapp create' no longer offers DOTNETCORE:8.0 ("Linux Runtime
    # 'DOTNETCORE|8.0' is not supported"), so create on 10.0 and then pin the
    # runtime image back to .NET 8, which the API targets.
    az webapp config set `
        --name $WebAppName --resource-group $ResourceGroup `
        --linux-fx-version '"DOTNETCORE|8.0"' | Out-Null
    Assert-LastExit "Could not pin the Web App runtime to DOTNETCORE|8.0."
    Write-Host "  [OK] $WebAppName created" -ForegroundColor Green
} else {
    Write-Host "  [OK] $WebAppName already exists" -ForegroundColor Green
}

# Connection string (mapped to ConnectionStrings:DefaultConnection at runtime)
az webapp config connection-string set `
    --name $WebAppName --resource-group $ResourceGroup `
    --connection-string-type SQLAzure `
    --settings DefaultConnection="$ConnectionString" | Out-Null
# Run in Production environment so Swagger stays available and config is stable
az webapp config appsettings set `
    --name $WebAppName --resource-group $ResourceGroup `
    --settings ASPNETCORE_ENVIRONMENT=Production | Out-Null
Write-Host "  [OK] Connection string + app settings configured" -ForegroundColor Green

# --- Static Web App (Free) ---
$swaExists = az staticwebapp show --name $StaticWebApp --resource-group $ResourceGroup 2>$null
if (-not $swaExists) {
    az staticwebapp create `
        --name $StaticWebApp --resource-group $ResourceGroup `
        --location $SwaLocation --sku $SwaSku | Out-Null
    Assert-LastExit "Could not create Static Web App."
    Write-Host "  [OK] $StaticWebApp created" -ForegroundColor Green
} else {
    Write-Host "  [OK] $StaticWebApp already exists" -ForegroundColor Green
}

Write-Header "Infrastructure ready"
$swaHost = az staticwebapp show --name $StaticWebApp --resource-group $ResourceGroup --query "defaultHostname" -o tsv
Write-Host "API (Web App) : https://$WebAppName.azurewebsites.net" -ForegroundColor White
Write-Host "Swagger       : https://$WebAppName.azurewebsites.net/swagger" -ForegroundColor White
Write-Host "Frontend (SWA): https://$swaHost" -ForegroundColor White
Write-Host "SQL FQDN      : $SqlServerFqdn" -ForegroundColor White
Write-Host ""
Write-Host "Next: .\03-init-database.ps1   (needs sqlcmd installed)" -ForegroundColor Cyan
