using FluentValidation;
using PRN232.LMS.Services.RequestModels;

namespace PRN232.LMS.Services.Validators;

public class EnrollmentCreateRequestValidator
    : AbstractValidator<EnrollmentCreateRequest>
{
    public EnrollmentCreateRequestValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0);

        RuleFor(x => x.CourseId)
            .GreaterThan(0);
    }
}