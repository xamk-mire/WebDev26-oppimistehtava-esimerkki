using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Moisture.Backend.Api.Models.Dtos;
using Moisture.Backend.Api.Models.Entities;
using Moisture.Backend.Api.Repositories;

namespace Moisture.Backend.Api.Services;

public class AuthService(IAuthRepository repo, IConfiguration config) : IAuthService
{
    public async Task<UserDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        var existing = await repo.GetByEmailAsync(request.Email, cancellationToken);
        if (existing is not null)
        {
            throw new InvalidOperationException("EMAIL_TAKEN");
        }

        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();

        var user = new User
        {
            Email = request.Email,
            Name = request.Name
        };

        user.PasswordHash = hasher.HashPassword(user, request.Password);

        var saved = await repo.AddAsync(user, cancellationToken);

        return new UserDto(saved.Id, saved.Email, saved.Name);
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await repo.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null)
        {
            throw new InvalidOperationException("INVALID_CREDENTIALS");
        }

        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed)
        {
            throw new InvalidOperationException("INVALID_CREDENTIALS");
        }

        var token = GenerateToken(user);
        var userDto = new UserDto(user.Id, user.Email, user.Name);
        return new LoginResponseDto(token, userDto);
    }

    private string GenerateToken(User user)
    {
        var jwtKey = config["JWT_SECRET"] ?? "dev-secret-change-me";
        var keyBytes = Encoding.UTF8.GetBytes(jwtKey);
        var creds = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("id", user.Id.ToString()),
            new Claim("email", user.Email)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

