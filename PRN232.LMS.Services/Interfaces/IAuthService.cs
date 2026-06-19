using PRN232.LMS.Services.RequestModels.Auth;
using PRN232.LMS.Services.ResponseModels.Auth;
using PRN232.LMS.Services.Common;

namespace PRN232.LMS.Services.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request);

    Task<ApiResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request);
}