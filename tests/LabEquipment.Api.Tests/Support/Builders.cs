using LabEquipment.Application.Instruments;
using LabEquipment.Application.Maintenance;
using LabEquipment.Application.Sites;

namespace LabEquipment.Api.Tests.Support;

/// <summary>Creates the records a test needs through the API.</summary>
internal static class Builders
{
    public static Task<SiteResponse> CreateSite(this HttpClient client, string? name = null) =>
        client.CreateAndRead<SiteResponse>("/sites", new { name = name ?? Unique.Name("site"), address = "Building A" });

    public static async Task<InstrumentResponse> CreateInstrument(
        this HttpClient client,
        Guid? siteId = null,
        string? name = null,
        string status = "InService",
        string? manufacturer = "Acme",
        string? model = "X1")
    {
        var site = siteId ?? (await client.CreateSite()).Id;
        return await client.CreateAndRead<InstrumentResponse>("/instruments", new
        {
            name = name ?? Unique.Name("instrument"),
            serialNumber = Unique.Name("SN"),
            manufacturer,
            model,
            siteId = site,
            status,
            commissionedOn = "2024-03-01",
        });
    }

    public static async Task<MaintenanceResponse> CreateMaintenance(
        this HttpClient client, Guid? instrumentId = null, string dueOn = "2026-06-01", string? completedOn = null)
    {
        var instrument = instrumentId ?? (await client.CreateInstrument()).Id;
        return await client.CreateAndRead<MaintenanceResponse>("/maintenance", new
        {
            instrumentId = instrument,
            description = "Calibration",
            dueOn,
            completedOn,
            notes = "Yearly",
        });
    }
}
