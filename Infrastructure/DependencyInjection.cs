using Application.Shared.Interfaces;
using Infrastructure.Persistence.Database.Context;
using Infrastructure.Persistence.Database.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // EF Core + PostgreSQL
        services.AddDbContext<SecurityDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(SecurityDbContext).Assembly.FullName)
            ));

        // Репозитории (реализации контрактов из Application)
        services.AddScoped<IUserRepository, UserRepository>();

        // Инфраструктурные сервисы
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

        return services;
    }
}
