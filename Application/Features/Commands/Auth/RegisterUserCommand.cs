using MediatR;

namespace Application.Features.Commands.Auth;

/// <summary>
/// Команда регистрации пользователя.
/// </summary>
/// <param name="Username">Имя пользователя</param>
/// <param name="Email">Email</param>
/// <param name="Password">Пароль (в открытом виде, хешируется в хендлере)</param>
public record RegisterUserCommand(string Username, string Email, string Password) 
    : IRequest<RegisterUserResult>;

/// <summary>
/// Результат успешной регистрации.
/// </summary>
public record RegisterUserResult(int Id, string Username, string Email);
