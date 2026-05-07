using Web.Extensions;

namespace Web.Middleware;

/// <summary>
/// Добавляет X-Correlation-Id для трассировки запроса в логах и ответах.
/// </summary>
public class CorrelationIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ILogger<CorrelationIdMiddleware> logger)
    {
        var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault() 
                            ?? Guid.NewGuid().ToString("N");
        
        context.Items["CorrelationId"] = correlationId;
        context.Response.Headers["X-Correlation-Id"] = correlationId;
        
        // 🔹 Все логи внутри этого scope автоматически получат CorrelationId
        using var scope = logger.BeginCorrelationScope(context);
        await next(context);
    }
}
