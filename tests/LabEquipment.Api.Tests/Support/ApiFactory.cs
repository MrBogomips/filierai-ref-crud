using LabEquipment.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LabEquipment.Api.Tests.Support;

/// <summary>
/// Hosts the API in process on a private in-memory SQLite database, migrated at startup like a real one,
/// so foreign keys and unique constraints are enforced by the database as in production.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public ApiFactory() => _connection.Open();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<LabDbContext>>();
            services.AddDbContext<LabDbContext>(options => options.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
