# ============================================================
# Step 7 (optional) - Load sample test data + reset session dates
# ============================================================
# 1. Runs test-data.sql: 10 sample patients + 10 HD sessions. Rows that
#    already exist are left alone, so this is safe to re-run.
# 2. Resets those 10 sample sessions (ScheduleID 1-10) so they show as
#    ACTIVE on the schedule for the chosen day: sets SessionDate, clears
#    the discharged / moved-to-history flags and the treatment times.
#    Sessions you created yourself (ScheduleID > 10) are not touched.
#
# Usage:
#   .\07-load-test-data.ps1                    # Azure test DB, today
#   .\07-load-test-data.ps1 -Date 2026-12-20   # a specific day
#   .\07-load-test-data.ps1 -Local             # the local copy instead
#
# Re-run it any day to bring the sample sessions back onto "today".
# ============================================================
param(
    [string]$Date = (Get-Date -Format 'yyyy-MM-dd'),   # session date to set
    [switch]$Local                                     # target the local copy ($LocalDatabase)
)

. "$PSScriptRoot\00-config.ps1"

$parsed = [datetime]::MinValue
if (-not [datetime]::TryParseExact($Date, 'yyyy-MM-dd', $null, 'None', [ref]$parsed)) {
    Write-Host "  [ERROR] -Date must be yyyy-MM-dd (got '$Date')." -ForegroundColor Red
    exit 1
}

$target = Get-SqlcmdTarget -Local:$Local
$where  = if ($Local) { "$LocalSqlServer / $LocalDatabase (local)" } else { "$SqlServerFqdn / $DatabaseName (Azure)" }
Write-Header "Step 7: Load test data -> $where"

# -I: QUOTED_IDENTIFIER ON (HDSchedule has a filtered index that requires it)
# -x: do not treat $(...) as sqlcmd variables
Write-Host "Loading sample patients + sessions (existing rows are kept)..." -ForegroundColor Yellow
sqlcmd @target -l 60 -b -I -x -f 65001 -i (Join-Path $PSScriptRoot "test-data.sql")
Assert-LastExit "test-data.sql failed."

Write-Host "Resetting the 10 sample sessions to $Date (active)..." -ForegroundColor Yellow
$reset = @"
SET NOCOUNT ON;
UPDATE HDSchedule
SET SessionDate = '$Date',
    IsDischarged = 0,
    IsMovedToHistory = 0,
    SessionStatus = 'Active',
    TreatmentStartTime = NULL,
    TreatmentCompletionTime = NULL,
    DischargeTime = NULL,
    UpdatedAt = GETUTCDATE()
WHERE ScheduleID BETWEEN 1 AND 10;
PRINT CONCAT('Sessions reset: ', @@ROWCOUNT);
SELECT CONVERT(varchar(10), SessionDate, 120) AS SessionDate, COUNT(*) AS Sessions,
       SUM(CASE WHEN IsDischarged = 0 AND IsMovedToHistory = 0 THEN 1 ELSE 0 END) AS Active
FROM HDSchedule GROUP BY SessionDate ORDER BY SessionDate;
"@
sqlcmd @target -l 60 -b -I -x -W -Q $reset
Assert-LastExit "Could not reset the session dates."

Write-Host "  [OK] Test data loaded; sample sessions are on $Date" -ForegroundColor Green
