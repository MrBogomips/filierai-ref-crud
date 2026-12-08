using System.ComponentModel.DataAnnotations;

namespace LabEquipment.Application.Instruments;

public sealed record InstrumentRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string SerialNumber { get; init; } = string.Empty;

    [StringLength(100)]
    public string? Manufacturer { get; init; }

    [StringLength(100)]
    public string? Model { get; init; }

    [Required]
    public Guid? SiteId { get; init; }

    [Required]
    public InstrumentStatus? Status { get; init; }

    public DateOnly? CommissionedOn { get; init; }

    internal Instrument ToRecord(Guid id) => new()
    {
        Id = id,
        Name = Name,
        SerialNumber = SerialNumber,
        Manufacturer = Manufacturer,
        Model = Model,
        SiteId = SiteId.GetValueOrDefault(),
        Status = Status.GetValueOrDefault(),
        CommissionedOn = CommissionedOn,
    };
}

public sealed record InstrumentResponse(
    Guid Id,
    string Name,
    string SerialNumber,
    string? Manufacturer,
    string? Model,
    Guid SiteId,
    InstrumentStatus Status,
    DateOnly? CommissionedOn)
{
    internal static InstrumentResponse From(Instrument i) =>
        new(i.Id, i.Name, i.SerialNumber, i.Manufacturer, i.Model, i.SiteId, i.Status, i.CommissionedOn);
}

/// <summary>
/// What to search instruments by: text in the name, serial number, manufacturer or model, site, status. All optional.
/// </summary>
public sealed record InstrumentFilter(string? Text, Guid? SiteId, InstrumentStatus? Status);
