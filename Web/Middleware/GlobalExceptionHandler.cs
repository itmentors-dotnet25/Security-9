using System.Net.Sockets;
using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Web.Middleware;

/// <summary>
/// Глобальный обработчик исключений через IExceptionHandler (ASP.NET Core 8+).
/// Маппит доменные и технические ошибки на ProblemDetails (RFC 7807).
/// </summary>
public class ExceptionHandler(ILogger<ExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken)
    {
        var correlationId = httpContext.Items["CorrelationId"]?.ToString() ?? "unknown";

        logger.LogError(exception, 
            "Unhandled exception: {ExceptionType} - {Message} (Path: {RequestPath}, CorrelationId: {CorrelationId})",
            exception.GetType().Name,
            exception.Message,
            httpContext.Request.Path,
            correlationId);

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Internal Server Error",
            Detail = "An unexpected error occurred. Please try again later.",
            Instance = httpContext.Request.Path,
            Extensions = { ["correlationId"] = correlationId }
        };

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        switch (exception)
        {
            case EntityNotFoundException notFound:
                httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                problemDetails.Status = StatusCodes.Status404NotFound;
                problemDetails.Title = "Resource Not Found";
                problemDetails.Detail = notFound.Message;
                problemDetails.Extensions["errorCode"] = notFound.ErrorCode;
                if (notFound.Context != null) problemDetails.Extensions["context"] = notFound.Context;
                break;

            case ConflictException conflict:
                httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                problemDetails.Status = StatusCodes.Status409Conflict;
                problemDetails.Title = "Data Conflict";
                problemDetails.Detail = conflict.Message;
                problemDetails.Extensions["errorCode"] = conflict.ErrorCode;
                if (conflict.Context != null) problemDetails.Extensions["context"] = conflict.Context;
                break;

            case FluentValidation.ValidationException validation:
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Validation Error";
                problemDetails.Detail = "One or more validation errors occurred.";
                problemDetails.Extensions["errors"] = FormatValidationErrors(validation.Errors);
                break;

            case ArgumentException argument:
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Bad Request";
                problemDetails.Detail = argument.Message;
                break;

            case DbUpdateException dbEx when dbEx.InnerException?.Message.Contains("23505") == true:
                httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                problemDetails.Status = StatusCodes.Status409Conflict;
                problemDetails.Title = "Data Conflict";
                problemDetails.Detail = "A record with the same unique data already exists.";
                break;

            case NpgsqlException npgsql when IsConnectionError(npgsql):
            case SocketException:
            case InvalidOperationException transient 
                when transient.Message.Contains("transient failure", StringComparison.OrdinalIgnoreCase):
                
                httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                problemDetails.Status = StatusCodes.Status503ServiceUnavailable;
                problemDetails.Title = "Service Unavailable";
                problemDetails.Detail = "Please try again later.";
                httpContext.Response.Headers.RetryAfter = "30";
                break;
            
            case InvalidCredentialsException domainEx when domainEx.ErrorCode == ErrorCodes.InvalidCredentials:
                httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                problemDetails.Status = StatusCodes.Status401Unauthorized;
                problemDetails.Title = "Invalid Credentials";
                problemDetails.Detail = domainEx.Message;
                problemDetails.Extensions["errorCode"] = domainEx.ErrorCode;
                break;

            default:
                break;
        }

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }

    private static Dictionary<string, string[]> FormatValidationErrors(
        IEnumerable<FluentValidation.Results.ValidationFailure> errors) =>
        errors.GroupBy(e => e.PropertyName)
              .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

    private static bool IsConnectionError(NpgsqlException ex)
    {
        var msg = ex.Message.ToLowerInvariant();
        return msg.Contains("failed to connect") ||
               msg.Contains("connection refused") ||
               msg.Contains("no connection could be made") ||
               msg.Contains("timeout") ||
               msg.Contains("host unreachable") ||
               ex.InnerException is SocketException;
    }
}
