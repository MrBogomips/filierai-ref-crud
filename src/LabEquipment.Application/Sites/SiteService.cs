using LabEquipment.Application.Common;

namespace LabEquipment.Application.Sites;

/// <summary>
/// Creates, reads, updates, deletes and lists sites. A change returns its outcome, with the new identifier on
/// create; a read returns null when the record does not exist.
/// </summary>
public sealed class SiteService(ISiteStore store)
{
    public async Task<SiteResponse?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await store.FindAsync(id, cancellationToken) is { } site ? SiteResponse.From(site) : null;

    public async Task<Page<SiteResponse>> ListAsync(PageRequest page, CancellationToken cancellationToken) =>
        (await store.ListAsync(page, cancellationToken)).Map(SiteResponse.From);

    public async Task<Outcome<Guid>> CreateAsync(SiteRequest request, CancellationToken cancellationToken)
    {
        var site = request.ToRecord(Guid.CreateVersion7());
        var outcome = await store.AddAsync(site, cancellationToken);
        return outcome.Failure is { } failure ? Outcome<Guid>.Fail(failure) : Outcome<Guid>.Ok(site.Id);
    }

    public Task<Outcome> UpdateAsync(Guid id, SiteRequest request, CancellationToken cancellationToken) =>
        store.UpdateAsync(request.ToRecord(id), cancellationToken);

    public Task<Outcome> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        store.DeleteAsync(id, cancellationToken);
}
