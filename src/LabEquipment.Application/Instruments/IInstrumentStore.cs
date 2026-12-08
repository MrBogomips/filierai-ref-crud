using LabEquipment.Application.Common;

namespace LabEquipment.Application.Instruments;

/// <summary>Reads and writes instruments. Each change is saved on its own.</summary>
public interface IInstrumentStore
{
    Task<Instrument?> FindAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Instruments matching the filter, ordered by name and then by identifier.</summary>
    Task<Page<Instrument>> SearchAsync(InstrumentFilter filter, PageRequest page, CancellationToken cancellationToken);

    Task<Outcome> AddAsync(Instrument instrument, CancellationToken cancellationToken);

    Task<Outcome> UpdateAsync(Instrument instrument, CancellationToken cancellationToken);

    Task<Outcome> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
