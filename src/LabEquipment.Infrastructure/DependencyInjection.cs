using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;
using LabEquipment.Application.Sites;
using LabEquipment.Infrastructure.Persistence;
using LabEquipment.Infrastructure.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LabEquipment.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers the database context and the stores behind the application's store interfaces.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<LabDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ISiteStore, SiteStore>();
        services.AddScoped<IInstrumentStore, InstrumentStore>();
        services.AddScoped<IMaintenanceStore, MaintenanceStore>();
        return services;
    }

    /// <summary>Applies pending migrations to the database.</summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<LabDbContext>().Database.MigrateAsync(cancellationToken);
    }
}
