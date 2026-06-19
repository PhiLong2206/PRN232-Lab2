using FluentValidation;
using PRN232.LMS.Services.RequestModels;

namespace PRN232.LMS.Services.Validators;

public class SubjectCreateRequestValidator
    : AbstractValidator<SubjectCreateRequest>
{
    public SubjectCreateRequestValidator()
    {
        RuleFor(x => x.SubjectCode)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.SubjectName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Credit)
            .InclusiveBetween(1, 10);
    }
}