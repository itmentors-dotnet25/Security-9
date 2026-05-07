using MediatR;

namespace Application.Features.Commands.Auth.RegisterUser;

/// <summary>
/// Команда регистрации пользователя.
/// </summary>
/// <param name="Username">Имя пользователя</param>
/// <param name="Email">Email</param>
/// <param name="Password">Пароль (в открытом виде, хешируется в хендлере)</param>
public record RegisterUserCommand(string Username, string Email, string Password) 
    : IRequest<RegisterUserResult>;
