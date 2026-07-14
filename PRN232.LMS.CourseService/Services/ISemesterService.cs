using System.Threading.Tasks;
using PRN232.LMS.CourseService.Common;
using PRN232.LMS.CourseService.RequestModels;
using PRN232.LMS.CourseService.ResponseModels;

namespace PRN232.LMS.CourseService.Services;

public interface ISemesterService
{
    Task<ApiResponse<PagedResult<SemesterResponse>>> GetAllAsync(QueryParameters query);
    Task<ApiResponse<SemesterResponse>> GetByIdAsync(int id);
    Task<ApiResponse<SemesterResponse>> CreateAsync(SemesterCreateRequest request);
    Task<ApiResponse<SemesterResponse>> UpdateAsync(int id, SemesterUpdateRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
