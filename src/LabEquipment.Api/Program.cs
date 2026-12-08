using System.Text.Json.Serialization;
using LabEquipment.Api.Endpoints;
using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;
using LabEquipment.Application.Sites;
using LabEquipment.Infrastructure;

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
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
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
