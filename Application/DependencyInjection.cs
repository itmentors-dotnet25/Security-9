using Application.Shared.Pipeline;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application;

/// <summary>
/// Extension-методы для регистрации сервисов слоя Application.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // MediatR: сканирует сборку на предмет команд/запросов и хендлеров
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        // FluentValidation: регистрирует все валидаторы из сборки
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Pipeline: автоматическая валидация команд перед выполнением хендлера
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        
        return services;
    }
}
