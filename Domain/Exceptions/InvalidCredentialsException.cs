namespace Domain.Exceptions;

/// <summary>
/// Бросается при неверном логине или пароле.
/// Маппится в 401 Unauthorized.
/// </summary>
public class InvalidCredentialsException(string message = "Invalid username or password", object? context = null) 
    : DomainException(message, ErrorCodes.InvalidCredentials, context);
