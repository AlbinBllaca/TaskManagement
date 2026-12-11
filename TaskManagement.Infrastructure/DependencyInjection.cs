using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("TaskDb")
            ?? throw new InvalidOperationException(
                "Connection string 'TaskDb' nuk u gjet në konfigurim.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Application njeh vetëm ndërfaqen; i japim të njëjtën instancë scoped të AppDbContext
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        // Ora e sistemit, që handler-at ta marrin me DI (dhe testet ta zëvendësojnë)
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
