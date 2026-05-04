using EMS.Core.DTOs;
using EMS.Core.Enums;
using FluentValidation;
using System.Text.RegularExpressions;

namespace EMS.Core.Validators;

public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters")
            .MaximumLength(100).WithMessage("Username cannot exceed 100 characters");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .MaximumLength(100).WithMessage("Password cannot exceed 100 characters")
            .Must(password => Regex.IsMatch(password, @"[A-Z]"))
            .WithMessage("Password must contain at least one uppercase letter")
            .Must(password => Regex.IsMatch(password, @"[a-z]"))
            .WithMessage("Password must contain at least one lowercase letter")
            .Must(password => Regex.IsMatch(password, @"[0-9]"))
            .WithMessage("Password must contain at least one number")
            .Must(password => Regex.IsMatch(password, @"[!@#$%^&*(),.?"":{}|<>]"))
            .WithMessage("Password must contain at least one special character (!@#$%^&*()_+)");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Please enter a valid email address");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Invalid user role")
            .When(x => x.Role != default);

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("Valid employee ID is required")
            .When(x => x.EmployeeId.HasValue);
    }
}

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}

public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid user ID is required");

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters")
            .MaximumLength(100).WithMessage("Username cannot exceed 100 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Please enter a valid email address");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Invalid user role");
    }
}