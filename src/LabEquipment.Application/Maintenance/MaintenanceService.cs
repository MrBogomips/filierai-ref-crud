using LabEquipment.Application.Common;

namespace LabEquipment.Application.Maintenance;

/// <summary>
/// Creates, reads, updates, deletes and searches maintenance. A change returns its outcome, with the new identifier on
/// create; a read returns null when the record does not exist.
/// </summary>
public sealed class MaintenanceService(IMaintenanceStore store)
{
    public async Task<MaintenanceResponse?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await store.FindAsync(id, cancellationToken) is { } maintenance ? MaintenanceResponse.From(maintenance) : null;

    public async Task<Page<MaintenanceResponse>> SearchAsync(
        MaintenanceFilter filter, PageRequest page, CancellationToken cancellationToken) =>
        (await store.SearchAsync(filter, page, cancellationToken)).Map(MaintenanceResponse.From);

    public async Task<Outcome<Guid>> ScheduleAsync(MaintenanceRequest request, CancellationToken cancellationToken)
    {
        var maintenance = request.ToRecord(Guid.CreateVersion7());
        var outcome = await store.AddAsync(maintenance, cancellationToken);
        return outcome.Failure is { } failure ? Outcome<Guid>.Fail(failure) : Outcome<Guid>.Ok(maintenance.Id);
    }

    public Task<Outcome> UpdateAsync(Guid id, MaintenanceRequest request, CancellationToken cancellationToken) =>
        store.UpdateAsync(request.ToRecord(id), cancellationToken);

    public Task<Outcome> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        store.DeleteAsync(id, cancellationToken);
}
