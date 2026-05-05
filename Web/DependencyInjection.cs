using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Web.Authentication.Basic;
using Web.Middleware;

namespace Web;

/// <summary>
/// Extension-методы для регистрации сервисов слоя Web.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddWeb(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Настройка поведения контроллеров (опционально)
        services.Configure<ApiBehaviorOptions>(options =>
        {
            // Подавляем автоматический 400 от атрибута [ApiController],
            // так как валидация уже обрабатывается через FluentValidation + Pipeline
            options.SuppressModelStateInvalidFilter = true;
        });
        
        // 🔹 Регистрация кастомной схемы Basic Auth
        services.AddAuthentication()
            .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>(
                "Basic", // ← Имя схемы (используется в [Authorize])
                options => { }); // ← Опции схемы (пока пустые)

        // Глобальный обработчик исключений (ASP.NET Core 8+ IExceptionHandler)
        services.AddExceptionHandler<ExceptionHandler>();
        
        // Поддержка формата ответов ProblemDetails (RFC 7807)
        services.AddProblemDetails();

        return services;
    }
}
