using System.Text.Json.Serialization;
using LabEquipment.Api.Endpoints;
using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;
using LabEquipment.Application.Sites;
using LabEquipment.Infrastructure;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("LabEquipment")
    ?? throw new InvalidOperationException("The connection string 'LabEquipment' is not configured.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<SiteService>();
builder.Services.AddScoped<InstrumentService>();
builder.Services.AddScoped<MaintenanceService>();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddValidation();
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    // Every error body carries a stable code; the ones written by the framework get theirs here.
    var problem = context.ProblemDetails;
    if (!problem.Extensions.ContainsKey(ErrorCodes.Member))
    {
        problem.Extensions[ErrorCodes.Member] = problem is HttpValidationProblemDetails
            ? ErrorCodes.ValidationFailed
            : ErrorCodes.ForStatus(problem.Status);
    }
});
builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer(ErrorCodes.AddToSchema);
    options.AddSchemaTransformer(RequiredFields.AlignSchema);
    options.AddDocumentTransformer(RequiredFields.AlignDocument);
    options.AddOperationTransformer((operation, _, _) =>
    {
        // Any operation can fail with an unhandled error, answered with the same body.
        operation.Responses ??= [];
        operation.Responses.TryAdd("500", new OpenApiResponse
        {
            Description = "Internal Server Error",
            Content = new Dictionary<string, OpenApiMediaType>
            {
                ["application/problem+json"] = new()
                {
                    Schema = new OpenApiSchemaReference("ProblemDetails"),
                },
            },
        });
        return Task.CompletedTask;
    });
});
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await app.Services.MigrateDatabaseAsync(app.Lifetime.ApplicationStopping);
}

app.UseExceptionHandler(new ExceptionHandlerOptions
{
    // A body or parameter that cannot be read is the client's error: keep its 400 instead of a 500.
    StatusCodeSelector = exception =>
        exception is BadHttpRequestException badRequest ? badRequest.StatusCode : StatusCodes.Status500InternalServerError,
});
app.UseStatusCodePages();

app.MapOpenApi();
app.MapHealthChecks("/health");
app.MapSiteEndpoints();
app.MapInstrumentEndpoints();
app.MapMaintenanceEndpoints();

await app.RunAsync();

/// <summary>Entry point, visible to the in-process tests.</summary>
public partial class Program;
