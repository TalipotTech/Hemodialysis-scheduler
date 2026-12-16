# ============================================================
# Step 4 - Build & deploy the .NET 8 API to the new Web App
# ============================================================
# Also registers the new Static Web App origin with the API's CORS
# allow-list (via the Cors__AllowedOrigins__0 app setting, which the
# updated Program.cs reads ADDITIVELY - existing deployment unaffected).
# ============================================================
. "$PSScriptRoot\00-config.ps1"

Write-Header "Step 4: Deploy Backend API -> $WebAppName"

$backend = Resolve-Path (Join-Path $PSScriptRoot "..\Backend")
Push-Location $backend
try {
    $publishDir = Join-Path $backend "publish-test"
    if (Test-Path $publishDir) { Remove-Item -Recurse -Force $publishDir }

    Write-Host "Building (Release)..." -ForegroundColor Yellow
    dotnet publish -c Release -o $publishDir
    Assert-LastExit "dotnet publish failed."

    $zip = Join-Path $backend "deploy-test.zip"
    if (Test-Path $zip) { Remove-Item -Force $zip }
    Compress-Archive -Path (Join-Path $publishDir "*") -DestinationPath $zip -Force

    Write-Host "Deploying zip to Azure..." -ForegroundColor Yellow
    az webapp deploy `
        --resource-group $ResourceGroup --name $WebAppName `
        --src-path $zip --type zip | Out-Null
    Assert-LastExit "az webapp deploy failed."

    Remove-Item -Force $zip
    Remove-Item -Recurse -Force $publishDir
}
finally {
    Pop-Location
}

# --- Allow the new Static Web App origin through CORS (additive) ---
$swaHost = az staticwebapp show --name $StaticWebApp --resource-group $ResourceGroup --query "defaultHostname" -o tsv
if ($swaHost) {
    Write-Host "Registering CORS origin https://$swaHost ..." -ForegroundColor Yellow
    az webapp config appsettings set `
        --name $WebAppName --resource-group $ResourceGroup `
        --settings "Cors__AllowedOrigins__0=https://$swaHost" | Out-Null
    Write-Host "  [OK] CORS origin added" -ForegroundColor Green
}

Write-Header "Backend deployed"
Write-Host "API:     https://$WebAppName.azurewebsites.net" -ForegroundColor White
Write-Host "Swagger: https://$WebAppName.azurewebsites.net/swagger" -ForegroundColor White
Write-Host ""
Write-Host "Note: F1 (free) plan apps cold-start slowly and pause after idle - the" -ForegroundColor Gray
Write-Host "      first request may take 30-60s. Fine for testing." -ForegroundColor Gray
Write-Host ""
Write-Host "Next: .\05-deploy-frontend.ps1" -ForegroundColor Cyan
