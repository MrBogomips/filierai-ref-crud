using System.Net;
using LabEquipment.Api.Tests.Support;
using LabEquipment.Application.Instruments;

namespace LabEquipment.Api.Tests;

public sealed class InstrumentEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static object Body(Guid siteId, string? serialNumber = null, string? name = null) => new
    {
        name = name ?? Unique.Name("instrument"),
        serialNumber = serialNumber ?? Unique.Name("SN"),
        manufacturer = "Acme",
        model = "X1",
        siteId,
        status = "InService",
        commissionedOn = "2024-03-01",
    };

    [Fact]
    public async Task Post_creates_an_instrument_and_returns_it_with_its_location()
    {
        var site = await _client.CreateSite();

        using var response = await _client.Post("/instruments", Body(site.Id, serialNumber: "SN-CREATE-1"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var instrument = await response.Read<InstrumentResponse>();
        Assert.Equal("SN-CREATE-1", instrument.SerialNumber);
        Assert.Equal(site.Id, instrument.SiteId);
        Assert.Equal(InstrumentStatus.InService, instrument.Status);
        Assert.Equal(new DateOnly(2024, 3, 1), instrument.CommissionedOn);
        Assert.Equal($"/instruments/{instrument.Id}", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Get_returns_a_created_instrument()
    {
        var created = await _client.CreateInstrument();

        using var response = await _client.Get($"/instruments/{created.Id}");

        Assert.Equal(created, await response.Read<InstrumentResponse>());
    }

    [Fact]
    public async Task Get_of_an_unknown_instrument_returns_404_problem()
    {
        using var response = await _client.Get($"/instruments/{Guid.NewGuid()}");

        await response.AssertProblem(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("name")]
    [InlineData("serialNumber")]
    [InlineData("siteId")]
    [InlineData("status")]
    public async Task Post_without_a_required_field_returns_a_validation_problem(string field)
    {
        var site = await _client.CreateSite();
        var body = new Dictionary<string, object?>
        {
            ["name"] = "Balance",
            ["serialNumber"] = Unique.Name("SN"),
            ["siteId"] = site.Id,
            ["status"] = "InService",
        };
        body.Remove(field);

        using var response = await _client.Post("/instruments", body);

        await response.AssertValidationError(field);
    }

    [Fact]
    public async Task Post_with_a_name_too_long_returns_a_validation_problem()
    {
        var site = await _client.CreateSite();

        using var response = await _client.Post("/instruments", Body(site.Id, name: new string('x', 101)));

        await response.AssertValidationError("name");
    }

    [Theory]
    [InlineData(42)]
    [InlineData("Broken")]
    public async Task Post_with_an_undefined_status_returns_400(object status)
    {
        var site = await _client.CreateSite();

        using var response = await _client.Post("/instruments", new
        {
            name = "Balance",
            serialNumber = Unique.Name("SN"),
            siteId = site.Id,
            status,
        });

        await response.AssertProblem(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_with_an_unknown_site_returns_a_validation_problem_on_the_site()
    {
        using var response = await _client.Post("/instruments", Body(Guid.NewGuid()));

        await response.AssertValidationError("siteId");
    }

    [Fact]
    public async Task Post_with_a_duplicate_serial_number_returns_409()
    {
        var existing = await _client.CreateInstrument();

        using var response = await _client.Post("/instruments", Body(existing.SiteId, existing.SerialNumber));

        await response.AssertProblem(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Put_updates_an_instrument_and_can_move_it_to_another_site()
    {
        var instrument = await _client.CreateInstrument();
        var otherSite = await _client.CreateSite();

        using var response = await _client.Put($"/instruments/{instrument.Id}", new
        {
            name = "Moved balance",
            serialNumber = instrument.SerialNumber,
            siteId = otherSite.Id,
            status = "OutOfService",
        });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var read = await _client.Get($"/instruments/{instrument.Id}");
        var updated = await read.Read<InstrumentResponse>();
        Assert.Equal("Moved balance", updated.Name);
        Assert.Equal(otherSite.Id, updated.SiteId);
        Assert.Equal(InstrumentStatus.OutOfService, updated.Status);
        Assert.Null(updated.Manufacturer);
    }

    [Fact]
    public async Task Put_with_an_unknown_site_returns_a_validation_problem_on_the_site()
    {
        var instrument = await _client.CreateInstrument();

        using var response = await _client.Put($"/instruments/{instrument.Id}", Body(Guid.NewGuid(), instrument.SerialNumber));

        await response.AssertValidationError("siteId");
    }

    [Fact]
    public async Task Put_with_the_serial_number_of_another_instrument_returns_409()
    {
        var first = await _client.CreateInstrument();
        var second = await _client.CreateInstrument(first.SiteId);

        using var response = await _client.Put($"/instruments/{second.Id}", Body(first.SiteId, first.SerialNumber));

        await response.AssertProblem(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Put_of_an_unknown_instrument_returns_404()
    {
        var site = await _client.CreateSite();

        using var response = await _client.Put($"/instruments/{Guid.NewGuid()}", Body(site.Id));

        await response.AssertProblem(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_removes_an_instrument_without_maintenance()
    {
        var instrument = await _client.CreateInstrument();

        using var response = await _client.Delete($"/instruments/{instrument.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var read = await _client.Get($"/instruments/{instrument.Id}");
        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
    }

    [Fact]
    public async Task Delete_of_an_instrument_with_maintenance_returns_409()
    {
        var maintenance = await _client.CreateMaintenance();

        using var response = await _client.Delete($"/instruments/{maintenance.InstrumentId}");

        await response.AssertProblem(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Delete_of_an_unknown_instrument_returns_404()
    {
        using var response = await _client.Delete($"/instruments/{Guid.NewGuid()}");

        await response.AssertProblem(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Post_with_a_manufacturer_too_long_returns_a_validation_problem()
    {
        // Its own host, on a private in-memory SQLite database kept alive by this connection and migrated at startup.
        var connectionString = $"Data Source={Unique.Name("lab")};Mode=Memory;Cache=Shared";
        await using var keepAlive = new Microsoft.Data.Sqlite.SqliteConnection(connectionString);
        await keepAlive.OpenAsync(TestContext.Current.CancellationToken);
        await using var host = new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder
                .UseSetting("ConnectionStrings:LabEquipment", connectionString)
                .UseSetting("Database:MigrateOnStartup", "true"));
        using var client = host.CreateClient();
        var site = await client.CreateSite();

        using var response = await client.Post("/instruments", new
        {
            name = Unique.Name("instrument"),
            serialNumber = Unique.Name("SN"),
            manufacturer = new string('x', 101),
            siteId = site.Id,
            status = "InService",
        });

        await response.AssertValidationError("manufacturer");
    }
}
