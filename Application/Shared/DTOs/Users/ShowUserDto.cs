using System.Security.Claims;
using Domain.Entities;

namespace Application.Shared.DTOs.Users;

/// <summary>
/// DTO для отображения профиля пользователя.
/// Умеет конструировать себя из ClaimsPrincipal (после успешной аутентификации).
/// </summary>
public record ShowUserDto(int Id, string Username, string Email, string Role)
{
    /// <summary>
    /// Создаёт DTO из аутентифицированного пользователя.
    /// </summary>
    public static ShowUserDto FromClaimsPrincipal(ClaimsPrincipal user) => new(
        Id: ParseClaimToInt(user, ClaimTypes.NameIdentifier),
        Username: user.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty,
        Email: user.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty,
        Role: user.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty
    );
    
    /// <summary>
    /// Создаёт DTO из модели User.
    /// </summary>
    public static ShowUserDto FromEntity(User user) => new(
        Id: user.Id,
        Username: user.Username,
        Email: user.Email,
        Role: user.Role.Name
    );

    // 🔹 Приватный хелпер для парсинга int-клеймов
    private static int ParseClaimToInt(ClaimsPrincipal user, string claimType) =>
        int.TryParse(user.FindFirst(claimType)?.Value, out var id) ? id : -1;
}
