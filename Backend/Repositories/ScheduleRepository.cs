using Dapper;
using HDScheduler.API.Data;
using HDScheduler.API.Models;

namespace HDScheduler.API.Repositories;

public class ScheduleRepository : IScheduleRepository
{
    private readonly DapperContext _context;

    public ScheduleRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<List<Slot>> GetAllSlotsAsync()
    {
        var query = "SELECT * FROM Slots ORDER BY SlotID";
        using var connection = _context.CreateConnection();
        var slots = await connection.QueryAsync<Slot>(query);
        return slots.ToList();
    }

    public async Task<Slot?> GetSlotByIdAsync(int slotId)
    {
        var query = "SELECT * FROM Slots WHERE SlotID = @SlotID";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Slot>(query, new { SlotID = slotId });
    }

    public async Task<List<BedAssignment>> GetAssignmentsByDateAsync(DateTime date)
    {
        var query = @"SELECT * FROM BedAssignments 
                     WHERE CAST(AssignmentDate AS DATE) = CAST(@Date AS DATE) 
                     AND IsActive = 1";
        using var connection = _context.CreateConnection();
        var assignments = await connection.QueryAsync<BedAssignment>(query, new { Date = date });
        return assignments.ToList();
    }

    public async Task<List<BedAssignment>> GetActiveAssignmentsBySlotAsync(int slotId, DateTime date)
    {
        var query = @"SELECT * FROM BedAssignments 
                     WHERE SlotID = @SlotID 
                     AND CAST(AssignmentDate AS DATE) = CAST(@Date AS DATE)
                     AND IsActive = 1";
        using var connection = _context.CreateConnection();
        var assignments = await connection.QueryAsync<BedAssignment>(query, new { SlotID = slotId, Date = date });
        return assignments.ToList();
    }

    public async Task<int> CreateAssignmentAsync(BedAssignment assignment)
    {
        var query = @"INSERT INTO BedAssignments 
                     (PatientID, SlotID, BedNumber, AssignmentDate, IsActive, CreatedAt)
                     VALUES 
                     (@PatientID, @SlotID, @BedNumber, @AssignmentDate, 1, GETUTCDATE());
                     SELECT CAST(SCOPE_IDENTITY() AS INT)";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(query, assignment);
    }

    public async Task<bool> DischargeAssignmentAsync(int patientId)
    {
        var query = @"UPDATE BedAssignments 
                     SET IsActive = 0, DischargedAt = GETUTCDATE() 
                     WHERE PatientID = @PatientID AND IsActive = 1";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(query, new { PatientID = patientId });
        return affected > 0;
    }

    public async Task<BedAvailability> GetBedAvailabilityAsync(int slotId, DateTime date)
    {
        var slotQuery = "SELECT * FROM Slots WHERE SlotID = @SlotID";
        var assignmentsQuery = @"SELECT BedNumber FROM BedAssignments 
                                WHERE SlotID = @SlotID 
                                AND CAST(AssignmentDate AS DATE) = CAST(@Date AS DATE)
                                AND IsActive = 1";
        
        using var connection = _context.CreateConnection();
        var slot = await connection.QueryFirstOrDefaultAsync<Slot>(slotQuery, new { SlotID = slotId });
        
        if (slot == null)
        {
            return new BedAvailability 
            { 
                SlotID = slotId, 
                SlotName = "Unknown", 
                TotalBeds = 0, 
                OccupiedBeds = 0, 
                AvailableBeds = 0 
            };
        }

        var occupiedBeds = await connection.QueryAsync<int>(assignmentsQuery, new { SlotID = slotId, Date = date });
        var occupiedBedsList = occupiedBeds.ToList();
        var allBeds = Enumerable.Range(1, slot.BedCapacity).ToList();
        var availableBeds = allBeds.Except(occupiedBedsList).ToList();

        return new BedAvailability
        {
            SlotID = slot.SlotID,
            SlotName = slot.SlotName,
            TotalBeds = slot.BedCapacity,
            OccupiedBeds = occupiedBedsList.Count,
            AvailableBeds = availableBeds.Count,
            AvailableBedNumbers = availableBeds
        };
    }

    // Natural Language Query support methods
    public async Task<List<int>> GetOccupiedBeds(DateTime date, int? slotId)
    {
        // Sessions live in HDSchedule (BedAssignments is only written by the legacy
        // /api/schedule/assign endpoint and is normally empty). A bed is occupied
        // while its session has not been discharged / moved to history.
        var query = @"SELECT DISTINCT BedNumber FROM HDSchedule
                     WHERE CAST(SessionDate AS DATE) = CAST(@Date AS DATE)
                     AND BedNumber IS NOT NULL
                     AND IsDischarged = 0 AND IsMovedToHistory = 0";

        if (slotId.HasValue)
        {
            query += " AND SlotID = @SlotId";
        }

        using var connection = _context.CreateConnection();
        var beds = await connection.QueryAsync<int>(query, new { Date = date, SlotId = slotId });
        return beds.ToList();
    }

    public async Task<List<ScheduledPatientInfo>> GetScheduledPatients(DateTime date, int? slotId)
    {
        var query = @"
            SELECT 
                h.PatientID,
                p.Name AS PatientName,
                ISNULL(h.BedNumber, 0) AS BedNumber,
                h.SlotID,
                s.SlotName,
                CONVERT(VARCHAR(5), s.StartTime, 108) + ' - ' + CONVERT(VARCHAR(5), s.EndTime, 108) AS SessionTime
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            INNER JOIN Slots s ON h.SlotID = s.SlotID
            WHERE CAST(h.SessionDate AS DATE) = CAST(@Date AS DATE)";

        if (slotId.HasValue)
        {
            query += " AND h.SlotID = @SlotId";
        }

        query += " ORDER BY h.SlotID, h.BedNumber";

        using var connection = _context.CreateConnection();
        var patients = await connection.QueryAsync<ScheduledPatientInfo>(query, new { Date = date, SlotId = slotId });
        return patients.ToList();
    }

    public async Task<List<SlotUtilizationInfo>> GetSlotUtilization(DateTime date)
    {
        var query = @"
            SELECT 
                s.SlotID,
                s.SlotName,
                s.MaxBeds AS TotalBeds,
                COUNT(h.ScheduleID) AS OccupiedBeds,
                s.MaxBeds - COUNT(h.ScheduleID) AS AvailableBeds,
                CAST(COUNT(h.ScheduleID) * 100.0 / NULLIF(s.MaxBeds, 0) AS DECIMAL(5,2)) AS UtilizationRate
            FROM Slots s
            LEFT JOIN HDSchedule h ON s.SlotID = h.SlotID
                AND CAST(h.SessionDate AS DATE) = CAST(@Date AS DATE)
            GROUP BY s.SlotID, s.SlotName, s.MaxBeds
            ORDER BY s.SlotID";

        using var connection = _context.CreateConnection();
        var utilization = await connection.QueryAsync<SlotUtilizationInfo>(query, new { Date = date });
        return utilization.ToList();
    }

    public async Task<List<MissedAppointmentInfo>> GetMissedAppointments(DateTime dateFrom, DateTime dateTo)
    {
        var query = @"
            SELECT 
                h.PatientID,
                p.Name AS PatientName,
                h.SessionDate AS ScheduledDate,
                s.SlotName,
                ISNULL(h.BedNumber, 0) AS BedNumber,
                ISNULL(NULLIF(h.MissedReason, ''), 'Missed') AS Status
            FROM HDSchedule h
            INNER JOIN Patients p ON h.PatientID = p.PatientID
            INNER JOIN Slots s ON h.SlotID = s.SlotID
            WHERE CAST(h.SessionDate AS DATE) BETWEEN CAST(@DateFrom AS DATE) AND CAST(@DateTo AS DATE)
            AND h.IsMissed = 1
            ORDER BY h.SessionDate DESC";

        using var connection = _context.CreateConnection();
        var missed = await connection.QueryAsync<MissedAppointmentInfo>(query, new { DateFrom = dateFrom, DateTo = dateTo });
        return missed.ToList();
    }
}
