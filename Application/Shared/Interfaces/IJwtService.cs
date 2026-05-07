using Application.Features.Commands.Auth.LoginUser;
using Domain.Entities;

namespace Application.Shared.Interfaces;

/// <summary>
/// Контракт сервиса генерации JWT-токенов.
/// Определяет ЧТО нужно бизнес-слою, но не КАК это реализуется.
/// </summary>
public interface IJwtService
{
    /// <summary>
    /// Генерирует JWT для аутентифицированного пользователя.
    /// </summary>
    LoginUserResult GenerateToken(User user);
}
