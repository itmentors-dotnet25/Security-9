namespace Application.Features.Commands.Auth.RegisterUser;

/// <summary>
/// Результат успешной регистрации.
/// </summary>
public record RegisterUserResult(int Id, string Username, string Email);
