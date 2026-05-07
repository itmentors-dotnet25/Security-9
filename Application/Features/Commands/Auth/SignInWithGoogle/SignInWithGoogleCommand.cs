using MediatR;

namespace Application.Features.Commands.Auth.SignInWithGoogle;

/// <summary>
/// Команда для завершения входа через Google OAuth.
/// Вызывается после успешного получения профиля от провайдера.
/// </summary>
/// <param name="ExternalId">Уникальный идентификатор пользователя в Google</param>
/// <param name="Email">Email из профиля Google</param>
/// <param name="Name">Отображаемое имя (опционально)</param>
/// <param name="CorrelationId">Идентификатор запроса для трассировки</param>
public record SignInWithGoogleCommand(
    string ExternalId,
    string Email,
    string? Name,
    string CorrelationId
) : IRequest<SignInWithGoogleResult>;
