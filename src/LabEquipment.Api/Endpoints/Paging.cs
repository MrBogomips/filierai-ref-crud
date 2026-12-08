using System.ComponentModel.DataAnnotations;
using LabEquipment.Application.Common;
using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;

namespace LabEquipment.Api.Endpoints;

// The search queries are public: the request validation generator covers public types only.

public sealed record InstrumentSearchQuery
{
    /// <summary>
    /// Text contained in the name, the serial number, the manufacturer or the model, ignoring the case of ASCII
    /// letters, with <c>%</c> and <c>_</c> matched literally.
    /// </summary>
    public string? Text { get; init; }

    /// <summary>Only the instruments located at this site.</summary>
    public Guid? SiteId { get; init; }

    /// <summary>Only the instruments in this status.</summary>
    public InstrumentStatus? Status { get; init; }

    /// <summary>Page number, from 1; default 1.</summary>
    [Range(1, PageRequest.MaxPageNumber)]
    public int? Page { get; init; }

    /// <summary>Items per page, 1 to 100; default 20.</summary>
    [Range(1, PageRequest.MaxPageSize)]
    public int? PageSize { get; init; }

    public InstrumentFilter ToFilter() => new(Text, SiteId, Status);

    public PageRequest ToPageRequest() => new(Page ?? 1, PageSize ?? PageRequest.DefaultPageSize);
}

public sealed record MaintenanceSearchQuery
{
    /// <summary>Only the maintenance of this instrument.</summary>
    public Guid? InstrumentId { get; init; }

    /// <summary>Earliest due date, inclusive.</summary>
    public DateOnly? DueFrom { get; init; }

    /// <summary>Latest due date, inclusive.</summary>
    public DateOnly? DueTo { get; init; }

    /// <summary>Only completed maintenance (with a completion date) when true, only open maintenance when false.</summary>
    public bool? Completed { get; init; }

    /// <summary>Page number, from 1; default 1.</summary>
    [Range(1, PageRequest.MaxPageNumber)]
    public int? Page { get; init; }

    /// <summary>Items per page, 1 to 100; default 20.</summary>
    [Range(1, PageRequest.MaxPageSize)]
    public int? PageSize { get; init; }

    public MaintenanceFilter ToFilter() => new(InstrumentId, DueFrom, DueTo, Completed);

    public PageRequest ToPageRequest() => new(Page ?? 1, PageSize ?? PageRequest.DefaultPageSize);
}
