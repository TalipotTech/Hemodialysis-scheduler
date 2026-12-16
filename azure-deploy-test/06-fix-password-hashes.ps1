# ============================================================
# Step 6 - Replace the placeholder password hashes (TEST DB ONLY)
# ============================================================
# 02_SeedData.sql / 03_UpdatePasswordHashes.sql ship fake, non-BCrypt
# hashes, so every default account returns 401. This asks the deployed
# API for real BCrypt hashes (GET /api/auth/generate-hash/{password},
# the same library it verifies with) and writes them to the Users table
# of the test database. The shared .sql files are NOT modified.
# Run after 04-deploy-backend.ps1.
# ============================================================
. "$PSScriptRoot\00-config.ps1"

Write-Header "Step 6: Apply real password hashes -> $DatabaseName"

$api = "https://$WebAppName.azurewebsites.net"
$accounts = @(
    @{ u = "admin";   p = "Admin@123"  },
    @{ u = "hod";     p = "Hod@123"    },
    @{ u = "doctor1"; p = "Doctor@123" },
    @{ u = "nurse1";  p = "Nurse@123"  },
    @{ u = "tech1";   p = "Tech@123"   }
)

foreach ($a in $accounts) {
    $h = (Invoke-RestMethod "$api/api/auth/generate-hash/$([uri]::EscapeDataString($a.p))" -TimeoutSec 120).hash
    if ($h -notmatch '^\$2[aby]\$\d\d\$.{53}$') {
        Write-Host "  [ERROR] API did not return a BCrypt hash for $($a.u)." -ForegroundColor Red
        exit 1
    }
    # -x: do not treat $(...) as sqlcmd variables
    sqlcmd -S $SqlServerFqdn -U $SqlAdminUser -P $SqlAdminPassword -d $DatabaseName -l 60 -b -x `
        -Q "UPDATE Users SET PasswordHash='$h' WHERE Username='$($a.u)';"
    Assert-LastExit "Could not update the hash for $($a.u)."
    Write-Host "  [OK] $($a.u)" -ForegroundColor Green
}
