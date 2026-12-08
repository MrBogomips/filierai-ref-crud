using LabEquipment.Application.Common;
using LabEquipment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LabEquipment.Infrastructure.Stores;

/// <summary>
/// Reads and writes one table directly through EF Core. Each change is one statement, <c>SaveChanges</c> for inserts
/// and updates and <c>ExecuteDelete</c> for deletes, so it commits or fails as a whole; constraint violations come
/// back as failures.
/// </summary>
internal abstract class RecordStore<T>(LabDbContext context) where T : class
{
    protected LabDbContext Context { get; } = context;

    protected DbSet<T> Records => Context.Set<T>();

    public Task<T?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Records.AsNoTracking().FirstOrDefaultAsync(r => EF.Property<Guid>(r, "Id") == id, cancellationToken);

    public Task<Outcome> AddAsync(T record, CancellationToken cancellationToken)
    {
        Records.Add(record);
        return ConstraintErrors.TranslateWrite(() => Context.SaveChangesAsync(cancellationToken));
    }

    public async Task<Outcome> UpdateAsync(T record, CancellationToken cancellationToken)
    {
        var id = Context.Entry(record).Property<Guid>("Id").CurrentValue;
        var stored = await Records.FindAsync([id], cancellationToken);
        if (stored is null)
        {
            return Outcome.Fail(Failure.NotFound);
        }

        Context.Entry(stored).CurrentValues.SetValues(record);
        return await ConstraintErrors.TranslateWrite(() => Context.SaveChangesAsync(cancellationToken));
    }

    public async Task<Outcome> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleted = 0;
        var outcome = await ConstraintErrors.TranslateDelete(async () => deleted = await Records
            .Where(r => EF.Property<Guid>(r, "Id") == id)
            .ExecuteDeleteAsync(cancellationToken));
        return outcome.Succeeded && deleted == 0 ? Outcome.Fail(Failure.NotFound) : outcome;
    }

    protected static async Task<Page<T>> PageAsync(
        IQueryable<T> ordered, PageRequest page, CancellationToken cancellationToken)
    {
        var total = await ordered.CountAsync(cancellationToken);
        var items = await ordered.Skip(page.Skip).Take(page.PageSize).AsNoTracking().ToListAsync(cancellationToken);
        return new Page<T>(items, page.PageNumber, page.PageSize, total);
    }
}
