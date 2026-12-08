using System.Text.Json.Nodes;
using LabEquipment.Application.Common;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace LabEquipment.Api.Endpoints;

/// <summary>
/// The stable, machine-readable codes of every error response. Clients branch on these; titles and details are
/// for people. A published code is never renamed or reused.
/// </summary>
public static class ErrorCodes
{
    public const string NotFound = "not_found";
    public const string Duplicate = "duplicate";
    public const string InUse = "in_use";
    public const string ValidationFailed = "validation_failed";
    public const string BadRequest = "bad_request";
    public const string InternalError = "internal_error";

    /// <summary>The members of the problem details that carry the code.</summary>
    public const string Member = "code";

    public static readonly IReadOnlyList<string> All =
        [NotFound, Duplicate, InUse, ValidationFailed, BadRequest, InternalError];

    public static string For(Failure failure) => failure switch
    {
        Failure.NotFound => NotFound,
        Failure.Duplicate => Duplicate,
        Failure.InUse => InUse,
        Failure.MissingReference => ValidationFailed,
        _ => throw new InvalidOperationException($"No error code is defined for {failure}."),
    };

    /// <summary>The code of a problem details written by the framework, from its status.</summary>
    public static string ForStatus(int? status) => status switch
    {
        404 => NotFound,
        >= 400 and < 500 => BadRequest,
        _ => InternalError,
    };

    /// <summary>Lists the codes in the contract: the schema of the problem details gets a <c>code</c> enum.</summary>
    public static Task AddToSchema(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken ct)
    {
        if (context.JsonTypeInfo.Type.Name is "ProblemDetails" or "HttpValidationProblemDetails")
        {
            schema.Properties ??= new Dictionary<string, IOpenApiSchema>();
            schema.Properties[Member] = new OpenApiSchema
            {
                Type = JsonSchemaType.String,
                Enum = All.Select(code => (JsonNode)JsonValue.Create(code)!).ToList(),
                Description = "Stable machine-readable error code.",
            };
        }

        return Task.CompletedTask;
    }
}
