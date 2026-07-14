using System.Threading.Tasks;
using PRN232.LMS.StudentService.Common;
using PRN232.LMS.StudentService.RequestModels;
using PRN232.LMS.StudentService.ResponseModels;

namespace PRN232.LMS.StudentService.Services;

public interface IStudentService
{
    Task<ApiResponse<PagedResultObject>> GetAllAsync(QueryParameters query);
    Task<ApiResponse<StudentResponse>> GetByIdAsync(int id);
    Task<ApiResponse<StudentResponse>> CreateAsync(StudentCreateRequest request);
    Task<ApiResponse<StudentResponse>> UpdateAsync(int id, StudentUpdateRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
