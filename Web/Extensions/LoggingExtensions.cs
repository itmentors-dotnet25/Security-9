namespace Web.Extensions;

public static class LoggingExtensions
{
    public static IDisposable? BeginCorrelationScope(this ILogger logger, HttpContext context)
    {
        var correlationId = context.Items["CorrelationId"]?.ToString();
        return string.IsNullOrEmpty(correlationId) 
            ? NullScope.Instance 
            : logger.BeginScope(new Dictionary<string, object> 
            { 
                ["CorrelationId"] = correlationId 
            });
    }
    
    private class NullScope : IDisposable
    {
        public static NullScope Instance { get; } = new();
        public void Dispose() { }
    }
}
