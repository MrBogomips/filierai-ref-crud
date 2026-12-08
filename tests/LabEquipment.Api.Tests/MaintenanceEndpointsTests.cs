using System.Net;
using LabEquipment.Api.Tests.Support;
using LabEquipment.Application.Maintenance;

namespace LabEquipment.Api.Tests;

public sealed class MaintenanceEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_schedules_maintenance_and_returns_it_with_its_location()
    {
        var instrument = await _client.CreateInstrument();

        using var response = await _client.Post("/maintenance", new
        {
            instrumentId = instrument.Id,
            description = "Calibration",
            dueOn = "2026-06-01",
            notes = "Yearly",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var maintenance = await response.Read<MaintenanceResponse>();
        Assert.Equal(instrument.Id, maintenance.InstrumentId);
        Assert.Equal(new DateOnly(2026, 6, 1), maintenance.DueOn);
        Assert.Null(maintenance.CompletedOn);
        Assert.Equal($"/maintenance/{maintenance.Id}", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Get_returns_scheduled_maintenance()
    {
        var created = await _client.CreateMaintenance();

        using var response = await _client.Get($"/maintenance/{created.Id}");

        Assert.Equal(created, await response.Read<MaintenanceResponse>());
    }

    [Fact]
    public async Task Get_of_unknown_maintenance_returns_404_problem()
    {
        using var response = await _client.Get($"/maintenance/{Guid.NewGuid()}");

        await response.AssertProblem(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("instrumentId")]
    [InlineData("description")]
    [InlineData("dueOn")]
    public async Task Post_without_a_required_field_returns_a_validation_problem(string field)
    {
        var instrument = await _client.CreateInstrument();
        var body = new Dictionary<string, object?>
        {
            ["instrumentId"] = instrument.Id,
            ["description"] = "Calibration",
            ["dueOn"] = "2026-06-01",
        };
        body.Remove(field);

        using var response = await _client.Post("/maintenance", body);

        await response.AssertValidationError(field);
    }

    [Fact]
    public async Task Post_for_an_unknown_instrument_returns_a_validation_problem_on_the_instrument()
    {
        using var response = await _client.Post("/maintenance", new
        {
            instrumentId = Guid.NewGuid(),
            description = "Calibration",
            dueOn = "2026-06-01",
        });

        await response.AssertValidationError("instrumentId");
    }

    [Fact]
    public async Task Put_records_completion()
    {
        var maintenance = await _client.CreateMaintenance();

        using var response = await _client.Put($"/maintenance/{maintenance.Id}", new
        {
            instrumentId = maintenance.InstrumentId,
            description = maintenance.Description,
            dueOn = "2026-06-01",
            completedOn = "2026-05-28",
            notes = "Done, within tolerance",
        });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var read = await _client.Get($"/maintenance/{maintenance.Id}");
        var updated = await read.Read<MaintenanceResponse>();
        Assert.Equal(new DateOnly(2026, 5, 28), updated.CompletedOn);
        Assert.Equal("Done, within tolerance", updated.Notes);
    }

    [Fact]
    public async Task Put_of_unknown_maintenance_returns_404()
    {
        var instrument = await _client.CreateInstrument();

        using var response = await _client.Put($"/maintenance/{Guid.NewGuid()}", new
        {
            instrumentId = instrument.Id,
            description = "Calibration",
            dueOn = "2026-06-01",
        });

        await response.AssertProblem(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Put_for_an_unknown_instrument_returns_a_validation_problem_on_the_instrument()
    {
        var maintenance = await _client.CreateMaintenance();

        using var response = await _client.Put($"/maintenance/{maintenance.Id}", new
        {
            instrumentId = Guid.NewGuid(),
            description = "Calibration",
            dueOn = "2026-06-01",
        });

        await response.AssertValidationError("instrumentId");
    }

    [Fact]
    public async Task Delete_removes_maintenance()
    {
        var maintenance = await _client.CreateMaintenance();

        using var response = await _client.Delete($"/maintenance/{maintenance.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var read = await _client.Get($"/maintenance/{maintenance.Id}");
        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
    }

    [Fact]
    public async Task Delete_of_unknown_maintenance_returns_404()
    {
        using var response = await _client.Delete($"/maintenance/{Guid.NewGuid()}");

        await response.AssertProblem(HttpStatusCode.NotFound);
    }
}
