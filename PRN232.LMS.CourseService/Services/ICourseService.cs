using System.Threading.Tasks;
using PRN232.LMS.CourseService.Common;
using PRN232.LMS.CourseService.RequestModels;
using PRN232.LMS.CourseService.ResponseModels;

namespace PRN232.LMS.CourseService.Services;

public interface ICourseService
{
    Task<ApiResponse<PagedResult<CourseResponse>>> GetAllAsync(QueryParameters query);
    Task<ApiResponse<CourseResponse>> GetByIdAsync(int id);
    Task<ApiResponse<CourseResponse>> CreateAsync(CourseCreateRequest request);
    Task<ApiResponse<CourseResponse>> UpdateAsync(int id, CourseUpdateRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
