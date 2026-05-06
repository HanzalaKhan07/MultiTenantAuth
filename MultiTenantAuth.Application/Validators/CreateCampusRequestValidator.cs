using FluentValidation;
using MultiTenantAuth.Application.DTOs.Campus;

namespace MultiTenantAuth.Application.Validators;

public class CreateCampusRequestValidator : AbstractValidator<CreateCampusRequest>
{
    public CreateCampusRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Campus name is required")
            .MinimumLength(3).WithMessage("Campus name must be at least 3 characters")
            .MaximumLength(255).WithMessage("Campus name cannot exceed 255 characters");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Location is required")
            .MaximumLength(500).WithMessage("Location cannot exceed 500 characters");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required")
            .MaximumLength(20).WithMessage("Phone number cannot exceed 20 characters");
    }
}