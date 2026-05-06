using FluentValidation;
using MultiTenantAuth.Application.DTOs.Tenant;

namespace MultiTenantAuth.Application.Validators;

public class CreateTenantRequestValidator : AbstractValidator<CreateTenantRequest>
{
    public CreateTenantRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tenant name is required")
            .MinimumLength(3).WithMessage("Tenant name must be at least 3 characters")
            .MaximumLength(255).WithMessage("Tenant name cannot exceed 255 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters");
    }
}