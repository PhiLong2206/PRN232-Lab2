using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.CustomValidations;

public class FptEmailAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value == null)
            return ValidationResult.Success;

        var email = value.ToString();

        if (string.IsNullOrWhiteSpace(email))
            return ValidationResult.Success;

        if (!email.EndsWith("@fpt.edu.vn", StringComparison.OrdinalIgnoreCase))
        {
            return new ValidationResult(
                "Email must use FPT email format, example: student@fpt.edu.vn");
        }

        return ValidationResult.Success;
    }
}