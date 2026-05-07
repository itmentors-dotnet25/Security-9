namespace Application.Features.Commands.Auth.LoginUser;

/// <summary>
/// Результат успешной аутентификации.
/// Соответствует стандартному ответу OAuth2/JWT для клиентов.
/// </summary>
public record LoginUserResult(string AccessToken, string TokenType, int ExpiresIn);
