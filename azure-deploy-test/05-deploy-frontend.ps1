# ============================================================
# Step 5 - Build & deploy the Angular frontend to the new SWA
# ============================================================
# NON-DESTRUCTIVE: the production build normally points at the OLD
# API (src/environments/environment.ts -> hds-dev-api). This script
# temporarily rewrites that file to the NEW API URL, builds, then
# RESTORES the original file so the existing deployment is unchanged.
# Requires the SWA CLI:  npm install -g @azure/static-web-apps-cli
# ============================================================
. "$PSScriptRoot\00-config.ps1"

Write-Header "Step 5: Deploy Frontend -> $StaticWebApp"

$apiUrl = "https://$WebAppName.azurewebsites.net"
$frontend = Resolve-Path (Join-Path $PSScriptRoot "..\Frontend\hd-scheduler-app")
$envFile  = Join-Path $frontend "src\environments\environment.ts"
$backup   = "$envFile.bak-test"

if (-not (Get-Command swa -ErrorAction SilentlyContinue)) {
    Write-Host "  [ERROR] SWA CLI not found. Install with:" -ForegroundColor Red
    Write-Host "          npm install -g @azure/static-web-apps-cli" -ForegroundColor Yellow
    exit 1
}

# Get deployment token for the new Static Web App
Write-Host "Getting deployment token..." -ForegroundColor Yellow
$token = az staticwebapp secrets list --name $StaticWebApp --resource-group $ResourceGroup --query "properties.apiKey" -o tsv
if ([string]::IsNullOrEmpty($token)) {
    Write-Host "  [ERROR] Could not get deployment token. Does $StaticWebApp exist?" -ForegroundColor Red
    exit 1
}

Push-Location $frontend
try {
    # 1. Back up + rewrite environment.ts to point at the NEW API
    Copy-Item $envFile $backup -Force
    @"
export const environment = {
  production: true,
  apiUrl: '$apiUrl'
};
"@ | Set-Content -Path $envFile -Encoding utf8
    Write-Host "  [OK] environment.ts -> $apiUrl (original backed up)" -ForegroundColor Green

    # 2. Install deps if missing
    if (-not (Test-Path "node_modules")) {
        Write-Host "Installing npm dependencies..." -ForegroundColor Yellow
        npm install
        Assert-LastExit "npm install failed."
    }

    # 3. Production build
    Write-Host "Building Angular (production)..." -ForegroundColor Yellow
    npm run build -- --configuration production
    Assert-LastExit "Angular build failed."

    $dist = Join-Path $frontend "dist\hd-scheduler-app\browser"
    if (-not (Test-Path (Join-Path $dist "index.html"))) {
        Write-Host "  [ERROR] Build output not found at $dist" -ForegroundColor Red
        exit 1
    }

    # 4. Deploy
    Write-Host "Deploying to Static Web App..." -ForegroundColor Yellow
    swa deploy $dist --deployment-token $token --env production --no-use-keychain
    Assert-LastExit "swa deploy failed."
}
finally {
    # 5. ALWAYS restore the original environment.ts
    if (Test-Path $backup) {
        Move-Item $backup $envFile -Force
        Write-Host "  [OK] Restored original environment.ts" -ForegroundColor Green
    }
    Pop-Location
}

$swaHost = az staticwebapp show --name $StaticWebApp --resource-group $ResourceGroup --query "defaultHostname" -o tsv
Write-Header "Frontend deployed"
Write-Host "Open your app: https://$swaHost" -ForegroundColor White
Write-Host "Login: admin / Admin@123" -ForegroundColor Gray
Write-Host ""
Write-Host "Next: .\06-fix-password-hashes.ps1   (logins return 401 until this runs)" -ForegroundColor Cyan
