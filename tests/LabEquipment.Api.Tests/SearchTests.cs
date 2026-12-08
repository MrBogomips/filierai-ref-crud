using System.Net;
using LabEquipment.Api.Tests.Support;
using LabEquipment.Application.Common;
using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;

namespace LabEquipment.Api.Tests;

public sealed class SearchTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Instruments_are_paged_in_name_order_with_the_total_count()
    {
        var site = await _client.CreateSite();
        await _client.CreateInstrument(site.Id, name: "Centrifuge");
        await _client.CreateInstrument(site.Id, name: "Autoclave");
        await _client.CreateInstrument(site.Id, name: "Balance");

        using var first = await _client.Get($"/instruments?siteId={site.Id}&page=1&pageSize=2");
        using var second = await _client.Get($"/instruments?siteId={site.Id}&page=2&pageSize=2");

        var page1 = await first.Read<Page<InstrumentResponse>>();
        var page2 = await second.Read<Page<InstrumentResponse>>();
        Assert.Equal(["Autoclave", "Balance"], page1.Items.Select(i => i.Name));
        Assert.Equal(["Centrifuge"], page2.Items.Select(i => i.Name));
        Assert.Equal(3, page1.TotalCount);
        Assert.Equal(1, page1.PageNumber);
        Assert.Equal(2, page1.PageSize);
    }

    [Fact]
    public async Task Instruments_with_the_same_name_keep_a_stable_order_across_pages()
    {
        var site = await _client.CreateSite();
        var created = new List<Guid>();
        for (var i = 0; i < 4; i++)
        {
            created.Add((await _client.CreateInstrument(site.Id, name: "Pipette")).Id);
        }

        var seen = new List<Guid>();
        for (var page = 1; page <= 2; page++)
        {
            using var response = await _client.Get($"/instruments?siteId={site.Id}&page={page}&pageSize=2");
            seen.AddRange((await response.Read<Page<InstrumentResponse>>()).Items.Select(i => i.Id));
        }

        Assert.Equal(created.Order(), seen.Order());
        Assert.Equal(4, seen.Distinct().Count());
    }

    [Fact]
    public async Task Instruments_are_filtered_by_text_in_name_or_serial_number_ignoring_case()
    {
        var token = Guid.NewGuid().ToString("N")[..10];
        var byName = await _client.CreateInstrument(name: $"Spectrometer {token.ToUpperInvariant()}");
        await _client.CreateInstrument(name: "Unrelated");

        using var response = await _client.Get($"/instruments?text={token}");

        var page = await response.Read<Page<InstrumentResponse>>();
        Assert.Equal([byName.Id], page.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task Instruments_are_filtered_by_text_in_manufacturer_or_model_ignoring_case()
    {
        var token = Guid.NewGuid().ToString("N")[..10];
        var byManufacturer = await _client.CreateInstrument(name: "Balance", manufacturer: $"Maker {token.ToUpperInvariant()}");
        var byModel = await _client.CreateInstrument(name: "Centrifuge", model: $"Series {token.ToUpperInvariant()}");
        await _client.CreateInstrument(name: "Autoclave", manufacturer: null, model: null);

        using var response = await _client.Get($"/instruments?text={token}");

        var page = await response.Read<Page<InstrumentResponse>>();
        Assert.Equal([byManufacturer.Id, byModel.Id], page.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task Text_filter_treats_wildcards_literally()
    {
        await _client.CreateInstrument(name: "Plain name");

        using var response = await _client.Get("/instruments?text=%25");

        var page = await response.Read<Page<InstrumentResponse>>();
        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task Instruments_are_filtered_by_status()
    {
        var site = await _client.CreateSite();
        var retired = await _client.CreateInstrument(site.Id, status: "Retired");
        await _client.CreateInstrument(site.Id, status: "InService");

        using var response = await _client.Get($"/instruments?siteId={site.Id}&status=Retired");

        var page = await response.Read<Page<InstrumentResponse>>();
        Assert.Equal([retired.Id], page.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task Search_uses_default_paging_when_none_is_given()
    {
        using var response = await _client.Get("/instruments");

        var page = await response.Read<Page<InstrumentResponse>>();
        Assert.Equal(1, page.PageNumber);
        Assert.Equal(20, page.PageSize);
    }

    [Theory]
    [InlineData("/instruments?pageSize=101", "pageSize")]
    [InlineData("/instruments?pageSize=0", "pageSize")]
    [InlineData("/instruments?page=0", "page")]
    [InlineData("/maintenance?pageSize=101", "pageSize")]
    [InlineData("/instruments?page=21474837", "page")]
    public async Task Paging_out_of_bounds_returns_a_validation_problem(string url, string field)
    {
        using var response = await _client.Get(url);

        await response.AssertValidationError(field);
    }

    [Fact]
    public async Task A_page_past_the_end_is_empty_and_keeps_the_total()
    {
        var site = await _client.CreateSite();
        await _client.CreateInstrument(site.Id);

        using var response = await _client.Get($"/instruments?siteId={site.Id}&page=21474836&pageSize=100");

        var page = await response.Read<Page<InstrumentResponse>>();
        Assert.Empty(page.Items);
        Assert.Equal(1, page.TotalCount);
    }

    [Fact]
    public async Task Maintenance_is_filtered_by_instrument_due_window_and_completion_in_due_order()
    {
        var instrument = await _client.CreateInstrument();
        var late = await _client.CreateMaintenance(instrument.Id, dueOn: "2026-09-01");
        var early = await _client.CreateMaintenance(instrument.Id, dueOn: "2026-03-01");
        await _client.CreateMaintenance(instrument.Id, dueOn: "2026-05-01", completedOn: "2026-04-30");
        await _client.CreateMaintenance(instrument.Id, dueOn: "2027-01-01");

        using var response = await _client.Get(
            $"/maintenance?instrumentId={instrument.Id}&dueFrom=2026-01-01&dueTo=2026-12-31&completed=false");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Read<Page<MaintenanceResponse>>();
        Assert.Equal([early.Id, late.Id], page.Items.Select(m => m.Id));
        Assert.Equal(2, page.TotalCount);
    }

    [Fact]
    public async Task Completed_maintenance_can_be_listed_alone()
    {
        var instrument = await _client.CreateInstrument();
        var done = await _client.CreateMaintenance(instrument.Id, completedOn: "2026-05-30");
        await _client.CreateMaintenance(instrument.Id);

        using var response = await _client.Get($"/maintenance?instrumentId={instrument.Id}&completed=true");

        var page = await response.Read<Page<MaintenanceResponse>>();
        Assert.Equal([done.Id], page.Items.Select(m => m.Id));
    }
}
