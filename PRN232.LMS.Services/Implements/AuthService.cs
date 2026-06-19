using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Generic;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.RequestModels.Auth;
using PRN232.LMS.Services.ResponseModels.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PRN232.LMS.Services.Implements;

public class AuthService : IAuthService
{
    private readonly IGenericRepository<User> _userRepository;
    private readonly IGenericRepository<RefreshToken> _refreshRepository;
    private readonly IConfiguration _configuration;

    public AuthService(
        IGenericRepository<User> userRepository,
        IGenericRepository<RefreshToken> refreshRepository,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _refreshRepository = refreshRepository;
        _configuration = configuration;
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository
            .GetAll()
            .FirstOrDefaultAsync(x => x.Username == request.Username);

        if (user == null)
        {
            return ApiResponse<AuthResponse>
                .Fail("Username or password is incorrect");
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return ApiResponse<AuthResponse>
                .Fail("Username or password is incorrect");
        }

        var accessToken = GenerateAccessToken(user);

        var refreshTokenValue = GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            Token = refreshTokenValue,
            UserId = user.UserId,
            ExpiredAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };

        await _refreshRepository.AddAsync(refreshToken);
        await _refreshRepository.SaveChangesAsync();

        var response = new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            ExpiresIn = 3600
        };

        return ApiResponse<AuthResponse>
            .Ok(response, "Login successfully");
    }

    public async Task<ApiResponse<AuthResponse>> RefreshTokenAsync(
        RefreshTokenRequest request)
    {
        var oldToken = await _refreshRepository
            .GetAll()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x =>
                x.Token == request.RefreshToken &&
                !x.IsRevoked &&
                x.ExpiredAt > DateTime.UtcNow);

        if (oldToken == null)
        {
            return ApiResponse<AuthResponse>
                .Fail("Invalid refresh token");
        }

        oldToken.IsRevoked = true;

        _refreshRepository.Update(oldToken);

        var newAccessToken = GenerateAccessToken(oldToken.User);

        var newRefreshTokenValue = GenerateRefreshToken();

        var newRefreshToken = new RefreshToken
        {
            Token = newRefreshTokenValue,
            UserId = oldToken.UserId,
            ExpiredAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };

        await _refreshRepository.AddAsync(newRefreshToken);

        await _refreshRepository.SaveChangesAsync();

        var response = new AuthResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshTokenValue,
            ExpiresIn = 3600
        };

        return ApiResponse<AuthResponse>
            .Ok(response, "Token refreshed successfully");
    }

    private string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("UserId", user.UserId.ToString())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
        );

        var creds = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var expires = DateTime.UtcNow.AddMinutes(
            int.Parse(_configuration["Jwt:ExpiresInMinutes"]!)
        );

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        return Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
    }
}