using HDScheduler.API.Repositories;
using HDScheduler.API.Data;
using Dapper;

namespace HDScheduler.API.Services;

/// <summary>
/// Background service that automatically marks sessions as "Ready-For-Discharge" 
/// when the prescribed treatment duration has elapsed.
/// 
/// IMPORTANT: This service does NOT auto-discharge patients.
/// Discharge must be done manually by a nurse/doctor after verifying post-dialysis vitals.
/// It only logs warnings for sessions that have been in Ready-For-Discharge for too long.
/// </summary>
public class SessionCompletionService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SessionCompletionService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(5); // Check every 5 minutes
    private const int OVERDUE_DISCHARGE_HOURS = 5; // Warn if still not discharged after 5 hours

    public SessionCompletionService(
        IServiceProvider serviceProvider,
        ILogger<SessionCompletionService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Session Completion Service started (manual discharge required - warnings after {Hours} hours)", OVERDUE_DISCHARGE_HOURS);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckAndUpdateCompletedSessionsAsync();
                await WarnOverdueDischargesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Session Completion Service");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }

        _logger.LogInformation("Session Completion Service stopped");
    }

    private async Task CheckAndUpdateCompletedSessionsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DapperContext>();

        using var connection = context.CreateConnection();

        // Find active sessions where prescribed duration has elapsed
        var query = @"
            SELECT ScheduleID, PatientID, TreatmentStartTime, PrescribedDuration
            FROM HDSchedule
            WHERE SessionStatus = 'Active'
              AND TreatmentStartTime IS NOT NULL
              AND PrescribedDuration IS NOT NULL
              AND GETUTCDATE() >= DATEADD(HOUR, PrescribedDuration, TreatmentStartTime)
              AND IsDischarged = 0";

        var completedSessions = (await connection.QueryAsync<CompletedSessionDto>(query)).ToList();

        foreach (var session in completedSessions)
        {
            // Safely parse TreatmentStartTime - skip if invalid
            if (!DateTime.TryParse(session.TreatmentStartTime, out var treatmentStart))
            {
                _logger.LogWarning(
                    "Session {ScheduleID} has invalid TreatmentStartTime: '{StartTime}' - skipping",
                    session.ScheduleID, session.TreatmentStartTime);
                continue;
            }

            // Calculate completion time
            var completionTime = treatmentStart
                .AddHours((double)session.PrescribedDuration);

            // Update session status to Ready-For-Discharge
            var updateQuery = @"
                UPDATE HDSchedule
                SET SessionStatus = 'Ready-For-Discharge',
                    TreatmentCompletionTime = @CompletionTime,
                    UpdatedAt = GETUTCDATE()
                WHERE ScheduleID = @ScheduleID";

            await connection.ExecuteAsync(updateQuery, new
            {
                ScheduleID = session.ScheduleID,
                CompletionTime = completionTime.ToString("yyyy-MM-dd HH:mm:ss")
            });

            _logger.LogInformation(
                "Session {ScheduleID} for Patient {PatientID} marked as Ready-For-Discharge at {CompletionTime}",
                session.ScheduleID,
                session.PatientID,
                completionTime);
        }

        if (completedSessions.Count > 0)
        {
            _logger.LogInformation(
                "Marked {Count} session(s) as Ready-For-Discharge",
                completedSessions.Count);
        }
    }

    /// <summary>
    /// Logs warnings for sessions that have been active or Ready-For-Discharge for too long
    /// without being manually discharged by staff. Does NOT auto-discharge.
    /// This helps staff identify patients who may have been forgotten.
    /// </summary>
    private async Task WarnOverdueDischargesAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DapperContext>();

        using var connection = context.CreateConnection();

        // Find sessions where treatment has been going on for too long without discharge
        var query = @"
            SELECT ScheduleID, PatientID, TreatmentStartTime, SessionDate, SlotID, BedNumber
            FROM HDSchedule
            WHERE TreatmentStartTime IS NOT NULL
              AND IsDischarged = 0
              AND IsMovedToHistory = 0
              AND SessionStatus IN ('Active', 'In Progress', 'Ready-For-Discharge')
              AND GETUTCDATE() >= DATEADD(HOUR, @OverdueHours, TreatmentStartTime)";

        var overdueSessions = (await connection.QueryAsync<AutoDischargeSessionDto>(query, new
        {
            OverdueHours = OVERDUE_DISCHARGE_HOURS
        })).ToList();

        foreach (var session in overdueSessions)
        {
            _logger.LogWarning(
                "⚠️ OVERDUE DISCHARGE: Patient {PatientID} (Schedule {ScheduleID}, Bed {BedNumber}, Slot {SlotID}) " +
                "has been active for over {Hours} hours since {StartTime}. " +
                "A nurse or doctor must manually discharge this patient after checking post-dialysis vitals.",
                session.PatientID,
                session.ScheduleID,
                session.BedNumber,
                session.SlotID,
                OVERDUE_DISCHARGE_HOURS,
                session.TreatmentStartTime);
        }

        if (overdueSessions.Count > 0)
        {
            _logger.LogWarning(
                "⚠️ {Count} patient(s) are overdue for discharge (>{Hours} hours). Manual discharge required by staff.",
                overdueSessions.Count,
                OVERDUE_DISCHARGE_HOURS);
        }
    }
}

// DTO for query results
internal class CompletedSessionDto
{
    public int ScheduleID { get; set; }
    public int PatientID { get; set; }
    public string TreatmentStartTime { get; set; } = string.Empty;
    public decimal PrescribedDuration { get; set; }
}

internal class AutoDischargeSessionDto
{
    public int ScheduleID { get; set; }
    public int PatientID { get; set; }
    public string TreatmentStartTime { get; set; } = string.Empty;
    public string SessionDate { get; set; } = string.Empty;
    public int? SlotID { get; set; }
    public int? BedNumber { get; set; }
}
