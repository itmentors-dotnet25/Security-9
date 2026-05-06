using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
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
        
        // 🔹 Настройка аутентификации
        services.AddAuthentication(options =>
            {
                // Дефолтные схемы: если в контроллере не указано явно, используется Bearer
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                // Читаем настройки напрямую из конфигурации.
                // Используем тот же путь "Authentication:Jwt", что и при регистрации JwtOptions
                var jwtSection = configuration.GetSection("Authentication:Jwt");
    
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSection["Issuer"],
                    ValidAudience = jwtSection["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSection["SecretKey"] ?? string.Empty)),
                    ClockSkew = TimeSpan.Zero
                };
            })
            .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("Basic", _ => { });

        // Глобальный обработчик исключений (ASP.NET Core 8+ IExceptionHandler)
        services.AddExceptionHandler<ExceptionHandler>();
        
        // Поддержка формата ответов ProblemDetails (RFC 7807)
        services.AddProblemDetails();

        return services;
    }
}
