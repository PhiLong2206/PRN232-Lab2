using System;

namespace PRN232.LMS.StudentService.RequestModels;

public class StudentCreateRequest
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
}
