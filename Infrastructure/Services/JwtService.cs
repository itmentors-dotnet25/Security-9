using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Features.Commands.Auth.LoginUser;
using Application.Shared.Interfaces;
using Domain.Entities;
using Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

/// <summary>
/// Реализация генерации JWT через алгоритм HS256.
/// </summary>
public class JwtService(IOptions<JwtOptions> options) : IJwtService
{
    private readonly JwtOptions _jwt = options.Value;

    public LoginUserResult GenerateToken(User user)
    {
        // 1. Формируем набор утверждений (клеймов)
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.Name)
        };

        // 2. Создаём ключ подписи (HS256 требует минимум 32 символа / 256 бит)
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // 3. Создаём токен
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiresInMinutes),
            signingCredentials: creds
        );

        // 4. Сериализуем в строку и возвращаем результат в формате OAuth2
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return new LoginUserResult(
            AccessToken: tokenString,
            TokenType: "Bearer",
            ExpiresIn: _jwt.ExpiresInMinutes * 60 // OAuth2 стандарт: секунды
        );
    }
}
