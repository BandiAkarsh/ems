using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Core.Entities;

public class Attendance
{
    [Key]
    public int Id { get; set; }

    [Required]
    public DateTime Date { get; set; }

    public DateTime? ClockInTime { get; set; }

    public DateTime? ClockOutTime { get; set; }

    [MaxLength(500)]
    public string? Remarks { get; set; }

    public bool IsLate { get; set; } = false;

    [Column(TypeName = "decimal(5,2)")]
    public decimal? OvertimeHours { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Foreign Keys
    public int EmployeeId { get; set; }

    // Navigation Properties
    [ForeignKey("EmployeeId")]
    public virtual Employee? Employee { get; set; }

    // Computed
    [NotMapped]
    public TimeSpan? WorkDuration => ClockOutTime.HasValue && ClockInTime.HasValue
        ? ClockOutTime.Value - ClockInTime.Value
        : null;

    [NotMapped]
    public bool IsPresent => ClockInTime.HasValue;
}