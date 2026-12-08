using LabEquipment.Application.Common;

namespace LabEquipment.Application.Sites;

/// <summary>Reads and writes sites. Each change is saved on its own.</summary>
public interface ISiteStore
{
    Task<Site?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<Page<Site>> ListAsync(PageRequest page, CancellationToken cancellationToken);

    Task<Outcome> AddAsync(Site site, CancellationToken cancellationToken);

    Task<Outcome> UpdateAsync(Site site, CancellationToken cancellationToken);

    Task<Outcome> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
