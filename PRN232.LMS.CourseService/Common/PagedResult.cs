using System.Collections.Generic;

namespace PRN232.LMS.CourseService.Common;

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public Pagination Pagination { get; set; } = null!;
}
