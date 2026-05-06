namespace Domain.Exceptions;

/// <summary>
/// Машиночитаемые коды бизнес-ошибок.
/// Используются в логах, мониторинге и ответах API (RFC 7807).
/// </summary>
public static class ErrorCodes
{
    // Auth / Users
    public const string UserDuplicate = "USER_DUPLICATE";
    public const string UserNotFound = "USER_NOT_FOUND";
    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    
    // Roles
    public const string RoleNotFound = "ROLE_NOT_FOUND";
    
    // OAuth
    public const string ExternalProviderError = "OAUTH_PROVIDER_ERROR";
    public const string EmailAlreadyLinked = "EMAIL_ALREADY_LINKED";
}
