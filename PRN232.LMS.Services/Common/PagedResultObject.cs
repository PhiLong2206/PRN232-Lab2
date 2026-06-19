namespace PRN232.LMS.Services.Common;

public class PagedResultObject
{
    public List<object> Items { get; set; } = new();

    public Pagination Pagination { get; set; } = null!;
}
