using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.RequestModels.Auth;

public class LoginRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}