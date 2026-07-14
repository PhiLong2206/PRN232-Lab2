using FluentValidation;
using PRN232.LMS.CourseService.RequestModels;

namespace PRN232.LMS.CourseService.Validators;

public class SemesterCreateRequestValidator : AbstractValidator<SemesterCreateRequest>
{
    public SemesterCreateRequestValidator()
    {
        RuleFor(x => x.SemesterName)
            .NotEmpty()
            .MaximumLength(100);
    }
}
