using FluentValidation;
using PRN232.LMS.Services.RequestModels;

namespace PRN232.LMS.Services.Validators;

public class SemesterCreateRequestValidator
    : AbstractValidator<SemesterCreateRequest>
{
    public SemesterCreateRequestValidator()
    {
        RuleFor(x => x.SemesterName)
            .NotEmpty()
            .MaximumLength(100);
    }
}