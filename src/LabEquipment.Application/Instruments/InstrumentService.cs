using LabEquipment.Application.Common;

namespace LabEquipment.Application.Instruments;

/// <summary>
/// Creates, reads, updates, deletes and searches instruments. A change returns its outcome, with the new identifier on
/// create; a read returns null when the record does not exist.
/// </summary>
public sealed class InstrumentService(IInstrumentStore store)
{
    public async Task<InstrumentResponse?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await store.FindAsync(id, cancellationToken) is { } instrument ? InstrumentResponse.From(instrument) : null;

    public async Task<Page<InstrumentResponse>> SearchAsync(
        InstrumentFilter filter, PageRequest page, CancellationToken cancellationToken) =>
        (await store.SearchAsync(filter, page, cancellationToken)).Map(InstrumentResponse.From);

    public async Task<Outcome<Guid>> CreateAsync(InstrumentRequest request, CancellationToken cancellationToken)
    {
        var instrument = request.ToRecord(Guid.CreateVersion7());
        var outcome = await store.AddAsync(instrument, cancellationToken);
        return outcome.Failure is { } failure ? Outcome<Guid>.Fail(failure) : Outcome<Guid>.Ok(instrument.Id);
    }

    public Task<Outcome> UpdateAsync(Guid id, InstrumentRequest request, CancellationToken cancellationToken) =>
        store.UpdateAsync(request.ToRecord(id), cancellationToken);

    public Task<Outcome> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        store.DeleteAsync(id, cancellationToken);
}
