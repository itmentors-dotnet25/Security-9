namespace Application.Features.Commands.Auth.SignInWithGoogle;

/// <summary>
/// Результат выполнения входа через Google.
/// </summary>
public record SignInWithGoogleResult(
    bool Success,
    string? AccessToken,    // JWT-токен при успехе
    string? ErrorCode,      // Код ошибки для разработчика
    string? ErrorMessage    // Сообщение об ошибке (не для клиента)
);
