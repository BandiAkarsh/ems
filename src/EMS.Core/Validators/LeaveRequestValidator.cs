using EMS.Core.DTOs;
using EMS.Core.Enums;
using FluentValidation;

namespace EMS.Core.Validators;

public class CreateLeaveRequestValidator : AbstractValidator<CreateLeaveRequestDto>
{
    public CreateLeaveRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("Valid employee ID is required");

        RuleFor(x => x.LeaveType)
            .IsInEnum().WithMessage("Invalid leave type")
            .NotEqual(LeaveType.Default).WithMessage("Leave type is required");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required")
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Start date cannot be in the past");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required")
            .GreaterThanOrEqualTo(x => x.StartDate).WithMessage("End date must be on or after start date");

        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Reason));
    }
}

public class ApproveLeaveRequestValidator : AbstractValidator<ApproveLeaveRequestDto>
{
    public ApproveLeaveRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid leave request ID is required");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid status")
            .NotEqual(LeaveStatus.Pending).WithMessage("Status must be Approved or Rejected");

        RuleFor(x => x.RejectionReason)
            .NotEmpty().WithMessage("Rejection reason is required when rejecting")
            .When(x => x.Status == LeaveStatus.Rejected);

        RuleFor(x => x.ApprovedById)
            .GreaterThan(0).WithMessage("Valid approver ID is required");
    }
}