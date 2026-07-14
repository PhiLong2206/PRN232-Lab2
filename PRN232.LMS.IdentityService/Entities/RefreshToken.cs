using System;

namespace PRN232.LMS.IdentityService.Entities;

public class RefreshToken
{
    public int RefreshTokenId { get; set; }

    public string Token { get; set; } = null!;

    public DateTime ExpiredAt { get; set; }

    public bool IsRevoked { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;
}
