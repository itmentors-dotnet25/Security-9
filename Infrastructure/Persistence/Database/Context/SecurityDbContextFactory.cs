using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Persistence.Database.Context;

/// <summary>
/// Фабрика для создания DbContext при дизайне (миграции, EF Core CLI).
/// Не используется в runtime — только для dotnet ef commands.
/// </summary>
public class SecurityDbContextFactory : IDesignTimeDbContextFactory<SecurityDbContext>
{
    public SecurityDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? "Host=localhost;Port=5432;Database=security_db;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<SecurityDbContext>();
        optionsBuilder.UseNpgsql(connectionString, 
            b => b.MigrationsAssembly(typeof(SecurityDbContext).Assembly.FullName));

        return new SecurityDbContext(optionsBuilder.Options);
    }
}
