using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HDScheduler.API.DTOs;
using HDScheduler.API.Data;
using Dapper;

namespace HDScheduler.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,HOD")]
public class ReportsController : ControllerBase
{
    private readonly DapperContext _context;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(DapperContext context, ILogger<ReportsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("patient-volume")]
    public async Task<ActionResult<ApiResponse<PatientVolumeReport>>> GetPatientVolume(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var start = startDate ?? DateTime.Now.AddMonths(-1);
            var end = endDate ?? DateTime.Now;
            var startStr = start.ToString("yyyy-MM-dd");
            var endStr = end.ToString("yyyy-MM-dd");

            using var connection = _context.CreateConnection();
            
            var dailyVolume = await connection.QueryAsync<DailyVolume>(@"
                SELECT 
                    CAST(h.SessionDate AS DATE) as Date,
                    COUNT(DISTINCT h.PatientID) as PatientCount
                FROM HDSchedule h
                WHERE h.SessionDate >= @StartDate AND h.SessionDate <= @EndDate
                    AND h.IsMovedToHistory = 0
                GROUP BY CAST(h.SessionDate AS DATE)
                ORDER BY CAST(h.SessionDate AS DATE)",
                new { StartDate = startStr, EndDate = endStr });

            var volumeBySlot = await connection.QueryAsync<SlotVolume>(@"
                SELECT 
                    s.SlotName,
                    COUNT(h.ScheduleID) as TotalAssignments,
                    COUNT(DISTINCT h.PatientID) as UniquePatients
                FROM HDSchedule h
                JOIN Slots s ON h.SlotID = s.SlotID
                WHERE h.SessionDate >= @StartDate AND h.SessionDate <= @EndDate
                    AND h.IsMovedToHistory = 0
                GROUP BY s.SlotName",
                new { StartDate = startStr, EndDate = endStr });

            var totalPatients = await connection.QueryFirstOrDefaultAsync<int>(
                @"SELECT COUNT(DISTINCT PatientID) FROM HDSchedule 
                  WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate AND IsMovedToHistory = 0",
                new { StartDate = startStr, EndDate = endStr });

            var totalSessions = await connection.QueryFirstOrDefaultAsync<int>(
                @"SELECT COUNT(*) FROM HDSchedule 
                  WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate AND IsMovedToHistory = 0",
                new { StartDate = startStr, EndDate = endStr });

            var report = new PatientVolumeReport
            {
                StartDate = start,
                EndDate = end,
                TotalPatients = totalPatients,
                TotalSessions = totalSessions,
                DailyVolume = dailyVolume.ToList(),
                VolumeBySlot = volumeBySlot.ToList()
            };

            return Ok(ApiResponse<PatientVolumeReport>.SuccessResponse(report));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating patient volume report");
            return StatusCode(500, ApiResponse<PatientVolumeReport>.ErrorResponse("Error generating report"));
        }
    }

    [HttpGet("occupancy-rates")]
    public async Task<ActionResult<ApiResponse<OccupancyReport>>> GetOccupancyRates(
        [FromQuery] DateTime? date = null)
    {
        try
        {
            var targetDate = date ?? DateTime.Now;
            var dateStr = targetDate.ToString("yyyy-MM-dd");

            using var connection = _context.CreateConnection();
            
            var slotOccupancy = await connection.QueryAsync<SlotOccupancy>(@"
                SELECT 
                    s.SlotID,
                    s.SlotName,
                    s.MaxBeds,
                    COUNT(DISTINCT h.BedNumber) as OccupiedBeds,
                    CASE WHEN s.MaxBeds > 0 
                        THEN CAST(COUNT(DISTINCT h.BedNumber) * 100.0 / s.MaxBeds as decimal(5,2)) 
                        ELSE 0 END as OccupancyRate
                FROM Slots s
                LEFT JOIN HDSchedule h ON s.SlotID = h.SlotID 
                    AND h.SessionDate = @TargetDate
                    AND h.BedNumber IS NOT NULL
                    AND h.IsDischarged = 0
                    AND h.IsMovedToHistory = 0
                    AND h.SessionStatus NOT IN ('Cancelled', 'Missed')
                WHERE s.IsActive = 1
                GROUP BY s.SlotID, s.SlotName, s.MaxBeds
                ORDER BY s.SlotID",
                new { TargetDate = dateStr });

            var totalBeds = slotOccupancy.Sum(s => s.MaxBeds);
            var totalOccupied = slotOccupancy.Sum(s => s.OccupiedBeds);
            var overallOccupancyRate = totalBeds > 0 ? (decimal)totalOccupied * 100 / totalBeds : 0;

            var report = new OccupancyReport
            {
                ReportDate = targetDate,
                TotalBeds = totalBeds,
                OccupiedBeds = totalOccupied,
                AvailableBeds = totalBeds - totalOccupied,
                OverallOccupancyRate = overallOccupancyRate,
                SlotOccupancy = slotOccupancy.ToList()
            };

            return Ok(ApiResponse<OccupancyReport>.SuccessResponse(report));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating occupancy report");
            return StatusCode(500, ApiResponse<OccupancyReport>.ErrorResponse("Error generating report"));
        }
    }

    [HttpGet("treatment-completion")]
    public async Task<ActionResult<ApiResponse<TreatmentCompletionReport>>> GetTreatmentCompletion(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var start = startDate ?? DateTime.Now.AddMonths(-1);
            var end = endDate ?? DateTime.Now;
            var startStr = start.ToString("yyyy-MM-dd");
            var endStr = end.ToString("yyyy-MM-dd");

            using var connection = _context.CreateConnection();
            
            var totalSessions = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT COUNT(*) FROM HDSchedule 
                WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate
                    AND IsMovedToHistory = 0",
                new { StartDate = startStr, EndDate = endStr });

            var completedSessions = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT COUNT(*) FROM HDSchedule 
                WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate 
                    AND SessionStatus = 'Completed'
                    AND IsMovedToHistory = 0",
                new { StartDate = startStr, EndDate = endStr });

            var patientCompletion = await connection.QueryAsync<PatientCompletion>(@"
                SELECT 
                    p.PatientID,
                    p.Name as PatientName,
                    COUNT(h.ScheduleID) as TotalSessions,
                    SUM(CASE WHEN h.SessionStatus = 'Completed' THEN 1 ELSE 0 END) as CompletedSessions,
                    CAST(SUM(CASE WHEN h.SessionStatus = 'Completed' THEN 1 ELSE 0 END) * 100.0 / COUNT(h.ScheduleID) as decimal(5,2)) as CompletionRate
                FROM Patients p
                INNER JOIN HDSchedule h ON p.PatientID = h.PatientID 
                    AND h.SessionDate >= @StartDate AND h.SessionDate <= @EndDate
                    AND h.IsMovedToHistory = 0
                GROUP BY p.PatientID, p.Name
                HAVING COUNT(h.ScheduleID) > 0
                ORDER BY CompletionRate DESC",
                new { StartDate = startStr, EndDate = endStr });

            var report = new TreatmentCompletionReport
            {
                StartDate = start,
                EndDate = end,
                TotalSessions = totalSessions,
                CompletedSessions = completedSessions,
                CompletionRate = totalSessions > 0 ? (decimal)completedSessions * 100 / totalSessions : 0,
                PatientCompletion = patientCompletion.ToList()
            };

            return Ok(ApiResponse<TreatmentCompletionReport>.SuccessResponse(report));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating treatment completion report");
            return StatusCode(500, ApiResponse<TreatmentCompletionReport>.ErrorResponse("Error generating report"));
        }
    }

    [HttpGet("staff-performance")]
    public async Task<ActionResult<ApiResponse<List<StaffPerformance>>>> GetStaffPerformance(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var start = startDate ?? DateTime.Now.AddMonths(-1);
            var end = endDate ?? DateTime.Now;
            var startStr = start.ToString("yyyy-MM-dd");
            var endStr = end.ToString("yyyy-MM-dd");

            using var connection = _context.CreateConnection();
            
            var performance = await connection.QueryAsync<StaffPerformance>(@"
                SELECT 
                    s.StaffID,
                    s.Name as StaffName,
                    s.Role,
                    (SELECT COUNT(*) FROM HDSchedule h 
                     WHERE (h.AssignedDoctor = s.StaffID OR h.AssignedNurse = s.StaffID)
                       AND h.SessionDate >= @StartDate AND h.SessionDate <= @EndDate
                       AND h.IsMovedToHistory = 0) as SessionsHandled,
                    (SELECT AVG(
                        CASE WHEN h2.TreatmentStartTime IS NOT NULL AND h2.TreatmentCompletionTime IS NOT NULL
                            THEN DATEDIFF(MINUTE, CAST(h2.TreatmentStartTime AS DATETIME), CAST(h2.TreatmentCompletionTime AS DATETIME))
                            ELSE NULL END)
                     FROM HDSchedule h2 
                     WHERE (h2.AssignedDoctor = s.StaffID OR h2.AssignedNurse = s.StaffID)
                       AND h2.SessionDate >= @StartDate AND h2.SessionDate <= @EndDate
                       AND h2.IsMovedToHistory = 0
                       AND h2.TreatmentStartTime IS NOT NULL 
                       AND h2.TreatmentCompletionTime IS NOT NULL) as AvgSessionDuration,
                    (SELECT COUNT(*) FROM HDSchedule h3 
                     WHERE (h3.AssignedDoctor = s.StaffID OR h3.AssignedNurse = s.StaffID)
                       AND h3.SessionDate >= @StartDate AND h3.SessionDate <= @EndDate
                       AND h3.SessionStatus = 'Completed'
                       AND h3.IsMovedToHistory = 0) as CompletedSessions
                FROM Staff s
                WHERE s.IsActive = 1
                ORDER BY SessionsHandled DESC",
                new { StartDate = startStr, EndDate = endStr });

            return Ok(ApiResponse<List<StaffPerformance>>.SuccessResponse(performance.ToList()));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating staff performance report");
            return StatusCode(500, ApiResponse<List<StaffPerformance>>.ErrorResponse("Error generating report"));
        }
    }

    [HttpGet("monthly-summary")]
    public async Task<ActionResult<ApiResponse<MonthlySummary>>> GetMonthlySummary(
        [FromQuery] int? year = null,
        [FromQuery] int? month = null)
    {
        try
        {
            var targetYear = year ?? DateTime.Now.Year;
            var targetMonth = month ?? DateTime.Now.Month;
            var startDate = new DateTime(targetYear, targetMonth, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            var startStr = startDate.ToString("yyyy-MM-dd");
            var endStr = endDate.ToString("yyyy-MM-dd");

            using var connection = _context.CreateConnection();
            
            var totalPatients = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT COUNT(DISTINCT PatientID) FROM HDSchedule 
                WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate
                    AND IsMovedToHistory = 0",
                new { StartDate = startStr, EndDate = endStr });

            var totalSessions = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT COUNT(*) FROM HDSchedule 
                WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate
                    AND IsMovedToHistory = 0",
                new { StartDate = startStr, EndDate = endStr });

            var completedSessions = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT COUNT(*) FROM HDSchedule 
                WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate 
                    AND SessionStatus = 'Completed'
                    AND IsMovedToHistory = 0",
                new { StartDate = startStr, EndDate = endStr });

            var totalCapacity = await connection.QueryFirstOrDefaultAsync<int>(
                "SELECT ISNULL(SUM(MaxBeds), 0) FROM Slots WHERE IsActive = 1");

            var daysWithSchedules = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT COUNT(DISTINCT SessionDate) FROM HDSchedule 
                WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate
                    AND IsMovedToHistory = 0
                    AND BedNumber IS NOT NULL",
                new { StartDate = startStr, EndDate = endStr });

            var totalOccupiedBedDays = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT COUNT(*) FROM HDSchedule 
                WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate
                    AND IsMovedToHistory = 0
                    AND BedNumber IS NOT NULL
                    AND SessionStatus NOT IN ('Cancelled', 'Missed')",
                new { StartDate = startStr, EndDate = endStr });

            decimal avgOccupancy = 0;
            if (totalCapacity > 0 && daysWithSchedules > 0)
            {
                avgOccupancy = (decimal)totalOccupiedBedDays * 100 / (totalCapacity * daysWithSchedules);
            }

            var newPatients = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT COUNT(*) FROM Patients 
                WHERE CreatedAt >= @StartDate AND CreatedAt <= @EndDate",
                new { StartDate = startDate, EndDate = endDate });

            var summary = new MonthlySummary
            {
                Year = targetYear,
                Month = targetMonth,
                TotalPatients = totalPatients,
                NewPatients = newPatients,
                TotalSessions = totalSessions,
                CompletedSessions = completedSessions,
                CompletionRate = totalSessions > 0 ? (decimal)completedSessions * 100 / totalSessions : 0,
                AverageOccupancyRate = Math.Round(avgOccupancy, 1)
            };

            return Ok(ApiResponse<MonthlySummary>.SuccessResponse(summary));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating monthly summary");
            return StatusCode(500, ApiResponse<MonthlySummary>.ErrorResponse("Error generating summary"));
        }
    }

    [HttpGet("yearly-summary")]
    public async Task<ActionResult<ApiResponse<YearlySummary>>> GetYearlySummary([FromQuery] int? year = null)
    {
        try
        {
            var targetYear = year ?? DateTime.Now.Year;
            var startStr = $"{targetYear}-01-01";
            var endStr = $"{targetYear}-12-31";

            using var connection = _context.CreateConnection();
            
            var monthlyBreakdown = await connection.QueryAsync<MonthlyBreakdown>(@"
                SELECT 
                    MONTH(CAST(h.SessionDate AS DATE)) as [Month],
                    COUNT(*) as TotalSessions,
                    COUNT(DISTINCT h.PatientID) as UniquePatients,
                    SUM(CASE WHEN h.SessionStatus = 'Completed' THEN 1 ELSE 0 END) as CompletedSessions
                FROM HDSchedule h
                WHERE h.SessionDate >= @StartDate AND h.SessionDate <= @EndDate
                    AND h.IsMovedToHistory = 0
                GROUP BY MONTH(CAST(h.SessionDate AS DATE))
                ORDER BY MONTH(CAST(h.SessionDate AS DATE))",
                new { StartDate = startStr, EndDate = endStr });

            var totalPatients = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT COUNT(DISTINCT PatientID) FROM HDSchedule 
                WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate
                    AND IsMovedToHistory = 0",
                new { StartDate = startStr, EndDate = endStr });

            var totalSessions = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT COUNT(*) FROM HDSchedule 
                WHERE SessionDate >= @StartDate AND SessionDate <= @EndDate
                    AND IsMovedToHistory = 0",
                new { StartDate = startStr, EndDate = endStr });

            var summary = new YearlySummary
            {
                Year = targetYear,
                TotalPatients = totalPatients,
                TotalSessions = totalSessions,
                MonthlyBreakdown = monthlyBreakdown.ToList()
            };

            return Ok(ApiResponse<YearlySummary>.SuccessResponse(summary));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating yearly summary");
            return StatusCode(500, ApiResponse<YearlySummary>.ErrorResponse("Error generating summary"));
        }
    }
}

// Report DTOs
public class PatientVolumeReport
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalPatients { get; set; }
    public int TotalSessions { get; set; }
    public List<DailyVolume> DailyVolume { get; set; } = new();
    public List<SlotVolume> VolumeBySlot { get; set; } = new();
}

public class DailyVolume
{
    public DateTime Date { get; set; }
    public int PatientCount { get; set; }
}

public class SlotVolume
{
    public string SlotName { get; set; } = string.Empty;
    public int TotalAssignments { get; set; }
    public int UniquePatients { get; set; }
}

public class OccupancyReport
{
    public DateTime ReportDate { get; set; }
    public int TotalBeds { get; set; }
    public int OccupiedBeds { get; set; }
    public int AvailableBeds { get; set; }
    public decimal OverallOccupancyRate { get; set; }
    public List<SlotOccupancy> SlotOccupancy { get; set; } = new();
}

public class SlotOccupancy
{
    public int SlotID { get; set; }
    public string SlotName { get; set; } = string.Empty;
    public int MaxBeds { get; set; }
    public int OccupiedBeds { get; set; }
    public decimal OccupancyRate { get; set; }
}

public class TreatmentCompletionReport
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalSessions { get; set; }
    public int CompletedSessions { get; set; }
    public decimal CompletionRate { get; set; }
    public List<PatientCompletion> PatientCompletion { get; set; } = new();
}

public class PatientCompletion
{
    public int PatientID { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public int TotalSessions { get; set; }
    public int CompletedSessions { get; set; }
    public decimal CompletionRate { get; set; }
}

public class StaffPerformance
{
    public int StaffID { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int SessionsHandled { get; set; }
    public int? AvgSessionDuration { get; set; }
    public int CompletedSessions { get; set; }
}

public class MonthlySummary
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int TotalPatients { get; set; }
    public int NewPatients { get; set; }
    public int TotalSessions { get; set; }
    public int CompletedSessions { get; set; }
    public decimal CompletionRate { get; set; }
    public decimal AverageOccupancyRate { get; set; }
}

public class YearlySummary
{
    public int Year { get; set; }
    public int TotalPatients { get; set; }
    public int TotalSessions { get; set; }
    public List<MonthlyBreakdown> MonthlyBreakdown { get; set; } = new();
}

public class MonthlyBreakdown
{
    public int Month { get; set; }
    public int TotalSessions { get; set; }
    public int UniquePatients { get; set; }
    public int CompletedSessions { get; set; }
}
