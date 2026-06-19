using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.RequestModels.Auth;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}