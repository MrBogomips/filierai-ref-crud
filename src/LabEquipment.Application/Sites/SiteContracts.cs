using System.ComponentModel.DataAnnotations;

namespace LabEquipment.Application.Sites;

public sealed record SiteRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [StringLength(200)]
    public string? Address { get; init; }

    internal Site ToRecord(Guid id) => new() { Id = id, Name = Name, Address = Address };
}

public sealed record SiteResponse(Guid Id, string Name, string? Address)
{
    internal static SiteResponse From(Site site) => new(site.Id, site.Name, site.Address);
}
