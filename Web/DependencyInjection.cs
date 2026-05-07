using System.Security.Claims;
using System.Text;
using Application.Features.Commands.Auth.SignInWithGoogle;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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
                // Читаем настройки из конфигурации.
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
            .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("Basic", _ => { })
            // 🔹 Google OAuth2
            .AddCookie() // Временная кука для корреляции запроса/ответа от Google
            .AddGoogle(options =>
            {
                var cfg = configuration.GetSection("Authentication:Google");
    
                // Базовая настройка
                options.ClientId = cfg["ClientId"]!;
                options.ClientSecret = cfg["ClientSecret"]!;
                options.CallbackPath = cfg["CallbackPath"] ?? "/signin-google";
                options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;

                // 🔹Получение параметра prompt 
                if (GetGooglePromptParameter(cfg) is { } promptValue)
                {
                    options.Events.OnRedirectToAuthorizationEndpoint = context =>
                    {
                        var separator = context.RedirectUri.Contains('?') ? "&" : "?";
                        context.RedirectUri += $"{separator}prompt={promptValue}";
                        context.Response.Redirect(context.RedirectUri);
                        return Task.CompletedTask;
                    };
                }
                
                // 🔹 Делегируем бизнес-логику через MediatR
                options.Events.OnTicketReceived = async context =>
                {
                    var sender = context.HttpContext.RequestServices.GetRequiredService<ISender>();
                    var correlationId = context.HttpContext.Items["CorrelationId"]?.ToString() ?? "unknown";
                
                    var googleId = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    var email = context.Principal?.FindFirst(ClaimTypes.Email)?.Value;
                    var name = context.Principal?.FindFirst(ClaimTypes.Name)?.Value;

                    if (string.IsNullOrEmpty(googleId) || string.IsNullOrEmpty(email))
                    {
                        context.Fail("Missing required claims from Google");
                        return;
                    }

                    // 🔹 Отправляем команду — вся логика в SignInWithGoogleHandler
                    var result = await sender.Send(
                        new SignInWithGoogleCommand(googleId, email, name, correlationId), 
                        context.HttpContext.RequestAborted);
                    
                    // 🔹 Сообщаем middleware, что редирект по умолчание не нужен. Мы сами обработаем ответ
                    context.HandleResponse();

                    HandleSignInResult(context.HttpContext, result);
                };
            
                options.Events.OnRemoteFailure = context => 
                {
                    context.HandleResponse(); // Не показывай стандартную страницу ошибки, я верну свой JSON
                    return HandleSignInError(context.HttpContext);
                };
            });

        // Глобальный обработчик исключений (ASP.NET Core 8+ IExceptionHandler)
        services.AddExceptionHandler<ExceptionHandler>();
        
        // Поддержка формата ответов ProblemDetails (RFC 7807)
        services.AddProblemDetails();

        return services;
    }
    
    // 🔹 Вспомогательные методы

    /// <summary>
    /// Обрабатывает успешный или неуспешный результат входа и выполняет редирект.
    /// </summary>
    private static void HandleSignInResult(HttpContext httpContext, SignInWithGoogleResult result)
    {
        if (httpContext.Response.HasStarted) return;
        
        var redirectUrl = result.Success && !string.IsNullOrEmpty(result.AccessToken)
            ? $"/api/auth/oauth-success?token={Uri.EscapeDataString(result.AccessToken)}"
            : $"/api/auth/oauth-success?error={Uri.EscapeDataString(result.ErrorCode ?? "unknown")}";
    
        httpContext.Response.Redirect(redirectUrl);
    }

    /// <summary>
    /// Обрабатывает ошибку аутентификации и возвращает стандартный JSON-ответ.
    /// </summary>
    private static Task HandleSignInError(HttpContext httpContext)
    {
        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        httpContext.Response.ContentType = "application/json";
    
        return httpContext.Response.WriteAsJsonAsync(new
        {
            error = "authentication_failed",
            message = "Please try logging in again"
        });
    }
    
    /// <summary>
    /// Возвращает значение параметра prompt для Google OAuth на основе конфигурации.
    /// Если режим "Auto" или значение невалидно — возвращает null (стандартное поведение Google).
    /// </summary>
    private static string? GetGooglePromptParameter(IConfigurationSection googleConfig)
    {
        var promptMode = googleConfig.GetValue<string>("PromptMode");
    
        return promptMode?.ToLowerInvariant() switch
        {
            "selectaccount" or "select_account" => "select_account",
            "consent" => "consent",
            "login" => "login",
            "none" => "none",
            "auto" or _ => null // null = стандартное поведение Google
        };
    }
}
