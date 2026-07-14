using FluentValidation;
using PRN232.LMS.CourseService.RequestModels;

namespace PRN232.LMS.CourseService.Validators;

public class CourseCreateRequestValidator : AbstractValidator<CourseCreateRequest>
{
    public CourseCreateRequestValidator()
    {
        RuleFor(x => x.CourseName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.SemesterId)
            .GreaterThan(0);

        RuleFor(x => x.SubjectId)
            .GreaterThan(0);
    }
}
