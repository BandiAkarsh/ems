namespace EMS.Core.DTOs;

public class AttendanceDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public DateTime? ClockInTime { get; set; }
    public DateTime? ClockOutTime { get; set; }
    public string? Remarks { get; set; }
    public bool IsLate { get; set; }
    public decimal? OvertimeHours { get; set; }
    public TimeSpan? WorkDuration { get; set; }
    public bool IsPresent { get; set; }
    public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAttendanceDto
{
    public DateTime Date { get; set; }
    public DateTime? ClockInTime { get; set; }
    public DateTime? ClockOutTime { get; set; }
    public string? Remarks { get; set; }
    public bool IsLate { get; set; }
    public decimal? OvertimeHours { get; set; }
    public int EmployeeId { get; set; }
}

public class UpdateAttendanceDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public DateTime? ClockInTime { get; set; }
    public DateTime? ClockOutTime { get; set; }
    public string? Remarks { get; set; }
    public bool IsLate { get; set; }
    public decimal? OvertimeHours { get; set; }
}

public class ClockInDto
{
    public int EmployeeId { get; set; }
    public DateTime ClockInTime { get; set; }
    public string? Remarks { get; set; }
}

public class ClockOutDto
{
    public int EmployeeId { get; set; }
    public DateTime ClockOutTime { get; set; }
    public string? Remarks { get; set; }
    public decimal? OvertimeHours { get; set; }
}