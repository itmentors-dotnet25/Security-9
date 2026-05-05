namespace Domain.Exceptions;

/// <summary>
/// Бросается, когда сущность не найдена по идентификатору (HTTP 404).
/// </summary>
public class EntityNotFoundException(string message, string errorCode, object? context = null) 
    : DomainException(message, errorCode, context);
