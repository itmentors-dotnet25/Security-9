namespace Domain.Exceptions;

public abstract class DomainException(string message, string errorCode, object? context = null) 
    : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
    public object? Context { get; } = context;
}
