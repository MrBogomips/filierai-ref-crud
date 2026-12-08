namespace LabEquipment.Application.Instruments;

/// <summary>A laboratory instrument, located at one site.</summary>
public sealed class Instrument
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string SerialNumber { get; set; } = string.Empty;

    public string? Manufacturer { get; set; }

    public string? Model { get; set; }

    public Guid SiteId { get; set; }

    public InstrumentStatus Status { get; set; }

    public DateOnly? CommissionedOn { get; set; }
}

public enum InstrumentStatus
{
    InService,
    OutOfService,
    Retired,
}
