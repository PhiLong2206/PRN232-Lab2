namespace PRN232.LMS.StudentService.Common;

public class QueryParameters
{
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;
    public string? Search { get; set; }
    public string? Sort { get; set; }
    public string? Expand { get; set; }
    public string? Fields { get; set; }
}
