using Dapper;
using HDScheduler.API.Data;
using HDScheduler.API.Models;
using HDScheduler.API.DTOs;

namespace HDScheduler.API.Repositories;

public class HDScheduleRepository : IHDScheduleRepository
{
    private readonly DapperContext _context;

    public HDScheduleRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<List<HDSchedule>> GetAllAsync()
    {
        var query = @"
            SELECT h.*, p.Name as PatientName,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            ORDER BY h.SessionDate DESC, h.CreatedAt DESC";
        
        using var connection = _context.CreateConnection();
        var schedules = await connection.QueryAsync<HDSchedule>(query);
        return schedules.ToList();
    }

    public async Task<PaginatedResult<HDSchedule>> GetAllPagedAsync(int page = 1, int pageSize = 20, string? status = null)
    {
        var whereClause = "WHERE 1=1";
        var parameters = new DynamicParameters();
        
        if (!string.IsNullOrWhiteSpace(status))
        {
            whereClause += " AND h.SessionStatus = @Status";
            parameters.Add("Status", status);
        }
        
        parameters.Add("Offset", (page - 1) * pageSize);
        parameters.Add("PageSize", pageSize);

        var countQuery = $@"SELECT COUNT(*) FROM HDSchedule h {whereClause}";
        
        var dataQuery = $@"
            SELECT h.*, p.Name as PatientName,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            {whereClause}
            ORDER BY h.SessionDate DESC, h.CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        using var connection = _context.CreateConnection();
        var totalCount = await connection.QuerySingleAsync<int>(countQuery, parameters);
        var schedules = (await connection.QueryAsync<HDSchedule>(dataQuery, parameters)).ToList();
        
        return PaginatedResult<HDSchedule>.Create(schedules, totalCount, page, pageSize);
    }

    public async Task<HDSchedule?> GetByIdAsync(int scheduleId)
    {
        var query = @"
            SELECT h.*, p.Name as PatientName,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            WHERE h.ScheduleID = @ScheduleID";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<HDSchedule>(query, new { ScheduleID = scheduleId });
    }

    public async Task<List<HDSchedule>> GetByPatientIdAsync(int patientId)
    {
        var query = @"
            SELECT h.*, p.Name as PatientName,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            WHERE h.PatientID = @PatientID
            ORDER BY h.SessionDate DESC";
        
        using var connection = _context.CreateConnection();
        var schedules = await connection.QueryAsync<HDSchedule>(query, new { PatientID = patientId });
        return schedules.ToList();
    }

    public async Task<List<HDSchedule>> GetBySlotAsync(int slotId)
    {
        var query = @"
            SELECT h.*, p.Name as PatientName,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            WHERE h.SlotID = @SlotID AND h.IsDischarged = 0
            ORDER BY h.BedNumber";
        
        using var connection = _context.CreateConnection();
        var schedules = await connection.QueryAsync<HDSchedule>(query, new { SlotID = slotId });
        return schedules.ToList();
    }

    public async Task<List<HDSchedule>> GetBySlotAndDateAsync(int slotId, DateTime date)
    {
        // Include both Active and Pre-Scheduled sessions for the selected date
        // Exclude discharged and history sessions
        var query = @"
            SELECT h.*, p.Name as PatientName, p.Age as PatientAge,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            WHERE h.SlotID = @SlotID 
              AND CAST(h.SessionDate AS DATE) = CAST(@Date AS DATE)
              AND h.IsDischarged = 0
              AND h.IsMovedToHistory = 0
            ORDER BY h.BedNumber";
        
        using var connection = _context.CreateConnection();
        var schedules = await connection.QueryAsync<HDSchedule>(query, new { SlotID = slotId, Date = date });
        return schedules.ToList();
    }

    /// <summary>
    /// Get ALL sessions for a slot and date including completed/history sessions.
    /// Used for bed availability checking so occupied beds are always shown correctly.
    /// </summary>
    public async Task<List<HDSchedule>> GetAllBySlotAndDateForBedCheckAsync(int slotId, DateTime date)
    {
        var query = @"
            SELECT h.*, p.Name as PatientName, p.Age as PatientAge,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            WHERE h.SlotID = @SlotID 
              AND CAST(h.SessionDate AS DATE) = CAST(@Date AS DATE)
              AND h.BedNumber IS NOT NULL
              AND h.SessionStatus != 'Cancelled'
            ORDER BY h.BedNumber";
        
        using var connection = _context.CreateConnection();
        var schedules = await connection.QueryAsync<HDSchedule>(query, new { SlotID = slotId, Date = date });
        return schedules.ToList();
    }

    public async Task<HDSchedule?> GetByPatientAndDateAsync(int patientId, DateTime date)
    {
        var query = @"
            SELECT h.*, p.Name as PatientName,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            WHERE h.PatientID = @PatientID 
              AND CAST(h.SessionDate AS DATE) = CAST(@Date AS DATE)
            ORDER BY h.ScheduleID DESC
            OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<HDSchedule>(query, new { PatientID = patientId, Date = date });
    }

    public async Task<List<HDSchedule>> GetActiveAsync()
    {
        // First, move completed sessions to history
        await MoveCompletedSessionsToHistoryAsync();
        
        var query = @"
            SELECT h.*, p.Name as PatientName,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            WHERE h.IsDischarged = 0 AND h.IsMovedToHistory = 0
            ORDER BY h.SlotID, h.BedNumber";
        
        using var connection = _context.CreateConnection();
        var schedules = await connection.QueryAsync<HDSchedule>(query);
        return schedules.ToList();
    }

    public async Task<List<HDSchedule>> GetTodaySchedulesAsync()
    {
        // First, move completed sessions to history
        await MoveCompletedSessionsToHistoryAsync();
        
        var query = @"
            SELECT h.*, p.Name as PatientName,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            WHERE CAST(h.SessionDate AS DATE) = CAST(GETUTCDATE() AS DATE) AND h.IsDischarged = 0 AND h.IsMovedToHistory = 0
            ORDER BY h.SlotID, h.BedNumber";
        
        using var connection = _context.CreateConnection();
        var schedules = await connection.QueryAsync<HDSchedule>(query);
        return schedules.ToList();
    }

    public async Task<int> CreateAsync(HDSchedule schedule)
    {
        var query = @"
            INSERT INTO HDSchedule 
            (PatientID, SessionDate, DryWeight, HDStartDate, HDCycle, WeightGain,
             DialyserType, DialyserModel, DialyserReuseCount, BloodTubingReuse, HDUnitNumber,
             PrescribedDuration, UFGoal, DialysatePrescription, PrescribedBFR,
             AnticoagulationType, HeparinDose, SyringeType, BolusDose, HeparinInfusionRate,
             AccessType, BloodPressure, Symptoms, BloodTestDone,
             SlotID, BedNumber, AssignedDoctor, AssignedNurse,
             SessionStatus,
             CreatedByStaffName, CreatedByStaffRole, IsDischarged, CreatedAt, UpdatedAt)
            VALUES 
            (@PatientID, @SessionDate, @DryWeight, @HDStartDate, @HDCycle, @WeightGain,
             @DialyserType, @DialyserModel, @DialyserReuseCount, @BloodTubingReuse, @HDUnitNumber,
             @PrescribedDuration, @UFGoal, @DialysatePrescription, @PrescribedBFR,
             @AnticoagulationType, @HeparinDose, @SyringeType, @BolusDose, @HeparinInfusionRate,
             @AccessType, @BloodPressure, @Symptoms, @BloodTestDone,
             @SlotID, @BedNumber, @AssignedDoctor, @AssignedNurse,
             COALESCE(@SessionStatus, 'Active'),
             @CreatedByStaffName, @CreatedByStaffRole, 0, GETUTCDATE(), GETUTCDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT)";
        
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(query, schedule);
    }

    public async Task<bool> UpdateAsync(HDSchedule schedule)
    {
        var query = @"
            UPDATE HDSchedule SET
                SessionDate = @SessionDate,
                SessionStatus = @SessionStatus,
                DryWeight = @DryWeight,
                HDStartDate = @HDStartDate,
                HDCycle = @HDCycle,
                WeightGain = @WeightGain,
                DialyserType = @DialyserType,
                DialyserModel = @DialyserModel,
                DialyserReuseCount = @DialyserReuseCount,
                BloodTubingReuse = @BloodTubingReuse,
                HDUnitNumber = @HDUnitNumber,
                PrescribedDuration = @PrescribedDuration,
                UFGoal = @UFGoal,
                DialysatePrescription = @DialysatePrescription,
                PrescribedBFR = @PrescribedBFR,
                AnticoagulationType = @AnticoagulationType,
                HeparinDose = @HeparinDose,
                SyringeType = @SyringeType,
                BolusDose = @BolusDose,
                HeparinInfusionRate = @HeparinInfusionRate,
                AccessType = @AccessType,
                AccessLocation = @AccessLocation,
                BloodPressure = @BloodPressure,
                Symptoms = @Symptoms,
                BloodTestDone = @BloodTestDone,
                SlotID = @SlotID,
                BedNumber = @BedNumber,
                AssignedDoctor = @AssignedDoctor,
                AssignedNurse = @AssignedNurse,
                StartTime = @StartTime,
                PreWeight = @PreWeight,
                PreBPSitting = @PreBPSitting,
                PreTemperature = @PreTemperature,
                AccessBleedingTime = @AccessBleedingTime,
                AccessStatus = @AccessStatus,
                Complications = @Complications,
                PostWeight = @PostWeight,
                PostSBP = @PostSBP,
                PostDBP = @PostDBP,
                PostHR = @PostHR,
                PostAccessStatus = @PostAccessStatus,
                TotalFluidRemoved = @TotalFluidRemoved,
                IsDischarged = @IsDischarged,
                IsMovedToHistory = @IsMovedToHistory,
                IsAutoGenerated = @IsAutoGenerated,
                TreatmentStartTime = @TreatmentStartTime,
                TreatmentCompletionTime = @TreatmentCompletionTime,
                DischargeTime = @DischargeTime,
                IsMissed = @IsMissed,
                MissedReason = @MissedReason,
                MissedNotes = @MissedNotes,
                Notes = @Notes,
                UpdatedAt = GETUTCDATE()
            WHERE ScheduleID = @ScheduleID";
        
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(query, schedule);
        return affected > 0;
    }

    public async Task<bool> PartialUpdateAsync(int scheduleId, Dictionary<string, object> updates)
    {
        if (updates == null || updates.Count == 0)
            return false;

        // Build dynamic UPDATE query
        var setClauses = new List<string>();
        var parameters = new DynamicParameters();
        parameters.Add("@ScheduleID", scheduleId);

        // Map of allowed fields for security (only fields that exist in HDSchedule table)
        var allowedFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // Slot & Bed Assignment
            "SlotID", "BedNumber",
            // Basic HD Info
            "DryWeight", "HDStartDate", "HDCycle", "HDFrequency", "WeightGain",
            // Equipment
            "DialyserType", "DialyserModel", "DialyserReuseCount", "BloodTubingReuse", "HDUnitNumber",
            // Prescription
            "PrescribedDuration", "UFGoal", "DialysatePrescription", "PrescribedBFR",
            // Anticoagulation
            "AnticoagulationType", "HeparinDose", "SyringeType", "BolusDose", "HeparinInfusionRate",
            // Access
            "AccessType", "AccessLocation",
            // Vitals & Symptoms
            "BloodPressure", "Symptoms", "BloodTestDone",
            // Staff Assignment
            "AssignedDoctor", "AssignedNurse",
            // HDTreatmentSession fields
            "StartTime", "PreWeight", "PreBPSitting", "PreTemperature", "AccessBleedingTime", 
            "AccessStatus", "Complications",
            // IntraDialyticMonitoring fields
            "MonitoringTime", "HeartRate", "ActualBFR", "VenousPressure", "ArterialPressure",
            "CurrentUFR", "TotalUFAchieved", "TmpPressure", "Interventions", "StaffInitials",
            // PostDialysisMedications fields
            "MedicationType", "MedicationName", "Dose", "Route", "AdministeredAt",
            // TreatmentAlerts fields
            "AlertType", "AlertMessage", "Severity", "Resolution",
            // Post-Dialysis Assessment fields - CRITICAL FOR MEDICAL RECORDS
            "PostWeight", "PostSBP", "PostDBP", "PostHR", "PostAccessStatus", "TotalFluidRemoved",
            // Additional notes field - CRITICAL FOR MEDICAL RECORDS
            "Notes"
        };

        foreach (var kvp in updates)
        {
            if (allowedFields.Contains(kvp.Key))
            {
                setClauses.Add($"{kvp.Key} = @{kvp.Key}");
                parameters.Add($"@{kvp.Key}", kvp.Value);
            }
        }

        if (setClauses.Count == 0)
            return false;

        var query = $@"
            UPDATE HDSchedule SET
                {string.Join(", ", setClauses)},
                UpdatedAt = GETUTCDATE()
            WHERE ScheduleID = @ScheduleID";

        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(query, parameters);
        return affected > 0;
    }

    public async Task<bool> DischargeAsync(int scheduleId)
    {
        using var connection = _context.CreateConnection();
        
        // Get patient ID for the schedule
        var getPatientQuery = "SELECT PatientID FROM HDSchedule WHERE ScheduleID = @ScheduleID";
        var patientId = await connection.QueryFirstOrDefaultAsync<int?>(getPatientQuery, new { ScheduleID = scheduleId });
        
        // Mark schedule as discharged
        var updateScheduleQuery = @"
            UPDATE HDSchedule SET 
                IsDischarged = 1,
                SessionStatus = 'Completed',
                UpdatedAt = GETUTCDATE() 
            WHERE ScheduleID = @ScheduleID";
        
        var affected = await connection.ExecuteAsync(updateScheduleQuery, new { ScheduleID = scheduleId });
        
        // AUTO-INCREMENT: Update equipment counters and total dialysis count
        // Dialyser: resets to 1 after 7 uses, increments DialysersPurchased
        // Blood Tubing: resets to 1 after 12 uses, increments BloodTubingPurchased
        // NOTE: Patient stays active (IsActive = 1) - they can continue dialysis tomorrow
        if (affected > 0 && patientId.HasValue)
        {
            var incrementCountersQuery = @"
                UPDATE Patients
                SET DialyserCount = CASE 
                        WHEN DialyserCount >= 7 THEN 1
                        ELSE DialyserCount + 1 
                    END,
                    DialysersPurchased = CASE 
                        WHEN DialyserCount >= 7 THEN DialysersPurchased + 1
                        ELSE DialysersPurchased 
                    END,
                    BloodTubingCount = CASE 
                        WHEN BloodTubingCount >= 12 THEN 1
                        ELSE BloodTubingCount + 1 
                    END,
                    BloodTubingPurchased = CASE 
                        WHEN BloodTubingCount >= 12 THEN BloodTubingPurchased + 1
                        ELSE BloodTubingPurchased 
                    END,
                    TotalDialysisCompleted = TotalDialysisCompleted + 1,
                    UpdatedAt = GETUTCDATE()
                WHERE PatientID = @PatientID";
            
            await connection.ExecuteAsync(incrementCountersQuery, new { PatientID = patientId.Value });
            
            // Release bed in BedAssignments if exists
            var releaseBedQuery = @"
                UPDATE BedAssignments SET 
                    IsActive = 0,
                    DischargedAt = GETUTCDATE()
                WHERE EXISTS (
                    SELECT 1 FROM HDSchedule h
                    WHERE h.ScheduleID = @ScheduleID
                    AND BedAssignments.PatientID = h.PatientID
                    AND BedAssignments.SlotID = h.SlotID
                    AND BedAssignments.BedNumber = h.BedNumber
                    AND CAST(BedAssignments.AssignmentDate AS DATE) = CAST(h.SessionDate AS DATE)
                    AND BedAssignments.IsActive = 1
                )";
            
            await connection.ExecuteAsync(releaseBedQuery, new { ScheduleID = scheduleId });

            // Cancel all future pre-scheduled sessions for this patient
            // After discharge, any upcoming auto-generated sessions should be removed
            var cancelFutureQuery = @"
                UPDATE HDSchedule 
                SET SessionStatus = 'Cancelled', 
                    IsMovedToHistory = 1, 
                    UpdatedAt = GETUTCDATE()
                WHERE PatientID = @PatientID 
                  AND CAST(SessionDate AS DATE) > CAST(GETDATE() AS DATE)
                  AND SessionStatus = 'Pre-Scheduled'
                  AND IsDischarged = 0";
            
            var cancelledCount = await connection.ExecuteAsync(cancelFutureQuery, new { PatientID = patientId.Value });
            if (cancelledCount > 0)
            {
                Console.WriteLine($"Cancelled {cancelledCount} future pre-scheduled sessions for patient {patientId.Value} after discharge");
            }
        }
        
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int scheduleId)
    {
        var query = "DELETE FROM HDSchedule WHERE ScheduleID = @ScheduleID";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(query, new { ScheduleID = scheduleId });
        return affected > 0;
    }

    public async Task<int> CreateHDLogAsync(HDLog log)
    {
        var query = @"
            INSERT INTO HDLogs 
            (ScheduleID, PatientID, SessionDate, PreWeight, PostWeight, 
             PreBP, PostBP, PrePulse, PostPulse, StartTime, EndTime, 
             TotalUF, BloodFlowRate, DialysateFlow, Remarks, CreatedAt)
            VALUES 
            (@ScheduleID, @PatientID, @SessionDate, @PreWeight, @PostWeight,
             @PreBP, @PostBP, @PrePulse, @PostPulse, @StartTime, @EndTime,
             @TotalUF, @BloodFlowRate, @DialysateFlow, @Remarks, GETUTCDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT)";
        
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(query, log);
    }

    public async Task<int> CreateIntraDialyticRecordAsync(object record)
    {
        using var connection = _context.CreateConnection();
        
        // Use IntraDialyticMonitoring table with correct columns
        var query = @"
            INSERT INTO IntraDialyticMonitoring 
            (ScheduleID, TimeRecorded, BloodPressure, PulseRate,
             Temperature, UFVolume, VenousPressure, ArterialPressure, BloodFlowRate, 
             DialysateFlowRate, CurrentUFR, TMPPressure, Symptoms, Interventions, 
             StaffInitials, RecordedBy, Notes, CreatedAt)
            VALUES 
            (@ScheduleID, @TimeRecorded, @BloodPressure, @PulseRate,
             @Temperature, @UFVolume, @VenousPressure, @ArterialPressure, @BloodFlowRate,
             @DialysateFlowRate, @CurrentUFR, @TMPPressure, @Symptoms, @Interventions,
             @StaffInitials, @RecordedBy, @Notes, GETUTCDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT)";
        
        return await connection.QuerySingleAsync<int>(query, record);
    }

    public async Task<int> CreatePostDialysisMedicationAsync(object medication)
    {
        var query = @"
            INSERT INTO PostDialysisMedications 
            (PatientID, ScheduleID, SessionDate, MedicationName, Dosage, Route, 
             GivenBy, GivenTime)
            VALUES 
            (@PatientID, @ScheduleID, @SessionDate, @MedicationName, @Dosage, @Route,
             @GivenBy, @GivenTime);
            SELECT CAST(SCOPE_IDENTITY() AS INT)";
        
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(query, medication);
    }

    public async Task<List<HDSchedule>> GetHistorySessionsAsync()
    {
        // History = Only completed/treated sessions (moved to history after treatment)
        var query = @"
            SELECT h.*, p.Name as PatientName,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            WHERE h.IsMovedToHistory = 1
            ORDER BY h.SessionDate DESC, h.UpdatedAt DESC";
        
        using var connection = _context.CreateConnection();
        var schedules = await connection.QueryAsync<HDSchedule>(query);
        return schedules.ToList();
    }

    public async Task<List<HDSchedule>> GetFutureScheduledSessionsAsync()
    {
        // Bed Schedule = All future scheduled sessions (today and beyond)
        // Includes both Active and Pre-Scheduled sessions
        // Excludes completed/discharged sessions
        var query = @"
            SELECT h.*, p.Name as PatientName, p.Age as PatientAge, p.MRN as PatientMRN,
                   d.Name as AssignedDoctorName,
                   n.Name as AssignedNurseName
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            LEFT JOIN Staff d ON h.AssignedDoctor = d.StaffID
            LEFT JOIN Staff n ON h.AssignedNurse = n.StaffID
            WHERE h.IsMovedToHistory = 0 
              AND h.IsDischarged = 0
              AND CAST(h.SessionDate AS DATE) >= CAST(GETUTCDATE() AS DATE)
            ORDER BY h.SessionDate ASC, h.SlotID ASC, h.BedNumber ASC";
        
        using var connection = _context.CreateConnection();
        var schedules = await connection.QueryAsync<HDSchedule>(query);
        return schedules.ToList();
    }

    public async Task<bool> MoveCompletedSessionsToHistoryAsync()
    {
        // Slot timings:
        // Slot 1: Morning (6:00 AM - 10:00 AM) - 4 hours
        // Slot 2: Afternoon (11:00 AM - 3:00 PM) - 4 hours
        // Slot 3: Evening (4:00 PM - 8:00 PM) - 4 hours
        // Slot 4: Night (9:00 PM - 1:00 AM) - 4 hours
        
        // After 5 hours from session start, mark as complete
        // If SessionStartTime exists, use it. Otherwise, use slot start time + session date
        
        var query = @"
            UPDATE HDSchedule
            SET IsMovedToHistory = 1,
                IsDischarged = 1,
                UpdatedAt = GETUTCDATE()
            WHERE IsDischarged = 0 
              AND IsMovedToHistory = 0
              AND (
                  -- Slot 1: Morning (6:00 AM - 10:00 AM) - move after 11:00 AM (5 hours from 6 AM)
                  (SlotID = 1 AND CAST(SessionDate AS DATE) = CAST(GETUTCDATE() AS DATE) AND CAST(GETUTCDATE() AS TIME) > '11:00:00')
                  OR
                  -- Slot 2: Afternoon (11:00 AM - 3:00 PM) - move after 4:00 PM (5 hours from 11 AM)
                  (SlotID = 2 AND CAST(SessionDate AS DATE) = CAST(GETUTCDATE() AS DATE) AND CAST(GETUTCDATE() AS TIME) > '16:00:00')
                  OR
                  -- Slot 3: Evening (4:00 PM - 8:00 PM) - move after 9:00 PM (5 hours from 4 PM)
                  (SlotID = 3 AND CAST(SessionDate AS DATE) = CAST(GETUTCDATE() AS DATE) AND CAST(GETUTCDATE() AS TIME) > '21:00:00')
                  OR
                  -- Slot 4: Night (9:00 PM - 1:00 AM) - move after 2:00 AM next day (5 hours from 9 PM)
                  (SlotID = 4 AND (
                      (CAST(SessionDate AS DATE) = CAST(DATEADD(DAY, -1, GETUTCDATE()) AS DATE) AND CAST(GETUTCDATE() AS TIME) > '02:00:00')
                      OR CAST(SessionDate AS DATE) < CAST(DATEADD(DAY, -1, GETUTCDATE()) AS DATE)
                  ))
                  OR
                  -- Any session from previous days (more than 24 hours old)
                  (CAST(SessionDate AS DATE) < CAST(GETUTCDATE() AS DATE))
              )";
        
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(query);
        return affected > 0;
    }

    public async Task<(int dialyserCount, int bloodTubingCount)> GetLatestEquipmentCountsAsync(int patientId)
    {
        // Get the most recent session for this patient to retrieve current equipment usage
        var query = @"
            SELECT DialyserReuseCount, BloodTubingReuse
            FROM HDSchedule
            WHERE PatientID = @PatientID
            ORDER BY SessionDate DESC, CreatedAt DESC
            OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY";
        
        using var connection = _context.CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<(int DialyserReuseCount, int BloodTubingReuse)>(
            query, 
            new { PatientID = patientId }
        );
        
        // If no previous session found, start from 0
        // Otherwise, increment the counts for the new session
        if (result.DialyserReuseCount == 0 && result.BloodTubingReuse == 0)
        {
            // Check if record exists at all
            var hasRecord = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM HDSchedule WHERE PatientID = @PatientID",
                new { PatientID = patientId }
            );
            
            if (hasRecord == 0)
            {
                // First session ever - start at 1
                return (1, 1);
            }
        }
        
        // Increment counts for new session
        return (result.DialyserReuseCount + 1, result.BloodTubingReuse + 1);
    }

    public async Task<IEnumerable<object>> GetIntraDialyticRecordsAsync(int scheduleId)
    {
        var query = @"
            SELECT 
                MonitoringID,
                ScheduleID,
                TimeRecorded,
                BloodPressure,
                PulseRate,
                Temperature,
                UFVolume,
                VenousPressure,
                ArterialPressure,
                BloodFlowRate,
                DialysateFlowRate,
                CurrentUFR,
                TMPPressure,
                Symptoms,
                Interventions,
                StaffInitials,
                RecordedBy,
                Notes,
                CreatedAt
            FROM IntraDialyticMonitoring 
            WHERE ScheduleID = @ScheduleID 
            ORDER BY TimeRecorded";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<object>(query, new { ScheduleID = scheduleId });
    }

    public async Task<bool> DeleteIntraDialyticRecordAsync(int recordId)
    {
        var query = "DELETE FROM IntraDialyticMonitoring WHERE MonitoringID = @RecordID";
        
        using var connection = _context.CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(query, new { RecordID = recordId });
        return rowsAffected > 0;
    }

    public async Task<IEnumerable<object>> GetPostDialysisMedicationsByScheduleIdAsync(int scheduleId)
    {
        var query = "SELECT * FROM PostDialysisMedications WHERE ScheduleID = @ScheduleID";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<object>(query, new { ScheduleID = scheduleId });
    }

    public async Task<int> CreateTreatmentAlertAsync(object alert)
    {
        var query = @"
            INSERT INTO TreatmentAlerts 
            (ScheduleID, PatientID, SessionDate, AlertType, AlertMessage, Severity, 
             Resolution, CreatedAt, CreatedBy)
            VALUES 
            (@ScheduleID, @PatientID, @SessionDate, @AlertType, @AlertMessage, @Severity,
             @Resolution, GETDATE(), @CreatedBy);
            SELECT CAST(SCOPE_IDENTITY() AS INT)";
        
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(query, alert);
    }

    public async Task<IEnumerable<object>> GetTreatmentAlertsByScheduleIdAsync(int scheduleId)
    {
        var query = "SELECT * FROM TreatmentAlerts WHERE ScheduleID = @ScheduleID";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<object>(query, new { ScheduleID = scheduleId });
    }
}
