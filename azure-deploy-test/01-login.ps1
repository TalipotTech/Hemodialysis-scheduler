# ============================================================
# Step 1 - Log into the NEW Azure account and select subscription
# ============================================================
. "$PSScriptRoot\00-config.ps1"

Write-Header "Step 1: Azure login (new account)"

Write-Host "Signing in as $AzureUser (tenant $TenantId)..." -ForegroundColor Yellow
Write-Host "A browser window will open - sign in with the new account." -ForegroundColor Gray
az login --tenant $TenantId | Out-Null
Assert-LastExit "az login failed."

Write-Host "Selecting subscription $SubscriptionId ..." -ForegroundColor Yellow
az account set --subscription $SubscriptionId
Assert-LastExit "Could not select the subscription. Check the ID/permissions."

# Confirm we are on the right account
$acct = az account show --query "{name:name, id:id, user:user.name}" -o json | ConvertFrom-Json
Write-Host "  [OK] Active subscription: $($acct.name) ($($acct.id))" -ForegroundColor Green
Write-Host "  [OK] Signed in as:        $($acct.user)" -ForegroundColor Green

if ($acct.id -ne $SubscriptionId) {
    Write-Host "  [ERROR] Active subscription does not match the configured one. Aborting." -ForegroundColor Red
    exit 1
}

# Make sure the resource providers we need are registered (free, idempotent)
Write-Host "Registering resource providers (if needed)..." -ForegroundColor Yellow
foreach ($rp in @("Microsoft.Web", "Microsoft.Sql", "Microsoft.Storage")) {
    az provider register --namespace $rp --wait 2>$null | Out-Null
    Write-Host "  [OK] $rp" -ForegroundColor Green
}

Write-Host ""
Write-Host "Login complete. Next: .\02-create-infrastructure.ps1" -ForegroundColor Cyan
