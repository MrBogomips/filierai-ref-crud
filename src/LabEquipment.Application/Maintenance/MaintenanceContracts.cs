using System.ComponentModel.DataAnnotations;

namespace LabEquipment.Application.Maintenance;

public sealed record MaintenanceRequest
{
    [Required]
    public Guid? InstrumentId { get; init; }

    [Required]
    [StringLength(200)]
    public string Description { get; init; } = string.Empty;

    [Required]
    public DateOnly? DueOn { get; init; }

    public DateOnly? CompletedOn { get; init; }

    [StringLength(1000)]
    public string? Notes { get; init; }

    internal MaintenanceTask ToRecord(Guid id) => new()
    {
        Id = id,
        InstrumentId = InstrumentId.GetValueOrDefault(),
        Description = Description,
        DueOn = DueOn.GetValueOrDefault(),
        CompletedOn = CompletedOn,
        Notes = Notes,
    };
}

public sealed record MaintenanceResponse(
    Guid Id, Guid InstrumentId, string Description, DateOnly DueOn, DateOnly? CompletedOn, string? Notes)
{
    internal static MaintenanceResponse From(MaintenanceTask m) =>
        new(m.Id, m.InstrumentId, m.Description, m.DueOn, m.CompletedOn, m.Notes);
}

/// <summary>What to search maintenance by: instrument, due window (inclusive), completion. All optional.</summary>
public sealed record MaintenanceFilter(Guid? InstrumentId, DateOnly? DueFrom, DateOnly? DueTo, bool? Completed);
