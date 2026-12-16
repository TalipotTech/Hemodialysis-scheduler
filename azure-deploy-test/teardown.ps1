# ============================================================
# Delete the ENTIRE test deployment to stop all spend.
# Only touches the new HDSchedulerTestRG - never the existing
# EnsateBlogRG / hds-dev-* resources.
# ============================================================
. "$PSScriptRoot\00-config.ps1"

Write-Header "Teardown: delete $ResourceGroup"
Write-Host "This deletes ALL resources in $ResourceGroup (API, SWA, SQL server + db)." -ForegroundColor Yellow
$confirm = Read-Host "Type the resource group name to confirm"
if ($confirm -ne $ResourceGroup) {
    Write-Host "  Cancelled (name did not match)." -ForegroundColor Red
    exit 0
}

az group delete --name $ResourceGroup --yes --no-wait
Write-Host "  [OK] Deletion started (runs in background)." -ForegroundColor Green
Write-Host "  Tip: delete .deployment-state.json if you want a fresh SQL server name next time." -ForegroundColor Gray
