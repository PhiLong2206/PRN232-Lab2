using FluentValidation;
using PRN232.LMS.CourseService.RequestModels;

namespace PRN232.LMS.CourseService.Validators;

public class EnrollmentCreateRequestValidator : AbstractValidator<EnrollmentCreateRequest>
{
    public EnrollmentCreateRequestValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0);
    }
}
