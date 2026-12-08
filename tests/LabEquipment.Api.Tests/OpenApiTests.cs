using System.Net;
using LabEquipment.Api.Tests.Support;

namespace LabEquipment.Api.Tests;

public sealed class OpenApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task The_openapi_document_describes_every_resource()
    {
        using var client = factory.CreateClient();

        using var response = await client.Get("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var paths = (await response.ReadJson()).GetProperty("paths").EnumerateObject().Select(p => p.Name).ToList();
        Assert.Contains("/sites", paths);
        Assert.Contains("/sites/{id}", paths);
        Assert.Contains("/instruments", paths);
        Assert.Contains("/instruments/{id}", paths);
        Assert.Contains("/maintenance", paths);
        Assert.Contains("/maintenance/{id}", paths);
    }
}
