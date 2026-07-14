using System;

namespace PRN232.LMS.CourseService.RequestModels;

public class EnrollmentUpdateRequest
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollDate { get; set; }
    public string Status { get; set; } = null!;
}
