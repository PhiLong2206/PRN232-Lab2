namespace PRN232.LMS.CourseService.RequestModels;

public class CourseCreateRequest
{
    public string CourseName { get; set; } = null!;
    public int SemesterId { get; set; }
    public int SubjectId { get; set; }
}
