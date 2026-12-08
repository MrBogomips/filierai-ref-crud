using LabEquipment.Application.Common;
using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;
using LabEquipment.Application.Sites;
using LabEquipment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LabEquipment.Infrastructure.Stores;

internal sealed class SiteStore(LabDbContext context) : RecordStore<Site>(context), ISiteStore
{
    public async Task<IReadOnlyList<Site>> ListAsync(CancellationToken cancellationToken) =>
        await Records.AsNoTracking().OrderBy(s => s.Name).ThenBy(s => s.Id).ToListAsync(cancellationToken);
}

internal sealed class InstrumentStore(LabDbContext context) : RecordStore<Instrument>(context), IInstrumentStore
{
    public Task<Page<Instrument>> SearchAsync(
        InstrumentFilter filter, PageRequest page, CancellationToken cancellationToken)
    {
        var query = Records.AsQueryable();
        if (!string.IsNullOrWhiteSpace(filter.Text))
        {
            var pattern = Like.Containing(filter.Text.Trim());
            query = query.Where(i =>
                EF.Functions.Like(i.Name, pattern, Like.Escape)
                || EF.Functions.Like(i.SerialNumber, pattern, Like.Escape)
                || (i.Manufacturer != null && EF.Functions.Like(i.Manufacturer, pattern, Like.Escape))
                || (i.Model != null && EF.Functions.Like(i.Model, pattern, Like.Escape)));
        }

        if (filter.SiteId is { } siteId)
        {
            query = query.Where(i => i.SiteId == siteId);
        }

        if (filter.Status is { } status)
        {
            query = query.Where(i => i.Status == status);
        }

        return PageAsync(query.OrderBy(i => i.Name).ThenBy(i => i.Id), page, cancellationToken);
    }
}

internal sealed class MaintenanceStore(LabDbContext context)
    : RecordStore<MaintenanceTask>(context), IMaintenanceStore
{
    public Task<Page<MaintenanceTask>> SearchAsync(
        MaintenanceFilter filter, PageRequest page, CancellationToken cancellationToken)
    {
        var query = Records.AsQueryable();
        if (filter.InstrumentId is { } instrumentId)
        {
            query = query.Where(m => m.InstrumentId == instrumentId);
        }

        if (filter.DueFrom is { } from)
        {
            query = query.Where(m => m.DueOn >= from);
        }

        if (filter.DueTo is { } to)
        {
            query = query.Where(m => m.DueOn <= to);
        }

        if (filter.Completed is { } completed)
        {
            query = completed ? query.Where(m => m.CompletedOn != null) : query.Where(m => m.CompletedOn == null);
        }

        return PageAsync(query.OrderBy(m => m.DueOn).ThenBy(m => m.Id), page, cancellationToken);
    }
}

/// <summary>Builds LIKE patterns that match the user's text literally, wildcards included.</summary>
internal static class Like
{
    public const string Escape = "\\";

    public static string Containing(string text) =>
        "%" + text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
}
