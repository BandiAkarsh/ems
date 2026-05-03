using EMS.Core.DTOs;
using FluentValidation;

namespace EMS.Core.Validators;

public class CreateAttendanceValidator : AbstractValidator<CreateAttendanceDto>
{
    public CreateAttendanceValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("Valid employee ID is required");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required")
            .LessThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Date cannot be in the future");

        RuleFor(x => x.ClockInTime)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Clock-in time cannot be in the future")
            .When(x => x.ClockInTime.HasValue);

        RuleFor(x => x.ClockOutTime)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Clock-out time cannot be in the future")
            .When(x => x.ClockOutTime.HasValue);

        RuleFor(x => x.Remarks)
            .MaximumLength(500).WithMessage("Remarks cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Remarks));

        RuleFor(x => x.OvertimeHours)
            .GreaterThanOrEqualTo(0).WithMessage("Overtime hours cannot be negative")
            .When(x => x.OvertimeHours.HasValue);
    }
}

public class UpdateAttendanceValidator : AbstractValidator<UpdateAttendanceDto>
{
    public UpdateAttendanceValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid attendance ID is required");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required");

        RuleFor(x => x.OvertimeHours)
            .GreaterThanOrEqualTo(0).WithMessage("Overtime hours cannot be negative")
            .When(x => x.OvertimeHours.HasValue);
    }
}

public class ClockInValidator : AbstractValidator<ClockInDto>
{
    public ClockInValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("Valid employee ID is required");

        RuleFor(x => x.ClockInTime)
            .NotEmpty().WithMessage("Clock-in time is required")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Clock-in time cannot be in the future");
    }
}

public class ClockOutValidator : AbstractValidator<ClockOutDto>
{
    public ClockOutValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("Valid employee ID is required");

        RuleFor(x => x.ClockOutTime)
            .NotEmpty().WithMessage("Clock-out time is required")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Clock-out time cannot be in the future");

        RuleFor(x => x.OvertimeHours)
            .GreaterThanOrEqualTo(0).WithMessage("Overtime hours cannot be negative")
            .When(x => x.OvertimeHours.HasValue);
    }
}