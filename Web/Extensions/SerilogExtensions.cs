using Serilog;
using Serilog.Events;

namespace Web.Extensions;

public static class SerilogExtensions
{
    public static WebApplicationBuilder AddCustomSerilog(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, services, configuration) =>
            configuration.ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                // Дополнительные программные настройки, если нужны:
                .MinimumLevel.Override("Application", LogEventLevel.Debug));
        
        return builder;
    }
}
