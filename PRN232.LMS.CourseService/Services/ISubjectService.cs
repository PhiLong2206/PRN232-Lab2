using System.Threading.Tasks;
using PRN232.LMS.CourseService.Common;
using PRN232.LMS.CourseService.RequestModels;
using PRN232.LMS.CourseService.ResponseModels;

namespace PRN232.LMS.CourseService.Services;

public interface ISubjectService
{
    Task<ApiResponse<PagedResult<SubjectResponse>>> GetAllAsync(QueryParameters query);
    Task<ApiResponse<SubjectResponse>> GetByIdAsync(int id);
    Task<ApiResponse<SubjectResponse>> CreateAsync(SubjectCreateRequest request);
    Task<ApiResponse<SubjectResponse>> UpdateAsync(int id, SubjectUpdateRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
