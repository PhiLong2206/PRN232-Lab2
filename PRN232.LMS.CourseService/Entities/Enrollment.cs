using System;

namespace PRN232.LMS.CourseService.Entities;

public class Enrollment
{
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public Course Course { get; set; } = null!;

    public DateTime EnrollDate { get; set; }

    public string Status { get; set; } = null!;
}
