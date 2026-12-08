namespace LabEquipment.Application.Sites;

/// <summary>A place where instruments are located.</summary>
public sealed class Site
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Address { get; set; }
}
