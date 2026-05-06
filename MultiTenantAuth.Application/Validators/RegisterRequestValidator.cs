// Validates that all required fields are filled

using FluentValidation;
using MultiTenantAuth.Application.DTOs.Auth;

namespace MultiTenantAuth.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(255).WithMessage("First name cannot exceed 255 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(255).WithMessage("Last name cannot exceed 255 characters");

        RuleFor(x => x.TenantId)
            .NotEqual(Guid.Empty).WithMessage("Tenant ID is required");

        RuleFor(x => x.CampusId)
            .NotEqual(Guid.Empty).WithMessage("Campus ID is required");

        RuleFor(x => x.RoleId)
            .NotEqual(Guid.Empty).WithMessage("Role ID is required");
    }
}