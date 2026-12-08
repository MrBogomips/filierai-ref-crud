using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;
using LabEquipment.Application.Sites;
using Microsoft.EntityFrameworkCore;

namespace LabEquipment.Infrastructure.Persistence;

public sealed class LabDbContext(DbContextOptions<LabDbContext> options) : DbContext(options)
{
    public DbSet<Site> Sites => Set<Site>();

    public DbSet<Instrument> Instruments => Set<Instrument>();

    public DbSet<MaintenanceTask> Maintenance => Set<MaintenanceTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LabDbContext).Assembly);
}
