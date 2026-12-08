using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LabEquipment.Infrastructure.Persistence;

/// <summary>Builds the context for the EF Core tools, so migrations live here without a startup project.</summary>
internal sealed class DesignTimeLabDbContextFactory : IDesignTimeDbContextFactory<LabDbContext>
{
    public LabDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<LabDbContext>().UseSqlite("Data Source=design-time.db").Options);
}
