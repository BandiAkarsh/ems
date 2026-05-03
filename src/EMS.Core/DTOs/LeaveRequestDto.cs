using EMS.Core.Enums;

namespace EMS.Core.DTOs;

public class LeaveRequestDto
{
    public int Id { get; set; }
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
    public LeaveStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public int? ApprovedById { get; set; }
    public string? ApprovedByName { get; set; }
    public int TotalDays { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateLeaveRequestDto
{
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
    public int EmployeeId { get; set; }
}

public class UpdateLeaveRequestDto
{
    public int Id { get; set; }
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
    public LeaveStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public int? ApprovedById { get; set; }
}

public class ApproveLeaveRequestDto
{
    public int Id { get; set; }
    public LeaveStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public int ApprovedById { get; set; }
}