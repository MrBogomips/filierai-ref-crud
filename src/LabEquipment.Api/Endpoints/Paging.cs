using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using LabEquipment.Application.Common;
using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;
using Microsoft.AspNetCore.Mvc;

namespace LabEquipment.Api.Endpoints;

// The search queries are public: the request validation generator covers public types only.

public sealed record InstrumentSearchQuery
{
    [Description("Text contained in the name, the serial number, the manufacturer or the model, "
        + "ignoring the case of ASCII letters, with % and _ matched literally.")]
    [FromQuery(Name = "text")]
    public string? Text { get; init; }

    [Description("Only the instruments located at this site.")]
    [FromQuery(Name = "siteId")]
    public Guid? SiteId { get; init; }

    [Description("Only the instruments in this status.")]
    [FromQuery(Name = "status")]
    public InstrumentStatus? Status { get; init; }

    [Description("Page number, from 1; default 1.")]
    [Range(1, PageRequest.MaxPageNumber)]
    [FromQuery(Name = "page")]
    public int? Page { get; init; }

    [Description("Items per page, 1 to 100; default 20.")]
    [Range(1, PageRequest.MaxPageSize)]
    [FromQuery(Name = "pageSize")]
    public int? PageSize { get; init; }

    public InstrumentFilter ToFilter() => new(Text, SiteId, Status);

    public PageRequest ToPageRequest() => new(Page ?? 1, PageSize ?? PageRequest.DefaultPageSize);
}

public sealed record MaintenanceSearchQuery
{
    [Description("Only the maintenance of this instrument.")]
    [FromQuery(Name = "instrumentId")]
    public Guid? InstrumentId { get; init; }

    [Description("Earliest due date, inclusive.")]
    [FromQuery(Name = "dueFrom")]
    public DateOnly? DueFrom { get; init; }

    [Description("Latest due date, inclusive.")]
    [FromQuery(Name = "dueTo")]
    public DateOnly? DueTo { get; init; }

    [Description("Only completed maintenance (with a completion date) when true, only open maintenance when false.")]
    [FromQuery(Name = "completed")]
    public bool? Completed { get; init; }

    [Description("Page number, from 1; default 1.")]
    [Range(1, PageRequest.MaxPageNumber)]
    [FromQuery(Name = "page")]
    public int? Page { get; init; }

    [Description("Items per page, 1 to 100; default 20.")]
    [Range(1, PageRequest.MaxPageSize)]
    [FromQuery(Name = "pageSize")]
    public int? PageSize { get; init; }

    public MaintenanceFilter ToFilter() => new(InstrumentId, DueFrom, DueTo, Completed);

    public PageRequest ToPageRequest() => new(Page ?? 1, PageSize ?? PageRequest.DefaultPageSize);
}

public sealed record SiteListQuery
{
    [Description("Page number, from 1; default 1.")]
    [Range(1, PageRequest.MaxPageNumber)]
    [FromQuery(Name = "page")]
    public int? Page { get; init; }

    [Description("Items per page, 1 to 100; default 20.")]
    [Range(1, PageRequest.MaxPageSize)]
    [FromQuery(Name = "pageSize")]
    public int? PageSize { get; init; }

    public PageRequest ToPageRequest() => new(Page ?? 1, PageSize ?? PageRequest.DefaultPageSize);
}
