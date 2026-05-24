using FluentValidation;
using MultiTenantAuth.Application.DTOs.Student;

namespace MultiTenantAuth.Application.Validators;

public class CreateStudentRequestValidator : AbstractValidator<CreateStudentRequest>
{
    public CreateStudentRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .Length(1, 100).WithMessage("First name must be between 1 and 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .Length(1, 100).WithMessage("Last name must be between 1 and 100 characters");

        RuleFor(x => x.RollNumber)
            .NotEmpty().WithMessage("Roll number is required")
            .Length(1, 20).WithMessage("Roll number must be between 1 and 20 characters");

        RuleFor(x => x.AdmissionNo)
            .NotEmpty().WithMessage("Admission number is required")
            .Length(1, 30).WithMessage("Admission number must be between 1 and 30 characters");

        RuleFor(x => x.DOB)
            .NotEmpty().WithMessage("Date of birth is required")
            .LessThan(DateTime.Today).WithMessage("Date of birth must be in the past");

        RuleFor(x => x.ClassId)
            .NotEmpty().WithMessage("Class ID is required");

        RuleFor(x => x.ParentName)
            .NotEmpty().WithMessage("Parent name is required")
            .Length(1, 100).WithMessage("Parent name must be between 1 and 100 characters");

        RuleFor(x => x.ParentPhone)
            .NotEmpty().WithMessage("Parent phone is required")
            .Length(10, 20).WithMessage("Parent phone must be between 10 and 20 characters");
    }
}