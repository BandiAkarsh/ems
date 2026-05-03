using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMS.Core.Enums;

namespace EMS.Core.Entities;

public class LeaveRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    public LeaveType LeaveType { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }

    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign Keys
    public int EmployeeId { get; set; }
    public int? ApprovedById { get; set; }

    // Navigation Properties
    [ForeignKey("EmployeeId")]
    public virtual Employee? Employee { get; set; }

    [ForeignKey("ApprovedById")]
    public virtual Employee? ApprovedBy { get; set; }

    // Computed
    [NotMapped]
    public int TotalDays => (EndDate - StartDate).Days + 1;
}

public enum LeaveType
{
    Annual = 1,
    Sick = 2,
    Personal = 3,
    Maternity = 4,
    Paternity = 5
}