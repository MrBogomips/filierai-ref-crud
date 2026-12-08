using LabEquipment.Application.Common;

namespace LabEquipment.Application.Maintenance;

/// <summary>Reads and writes maintenance. Each change is saved on its own.</summary>
public interface IMaintenanceStore
{
    Task<MaintenanceTask?> FindAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Maintenance matching the filter, ordered by due date and then by identifier.</summary>
    Task<Page<MaintenanceTask>> SearchAsync(
        MaintenanceFilter filter, PageRequest page, CancellationToken cancellationToken);

    Task<Outcome> AddAsync(MaintenanceTask maintenance, CancellationToken cancellationToken);

    Task<Outcome> UpdateAsync(MaintenanceTask maintenance, CancellationToken cancellationToken);

    Task<Outcome> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
