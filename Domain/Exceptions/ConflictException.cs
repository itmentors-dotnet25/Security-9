namespace Domain.Exceptions;

public class ConflictException(
    string message, 
    string errorCode, 
    object? context = null) 
    : DomainException(message, errorCode, context);
