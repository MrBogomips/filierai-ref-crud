using System.Net;
using LabEquipment.Api.Endpoints;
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

    [Fact]
    public async Task Every_error_response_uses_the_problem_format_and_the_contract_lists_the_codes()
    {
        using var client = factory.CreateClient();

        using var response = await client.Get("/openapi/v1.json");

        var document = await response.ReadJson();
        var codes = document.GetProperty("components").GetProperty("schemas").GetProperty("ProblemDetails")
            .GetProperty("properties").GetProperty(ErrorCodes.Member).GetProperty("enum")
            .EnumerateArray().Select(code => code.GetString()).ToList();
        Assert.Equal(ErrorCodes.All.ToList(), codes.Select(code => code!).ToList());
        foreach (var path in document.GetProperty("paths").EnumerateObject())
        {
            foreach (var operation in path.Value.EnumerateObject())
            {
                foreach (var result in operation.Value.GetProperty("responses").EnumerateObject()
                             .Where(r => r.Name[0] is '4' or '5'))
                {
                    Assert.True(
                        result.Value.GetProperty("content").TryGetProperty("application/problem+json", out _),
                        $"{operation.Name} {path.Name} {result.Name} has no application/problem+json body");
                }
            }
        }
    }

    [Fact]
    public async Task An_unknown_record_is_answered_with_the_not_found_code()
    {
        using var client = factory.CreateClient();

        using var response = await client.Get($"/sites/{Guid.NewGuid()}");

        var problem = await response.AssertProblem(HttpStatusCode.NotFound);
        Assert.Equal(ErrorCodes.NotFound, problem.GetProperty(ErrorCodes.Member).GetString());
    }

    [Fact]
    public async Task An_invalid_request_is_answered_with_the_validation_failed_code()
    {
        using var client = factory.CreateClient();

        using var response = await client.Get("/instruments?pageSize=1000");

        var problem = await response.AssertProblem(HttpStatusCode.BadRequest);
        Assert.Equal(ErrorCodes.ValidationFailed, problem.GetProperty(ErrorCodes.Member).GetString());
    }
}
