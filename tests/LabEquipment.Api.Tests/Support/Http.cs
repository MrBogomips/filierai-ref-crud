using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using LabEquipment.Api.Endpoints;

namespace LabEquipment.Api.Tests.Support;

/// <summary>HTTP helpers that read and write JSON the way the API does.</summary>
internal static class Http
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public static Task<HttpResponseMessage> Post(this HttpClient client, string url, object body) =>
        client.PostAsJsonAsync(url, body, Json, Ct);

    public static Task<HttpResponseMessage> Put(this HttpClient client, string url, object body) =>
        client.PutAsJsonAsync(url, body, Json, Ct);

    public static Task<HttpResponseMessage> Get(this HttpClient client, string url) => client.GetAsync(url, Ct);

    public static Task<HttpResponseMessage> Delete(this HttpClient client, string url) => client.DeleteAsync(url, Ct);

    public static async Task<T> Read<T>(this HttpResponseMessage response)
    {
        var value = await response.Content.ReadFromJsonAsync<T>(Json, Ct);
        return value ?? throw new InvalidOperationException("The response body is empty.");
    }

    public static async Task<JsonElement> ReadJson(this HttpResponseMessage response) =>
        await response.Read<JsonElement>();

    public static async Task<T> CreateAndRead<T>(this HttpClient client, string url, object body)
    {
        using var response = await client.Post(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await response.Read<T>();
    }

    /// <summary>Asserts a problem details response with the given status and returns its body.</summary>
    public static async Task<JsonElement> AssertProblem(this HttpResponseMessage response, HttpStatusCode status)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.ReadJson();
        Assert.Contains(problem.GetProperty(ErrorCodes.Member).GetString(), ErrorCodes.All);
        return problem;
    }

    /// <summary>Asserts a 400 validation problem that names the given field.</summary>
    public static async Task AssertValidationError(this HttpResponseMessage response, string field)
    {
        var problem = await response.AssertProblem(HttpStatusCode.BadRequest);
        var errors = problem.GetProperty("errors");
        Assert.True(
            errors.EnumerateObject().Any(e => string.Equals(e.Name, field, StringComparison.OrdinalIgnoreCase)),
            $"Expected a validation error on '{field}', got: {errors}");
    }
}
