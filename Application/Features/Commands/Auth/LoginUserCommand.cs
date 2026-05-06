using MediatR;

namespace Application.Features.Commands.Auth;

/// <summary>
/// Команда входа по логину/паролю с выдачей JWT.
/// </summary>
public record LoginUserCommand(string Identifier, string Password) 
    : IRequest<LoginUserResult>;

/// <summary>
/// Результат успешной аутентификации.
/// Соответствует стандартному ответу OAuth2/JWT для клиентов.
/// </summary>
public record LoginUserResult(string AccessToken, string TokenType, int ExpiresIn);
