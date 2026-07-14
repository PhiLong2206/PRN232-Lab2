using System.Threading.Tasks;
using PRN232.LMS.CourseService.Common;
using PRN232.LMS.CourseService.RequestModels;
using PRN232.LMS.CourseService.ResponseModels;

namespace PRN232.LMS.CourseService.Services;

public interface IEnrollmentService
{
    Task<ApiResponse<PagedResult<EnrollmentResponse>>> GetAllAsync(QueryParameters query);
    Task<ApiResponse<EnrollmentResponse>> GetByIdAsync(int id);
    Task<ApiResponse<EnrollmentResponse>> CreateAsync(EnrollmentCreateRequest request);
    Task<ApiResponse<EnrollmentResponse>> UpdateAsync(int id, EnrollmentUpdateRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<object>> GetByCourseIdAsync(int courseId, string? expand);
}
