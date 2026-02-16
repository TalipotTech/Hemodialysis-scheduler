using HDScheduler.API.Data;
using HDScheduler.API.Models;
using HDScheduler.API.Services;
using Dapper;
using Microsoft.Extensions.Logging;

namespace HDScheduler.API.Repositories;

public interface IPatientHistoryRepository
{
    Task<PatientTreatmentHistory?> GetPatientHistoryAsync(int patientId);
    Task<DetailedSessionView?> GetSessionDetailsAsync(int scheduleId);
    Task<PatientVitalTrends?> GetVitalTrendsAsync(int patientId, int? lastNSessions = null);
    Task<TreatmentStatistics?> GetTreatmentStatisticsAsync(int patientId);
    Task<SessionStats?> GetSessionStatsAsync(int patientId);
}

public class PatientHistoryRepository : IPatientHistoryRepository
{
    private readonly DapperContext _context;
    private readonly ILogger<PatientHistoryRepository> _logger;
    private readonly IHDCycleService _hdCycleService;

    public PatientHistoryRepository(DapperContext context, ILogger<PatientHistoryRepository> logger, IHDCycleService hdCycleService)
    {
        _context = context;
        _logger = logger;
        _hdCycleService = hdCycleService;
    }

    public async Task<PatientTreatmentHistory?> GetPatientHistoryAsync(int patientId)
    {
        using var connection = _context.CreateConnection();
        
        // Get patient info with all fields including purchase tracking
        var patientQuery = @"
            SELECT PatientID, MRN, Name, Age, Gender, ContactNumber, EmergencyContact, Address, GuardianName,
                   HDCycle, HDFrequency, DryWeight, HDStartDate, DialyserType,
                   DialyserCount, BloodTubingCount, TotalDialysisCompleted,
                   DialysersPurchased, BloodTubingPurchased,
                   IsActive, CreatedAt, UpdatedAt
            FROM Patients 
            WHERE PatientID = @PatientID";
        var patient = await connection.QueryFirstOrDefaultAsync<Patient>(patientQuery, new { PatientID = patientId });
        
        if (patient == null) return null;

        // Get all past sessions: Completed, Discharged, Missed, and Cancelled
        // This provides a complete and accurate patient history
        var sessionsQuery = @"
            SELECT 
                h.ScheduleID, h.SessionDate, h.PatientID, h.SlotID, h.BedNumber,
                h.DryWeight, h.HDStartDate, h.HDCycle, h.WeightGain,
                h.DialyserType, h.DialyserModel, h.DialyserReuseCount, h.BloodTubingReuse, h.HDUnitNumber,
                h.PrescribedDuration, h.UFGoal, h.DialysatePrescription, h.PrescribedBFR,
                h.AnticoagulationType, h.HeparinDose, h.SyringeType, h.BolusDose, h.HeparinInfusionRate,
                h.AccessType, h.AccessLocation,
                h.BloodPressure, h.Symptoms, h.BloodTestDone,
                h.SessionStatus, h.TreatmentStartTime, h.TreatmentCompletionTime, h.DischargeTime,
                h.IsDischarged, h.IsMovedToHistory, h.IsMissed, h.MissedReason, h.MissedNotes,
                h.CreatedAt, h.UpdatedAt,
                h.AssignedDoctor, h.AssignedNurse, h.CreatedByStaffName, h.CreatedByStaffRole,
                h.PreWeight, h.PreTemperature, h.PreBPSitting, h.AccessBleedingTime, h.AccessStatus, h.Complications,
                h.PostWeight, h.PostSBP, h.PostDBP, h.PostHR, h.TotalFluidRemoved, h.PostAccessStatus,
                h.MedicationType, h.MedicationName, h.Dose, h.Route, h.AdministeredAt,
                h.AlertType, h.AlertMessage, h.Severity, h.Resolution,
                h.StartTime,
                p.Name as PatientName,
                s.SlotName,
                d.Name as AssignedDoctorName,
                n.Name as AssignedNurseName,
                l.PreWeight as HDLogsPreWeight, l.PostWeight as HDLogsPostWeight, l.PreBP, l.PostBP, l.PrePulse, l.PostPulse,
                l.StartTime as HDLogsStartTime, l.EndTime, l.TotalUF, l.BloodFlowRate, l.DialysateFlow, l.Remarks,
                (SELECT COUNT(*) FROM IntraDialyticRecords WHERE ScheduleID = h.ScheduleID) as IntraDialyticRecordsCount,
                (SELECT COUNT(*) FROM PostDialysisMedications WHERE ScheduleID = h.ScheduleID) as MedicationsCount
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Slots s ON h.SlotID = s.SlotID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            LEFT JOIN HDLogs l ON h.ScheduleID = l.ScheduleID
            WHERE h.PatientID = @PatientID
                AND h.SessionStatus IN ('Completed', 'Discharged', 'Missed', 'Cancelled')
                AND h.SessionDate <= GETDATE()
            ORDER BY h.SessionDate DESC";

        var allDbSessions = (await connection.QueryAsync<TreatmentSessionSummary>(sessionsQuery, new { PatientID = patientId })).ToList();
        
        _logger.LogInformation("Patient {PatientId} history: Found {SessionCount} raw sessions in DB. Today is {Today}", 
            patientId, allDbSessions.Count, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

        // Build the history based on the patient's HD cycle dates.
        // For every expected cycle date from HDStartDate to today:
        //   - If a Completed/Discharged session exists on that date, show it
        //   - Otherwise, mark it as Missed
        var hdCycle = patient.HDCycle;
        var hdStartDate = patient.HDStartDate ?? patient.CreatedAt;
        List<TreatmentSessionSummary> sessions;

        if (!string.IsNullOrEmpty(hdCycle) && hdStartDate != default)
        {
            // Index actual completed/discharged sessions by date for fast lookup
            var completedByDate = allDbSessions
                .Where(s =>
                {
                    var status = (s.SessionStatus ?? "").ToLower();
                    return status == "completed" || status == "discharged";
                })
                .GroupBy(s => s.SessionDate.Date)
                .ToDictionary(g => g.Key, g => g.First());

            // Generate all expected HD cycle dates from start to today
            var today = DateTime.Today;
            var expectedDates = new List<DateTime>();
            for (var date = hdStartDate.Date; date <= today; date = date.AddDays(1))
            {
                if (_hdCycleService.ShouldHaveDialysisOnDate(hdCycle, date, hdStartDate))
                {
                    expectedDates.Add(date);
                }
            }

            // Build the session list: completed if session exists, missed otherwise
            sessions = new List<TreatmentSessionSummary>();
            foreach (var expectedDate in expectedDates)
            {
                if (completedByDate.TryGetValue(expectedDate, out var actualSession))
                {
                    sessions.Add(actualSession);
                }
                else
                {
                    // No completed session on this cycle date => Missed
                    sessions.Add(new TreatmentSessionSummary
                    {
                        PatientID = patientId,
                        SessionDate = expectedDate,
                        SessionStatus = "Missed",
                        IsMissed = true,
                        PatientName = patient.Name,
                        HDCycle = hdCycle
                    });
                }
            }

            // Order by date descending (most recent first)
            sessions = sessions.OrderByDescending(s => s.SessionDate).ToList();

            _logger.LogInformation("Patient {PatientId} history: {Expected} expected cycle dates, {Completed} completed, {Missed} missed (cycle: {HDCycle})", 
                patientId, expectedDates.Count, completedByDate.Count, expectedDates.Count - completedByDate.Count, hdCycle);
        }
        else
        {
            // No HD cycle info available, return raw sessions as-is
            sessions = allDbSessions;
            _logger.LogInformation("Patient {PatientId} history: No HD cycle info, returning {Count} raw sessions", 
                patientId, sessions.Count);
        }

        // Get statistics
        var statistics = await GetTreatmentStatisticsAsync(patientId);
        
        // Compute session stats from the filtered list so counts match what is displayed
        var sessionStats = ComputeSessionStatsFromSessions(sessions);

        return new PatientTreatmentHistory
        {
            PatientInfo = patient,
            Sessions = sessions,
            Statistics = statistics,
            SessionStats = sessionStats
        };
    }

    public async Task<DetailedSessionView?> GetSessionDetailsAsync(int scheduleId)
    {
        using var connection = _context.CreateConnection();
        
        // Get session summary with all HDSchedule fields and comprehensive Patient fields
        var sessionQuery = @"
            SELECT 
                h.ScheduleID, h.SessionDate, h.PatientID, h.SlotID, h.BedNumber,
                h.DryWeight, h.HDStartDate, h.HDCycle, h.WeightGain,
                h.DialyserType, h.DialyserModel, h.DialyserReuseCount, h.BloodTubingReuse, h.HDUnitNumber,
                h.PrescribedDuration, h.UFGoal, h.DialysatePrescription, h.PrescribedBFR,
                h.AnticoagulationType, h.HeparinDose, h.SyringeType, h.BolusDose, h.HeparinInfusionRate,
                h.AccessType, h.AccessLocation,
                h.BloodPressure, h.Symptoms, h.BloodTestDone,
                h.SessionStatus, h.TreatmentStartTime, h.TreatmentCompletionTime, h.DischargeTime,
                h.IsDischarged, h.IsMovedToHistory, h.CreatedAt, h.UpdatedAt,
                h.AssignedDoctor, h.AssignedNurse, h.CreatedByStaffName, h.CreatedByStaffRole,
                h.StartTime, h.PreWeight, h.PreBPSitting, h.PreTemperature, 
                h.AccessBleedingTime, h.AccessStatus, h.Complications,
                h.PostWeight, h.PostSBP, h.PostDBP, h.PostHR, h.PostAccessStatus, h.TotalFluidRemoved,
                h.MedicationType, h.MedicationName, h.Dose, h.Route, h.AdministeredAt,
                h.AlertType, h.AlertMessage, h.Severity, h.Resolution,
                p.Name as PatientName, p.MRN, p.Age, p.Gender, p.PatientID,
                p.ContactNumber, p.EmergencyContact, p.GuardianName,
                p.HDCycle as PatientHDCycle, p.HDFrequency, p.HDStartDate as PatientHDStartDate,
                p.DryWeight as PatientDryWeight, p.DialyserType as PatientDialyserType, 
                p.DialyserModel as PatientDialyserModel, p.PrescribedBFR as PatientPrescribedBFR,
                p.PrescribedDuration as PatientPrescribedDuration, p.DialysatePrescription as PatientDialysatePrescription,
                s.SlotName,
                d.Name as AssignedDoctorName,
                n.Name as AssignedNurseName,
                l.PreWeight as HDLogsPreWeight, l.PostWeight as HDLogsPostWeight, 
                l.PreBP, l.PostBP, l.PrePulse, l.PostPulse,
                l.StartTime as HDLogsStartTime, l.EndTime, l.TotalUF, 
                l.BloodFlowRate, l.DialysateFlow, l.Remarks
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Slots s ON h.SlotID = s.SlotID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            LEFT JOIN HDLogs l ON h.ScheduleID = l.ScheduleID
            WHERE h.ScheduleID = @ScheduleID";

        var session = await connection.QueryFirstOrDefaultAsync<TreatmentSessionSummary>(sessionQuery, new { ScheduleID = scheduleId });
        
        if (session == null) return null;

        // Get intra-dialytic records - query from IntraDialyticMonitoring table
        List<object> intraRecords = new List<object>();
        try
        {
            // First check total count in table for debugging
            var totalCountQuery = "SELECT COUNT(*) FROM IntraDialyticMonitoring";
            var totalCount = await connection.ExecuteScalarAsync<int>(totalCountQuery);
            Console.WriteLine($"Total monitoring records in database: {totalCount}");
            
            // Check if any records exist for this schedule
            var scheduleCountQuery = "SELECT COUNT(*) FROM IntraDialyticMonitoring WHERE ScheduleID = @ScheduleID";
            var scheduleCount = await connection.ExecuteScalarAsync<int>(scheduleCountQuery, new { ScheduleID = scheduleId });
            Console.WriteLine($"Monitoring records for ScheduleID {scheduleId}: {scheduleCount}");
            
            var intraRecordsQuery = @"
                SELECT 
                    MonitoringID, ScheduleID, TimeRecorded, BloodPressure, PulseRate,
                    Temperature, UFVolume, VenousPressure, ArterialPressure, BloodFlowRate,
                    DialysateFlowRate, CurrentUFR, TMPPressure, Symptoms, Interventions,
                    StaffInitials, RecordedBy, Notes, CreatedAt
                FROM IntraDialyticMonitoring 
                WHERE ScheduleID = @ScheduleID 
                ORDER BY TimeRecorded";
            var records = await connection.QueryAsync(intraRecordsQuery, new { ScheduleID = scheduleId });
            intraRecords = records.Cast<object>().ToList();
            Console.WriteLine($"✓ Loaded {intraRecords.Count} intra-dialytic records for ScheduleID: {scheduleId}");
            
            if (intraRecords.Count > 0)
            {
                Console.WriteLine($"First record: {System.Text.Json.JsonSerializer.Serialize(intraRecords[0])}");
            }
        }
        catch (Exception ex)
        {
            // Table might not exist, use empty list
            Console.WriteLine($"❌ Error loading intra-dialytic records: {ex.Message}");
        }

        // Get medications - use empty list if table doesn't exist or has no data
        List<PostDialysisMedication> medications = new List<PostDialysisMedication>();
        try
        {
            var medicationsQuery = @"
                SELECT 
                    MedicationID, 
                    0 as HDLogID,
                    MedicationName, 
                    Dosage, 
                    Route, 
                    1 as AdministeredBy, 
                    AdministeredAt
                FROM PostDialysisMedications 
                WHERE ScheduleID = @ScheduleID 
                ORDER BY AdministeredAt";
            medications = (await connection.QueryAsync<PostDialysisMedication>(medicationsQuery, new { ScheduleID = scheduleId })).ToList();
        }
        catch (Exception)
        {
            // Table might not exist or have different structure, use empty list
        }

        // Get session log
        var logQuery = "SELECT * FROM HDLogs WHERE ScheduleID = @ScheduleID";
        var log = await connection.QueryFirstOrDefaultAsync<HDLog>(logQuery, new { ScheduleID = scheduleId });

        return new DetailedSessionView
        {
            SessionInfo = session,
            IntraDialyticRecords = intraRecords,
            Medications = medications,
            SessionLog = log
        };
    }

    public async Task<PatientVitalTrends?> GetVitalTrendsAsync(int patientId, int? lastNSessions = null)
    {
        using var connection = _context.CreateConnection();
        
        var topClause = lastNSessions.HasValue ? $"TOP {lastNSessions.Value}" : "";
        
        var query = $@"
            SELECT {topClause}
                h.SessionDate,
                l.PreWeight,
                l.PostWeight,
                CASE 
                    WHEN l.PreWeight IS NOT NULL AND l.PostWeight IS NOT NULL 
                    THEN l.PreWeight - l.PostWeight 
                    ELSE NULL 
                END as WeightLoss,
                h.UFGoal,
                l.PreBP as BloodPressurePre,
                l.PostBP as BloodPressurePost
            FROM HDSchedule h
            LEFT JOIN HDLogs l ON h.ScheduleID = l.ScheduleID
            WHERE h.PatientID = @PatientID 
              AND h.SessionStatus IN ('Completed', 'Discharged')
              AND h.IsDischarged = 1
            ORDER BY h.SessionDate DESC";

        var data = await connection.QueryAsync<dynamic>(query, new { PatientID = patientId });

        var trends = new PatientVitalTrends();

        foreach (var row in data)
        {
            // Handle SessionDate which might be string or DateTime
            DateTime sessionDate;
            if (row.SessionDate is string sessionDateStr)
            {
                sessionDate = DateTime.Parse(sessionDateStr);
            }
            else
            {
                sessionDate = (DateTime)row.SessionDate;
            }
            
            // Weight trends
            if (row.PreWeight != null)
            {
                trends.WeightTrend.Add(new VitalTrend 
                { 
                    SessionDate = sessionDate, 
                    Value = Convert.ToDecimal(row.PreWeight), 
                    Label = "Pre-Weight" 
                });
            }

            if (row.WeightLoss != null)
            {
                trends.WeightLossTrend.Add(new VitalTrend 
                { 
                    SessionDate = sessionDate, 
                    Value = Convert.ToDecimal(row.WeightLoss), 
                    Label = "Weight Loss" 
                });
            }

            if (row.UFGoal != null)
            {
                trends.UFGoalTrend.Add(new VitalTrend 
                { 
                    SessionDate = sessionDate, 
                    Value = Convert.ToDecimal(row.UFGoal), 
                    Label = "UF Goal" 
                });
            }

            // BP trends
            trends.BloodPressureTrend.Add(new BPTrend
            {
                SessionDate = sessionDate,
                PreBP = row.BloodPressurePre,
                PostBP = row.BloodPressurePost
            });
        }

        return trends;
    }

    public async Task<TreatmentStatistics?> GetTreatmentStatisticsAsync(int patientId)
    {
        using var connection = _context.CreateConnection();
        
        // Only count real completed sessions (with IsDischarged = 1) for statistics
        var query = @"
            SELECT 
                COUNT(h.ScheduleID) as TotalSessions,
                MIN(h.SessionDate) as FirstSessionDate,
                MAX(h.SessionDate) as LastSessionDate,
                AVG(CASE 
                    WHEN l.PreWeight IS NOT NULL AND l.PostWeight IS NOT NULL 
                    THEN l.PreWeight - l.PostWeight 
                    ELSE NULL 
                END) as AverageWeightLoss,
                AVG(l.PreWeight) as AveragePreWeight,
                AVG(l.PostWeight) as AveragePostWeight,
                (SELECT COUNT(*) FROM PostDialysisMedications m 
                 INNER JOIN HDSchedule s ON m.ScheduleID = s.ScheduleID 
                 WHERE s.PatientID = @PatientID) as TotalMedicationsAdministered
            FROM HDSchedule h
            LEFT JOIN HDLogs l ON h.ScheduleID = l.ScheduleID
            WHERE h.PatientID = @PatientID 
              AND h.SessionStatus IN ('Completed', 'Discharged')
              AND h.IsDischarged = 1";

        var stats = await connection.QueryFirstOrDefaultAsync<TreatmentStatistics>(query, new { PatientID = patientId });

        if (stats != null)
        {
            // Get common medications
            var medicationsQuery = @"
                SELECT m.MedicationName, COUNT(*) as Count
                FROM PostDialysisMedications m
                INNER JOIN HDSchedule s ON m.ScheduleID = s.ScheduleID
                WHERE s.PatientID = @PatientID
                GROUP BY m.MedicationName
                ORDER BY Count DESC
                OFFSET 0 ROWS FETCH NEXT 5 ROWS ONLY";

            var commonMeds = await connection.QueryAsync<string>(medicationsQuery, new { PatientID = patientId });
            stats.CommonMedications = commonMeds.ToList();
        }

        return stats;
    }

    public async Task<SessionStats?> GetSessionStatsAsync(int patientId)
    {
        // This method is kept for backward compatibility but the main history flow
        // now uses ComputeSessionStatsFromSessions() with the filtered session list.
        using var connection = _context.CreateConnection();
        
        var query = @"
            SELECT 
                COUNT(CASE WHEN SessionStatus IN ('Completed', 'Discharged') AND IsDischarged = 1 THEN 1 END) as CompletedCount,
                COUNT(CASE WHEN SessionStatus = 'Missed' OR IsMissed = 1 THEN 1 END) as MissedCount,
                COUNT(CASE WHEN SessionStatus = 'Cancelled' THEN 1 END) as CancelledCount,
                MIN(CASE WHEN SessionStatus IN ('Completed', 'Discharged') AND IsDischarged = 1 THEN SessionDate END) as FirstSessionDate,
                MAX(CASE WHEN SessionStatus IN ('Completed', 'Discharged') AND IsDischarged = 1 THEN SessionDate END) as LastSessionDate
            FROM HDSchedule
            WHERE PatientID = @PatientID
              AND SessionStatus IN ('Completed', 'Discharged', 'Missed', 'Cancelled')
              AND SessionDate <= GETDATE()";

        return await connection.QueryFirstOrDefaultAsync<SessionStats>(query, new { PatientID = patientId });
    }

    /// <summary>
    /// Compute session stats from an already-filtered session list so the stats
    /// match exactly what is displayed in the Detailed Session Records.
    /// </summary>
    private SessionStats ComputeSessionStatsFromSessions(List<TreatmentSessionSummary> sessions)
    {
        var completedSessions = sessions.Where(s =>
        {
            var status = (s.SessionStatus ?? "").ToLower();
            return (status == "completed" || status == "discharged") && s.IsDischarged;
        }).ToList();

        var missedSessions = sessions.Where(s =>
        {
            var status = (s.SessionStatus ?? "").ToLower();
            return status == "missed" || s.IsMissed;
        }).ToList();

        var cancelledSessions = sessions.Where(s =>
        {
            var status = (s.SessionStatus ?? "").ToLower();
            return status == "cancelled";
        }).ToList();

        return new SessionStats
        {
            CompletedCount = completedSessions.Count,
            MissedCount = missedSessions.Count,
            CancelledCount = cancelledSessions.Count,
            FirstSessionDate = completedSessions.Any() 
                ? completedSessions.Min(s => s.SessionDate) 
                : null,
            LastSessionDate = completedSessions.Any() 
                ? completedSessions.Max(s => s.SessionDate) 
                : null
        };
    }
}

// Session statistics DTO
public class SessionStats
{
    public int CompletedCount { get; set; }
    public int MissedCount { get; set; }
    public int CancelledCount { get; set; }
    public DateTime? FirstSessionDate { get; set; }
    public DateTime? LastSessionDate { get; set; }
    public int TotalCount => CompletedCount + MissedCount + CancelledCount;
    public decimal AttendanceRate => TotalCount > 0 
        ? Math.Round((decimal)CompletedCount / TotalCount * 100, 1) 
        : 0;
}
