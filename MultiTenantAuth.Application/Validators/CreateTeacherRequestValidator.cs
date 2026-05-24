using FluentValidation;
using MultiTenantAuth.Application.DTOs.Teacher;

namespace MultiTenantAuth.Application.Validators;

public class CreateTeacherRequestValidator : AbstractValidator<CreateTeacherRequest>
{
    public CreateTeacherRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8);

        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);

        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.CNIC).NotEmpty();

        RuleFor(x => x.PhoneNumber).NotEmpty();

        RuleFor(x => x.Salary).GreaterThan(0);

        RuleFor(x => x.ExperienceYears).GreaterThanOrEqualTo(0);
    }
}