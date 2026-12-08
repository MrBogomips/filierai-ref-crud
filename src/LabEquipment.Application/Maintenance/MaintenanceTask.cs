namespace LabEquipment.Application.Maintenance;

/// <summary>Maintenance scheduled on an instrument; completed once it has a completion date.</summary>
public sealed class MaintenanceTask
{
    public Guid Id { get; set; }

    public Guid InstrumentId { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateOnly DueOn { get; set; }

    public DateOnly? CompletedOn { get; set; }

    public string? Notes { get; set; }
}
