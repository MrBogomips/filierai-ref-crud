using System.Net;
using LabEquipment.Api.Tests.Support;
using LabEquipment.Application.Sites;

namespace LabEquipment.Api.Tests;

public sealed class SiteEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_creates_a_site_and_returns_it_with_its_location()
    {
        var name = Unique.Name("site");

        using var response = await _client.Post("/sites", new { name, address = "Building A" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var site = await response.Read<SiteResponse>();
        Assert.Equal(name, site.Name);
        Assert.Equal("Building A", site.Address);
        Assert.Equal($"/sites/{site.Id}", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Get_returns_a_created_site()
    {
        var created = await _client.CreateSite();

        using var response = await _client.Get($"/sites/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(created, await response.Read<SiteResponse>());
    }

    [Fact]
    public async Task Get_of_an_unknown_site_returns_404_problem()
    {
        using var response = await _client.Get($"/sites/{Guid.NewGuid()}");

        await response.AssertProblem(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task List_returns_sites_ordered_by_name()
    {
        var b = await _client.CreateSite("zz-list-b-" + Guid.NewGuid().ToString("N"));
        var a = await _client.CreateSite("zz-list-a-" + Guid.NewGuid().ToString("N"));

        using var response = await _client.Get("/sites");

        var sites = await response.Read<List<SiteResponse>>();
        Assert.True(sites.FindIndex(s => s.Id == a.Id) < sites.FindIndex(s => s.Id == b.Id));
    }

    [Fact]
    public async Task Post_without_a_name_returns_a_validation_problem()
    {
        using var response = await _client.Post("/sites", new { address = "Nowhere" });

        await response.AssertValidationError("name");
    }

    [Fact]
    public async Task Post_with_a_duplicate_name_returns_409()
    {
        var existing = await _client.CreateSite();

        using var response = await _client.Post("/sites", new { name = existing.Name });

        await response.AssertProblem(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Put_updates_a_site()
    {
        var site = await _client.CreateSite();
        var name = Unique.Name("renamed");

        using var response = await _client.Put($"/sites/{site.Id}", new { name, address = "Building B" });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var read = await _client.Get($"/sites/{site.Id}");
        Assert.Equal(new SiteResponse(site.Id, name, "Building B"), await read.Read<SiteResponse>());
    }

    [Fact]
    public async Task Put_of_an_unknown_site_returns_404()
    {
        using var response = await _client.Put($"/sites/{Guid.NewGuid()}", new { name = Unique.Name("site") });

        await response.AssertProblem(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_removes_a_site_without_instruments()
    {
        var site = await _client.CreateSite();

        using var response = await _client.Delete($"/sites/{site.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var read = await _client.Get($"/sites/{site.Id}");
        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
    }

    [Fact]
    public async Task Delete_of_a_site_holding_instruments_returns_409()
    {
        var instrument = await _client.CreateInstrument();

        using var response = await _client.Delete($"/sites/{instrument.SiteId}");

        await response.AssertProblem(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Delete_of_an_unknown_site_returns_404()
    {
        using var response = await _client.Delete($"/sites/{Guid.NewGuid()}");

        await response.AssertProblem(HttpStatusCode.NotFound);
    }
}
