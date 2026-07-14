using System.Threading.Tasks;
using PRN232.LMS.IdentityService.Common;
using PRN232.LMS.IdentityService.RequestModels;
using PRN232.LMS.IdentityService.ResponseModels;

namespace PRN232.LMS.IdentityService.Services;

public interface IAuthService
{
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request);
    Task<ApiResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request);
}
