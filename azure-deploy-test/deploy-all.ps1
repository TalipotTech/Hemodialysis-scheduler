# ============================================================
# One-shot orchestrator: runs steps 1 -> 6 in order.
# Usage:
#   .\deploy-all.ps1               # free SQL offer (default)
#   .\deploy-all.ps1 -UseBasicTier # Basic SQL (~$5/mo) fallback
# ============================================================
param([switch]$UseBasicTier)

$ErrorActionPreference = "Stop"
$here = $PSScriptRoot

& "$here\01-login.ps1"
if ($UseBasicTier) { & "$here\02-create-infrastructure.ps1" -UseBasicTier } else { & "$here\02-create-infrastructure.ps1" }
& "$here\03-init-database.ps1"
& "$here\04-deploy-backend.ps1"
& "$here\05-deploy-frontend.ps1"
# Needs the API from step 4 to be live (it generates the BCrypt hashes).
& "$here\06-fix-password-hashes.ps1"

Write-Host ""
Write-Host "ALL DONE. See the printed Frontend URL above to test online." -ForegroundColor Green
