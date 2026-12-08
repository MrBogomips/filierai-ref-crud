using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;
using LabEquipment.Application.Sites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabEquipment.Infrastructure.Persistence;

internal sealed class SiteConfiguration : IEntityTypeConfiguration<Site>
{
    public void Configure(EntityTypeBuilder<Site> site)
    {
        site.ToTable("Sites");
        site.HasKey(s => s.Id);
        site.Property(s => s.Name).HasMaxLength(100).IsRequired();
        site.Property(s => s.Address).HasMaxLength(200);
        site.HasIndex(s => s.Name).IsUnique();
    }
}

internal sealed class InstrumentConfiguration : IEntityTypeConfiguration<Instrument>
{
    public void Configure(EntityTypeBuilder<Instrument> instrument)
    {
        instrument.ToTable("Instruments");
        instrument.HasKey(i => i.Id);
        instrument.Property(i => i.Name).HasMaxLength(100).IsRequired();
        instrument.Property(i => i.SerialNumber).HasMaxLength(50).IsRequired();
        instrument.Property(i => i.Manufacturer).HasMaxLength(100);
        instrument.Property(i => i.Model).HasMaxLength(100);
        instrument.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
        instrument.HasIndex(i => i.SerialNumber).IsUnique();
        instrument.HasIndex(i => i.Name);
        instrument.HasOne<Site>().WithMany().HasForeignKey(i => i.SiteId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class MaintenanceTaskConfiguration : IEntityTypeConfiguration<MaintenanceTask>
{
    public void Configure(EntityTypeBuilder<MaintenanceTask> maintenance)
    {
        maintenance.ToTable("Maintenance");
        maintenance.HasKey(m => m.Id);
        maintenance.Property(m => m.Description).HasMaxLength(200).IsRequired();
        maintenance.Property(m => m.Notes).HasMaxLength(1000);
        maintenance.HasIndex(m => m.DueOn);
        maintenance.HasOne<Instrument>().WithMany().HasForeignKey(m => m.InstrumentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
