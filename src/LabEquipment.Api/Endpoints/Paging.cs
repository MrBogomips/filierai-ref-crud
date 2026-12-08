using System.ComponentModel.DataAnnotations;
using LabEquipment.Application.Common;
using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;

namespace LabEquipment.Api.Endpoints;

// The search queries are public: the request validation generator covers public types only.

public sealed record InstrumentSearchQuery
{
    /// <summary>Text contained in the name or the serial number, ignoring the case of ASCII letters.</summary>
    public string? Text { get; init; }

    public Guid? SiteId { get; init; }

    public InstrumentStatus? Status { get; init; }

    [Range(1, PageRequest.MaxPageNumber)]
    public int? Page { get; init; }

    [Range(1, PageRequest.MaxPageSize)]
    public int? PageSize { get; init; }

    public InstrumentFilter ToFilter() => new(Text, SiteId, Status);

    public PageRequest ToPageRequest() => new(Page ?? 1, PageSize ?? PageRequest.DefaultPageSize);
}

public sealed record MaintenanceSearchQuery
{
    public Guid? InstrumentId { get; init; }

    /// <summary>Earliest due date, inclusive.</summary>
    public DateOnly? DueFrom { get; init; }

    /// <summary>Latest due date, inclusive.</summary>
    public DateOnly? DueTo { get; init; }

    public bool? Completed { get; init; }

    [Range(1, PageRequest.MaxPageNumber)]
    public int? Page { get; init; }

    [Range(1, PageRequest.MaxPageSize)]
    public int? PageSize { get; init; }

    public MaintenanceFilter ToFilter() => new(InstrumentId, DueFrom, DueTo, Completed);

    public PageRequest ToPageRequest() => new(Page ?? 1, PageSize ?? PageRequest.DefaultPageSize);
}
