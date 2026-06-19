using PRN232.LMS.Services.CustomValidations;

namespace PRN232.LMS.Services.RequestModels;

public class StudentCreateRequest
{
    public string FullName { get; set; } = null!;

    [FptEmail]
    public string Email { get; set; } = null!;

    public DateTime DateOfBirth { get; set; }
}