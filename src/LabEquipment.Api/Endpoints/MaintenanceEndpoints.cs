using LabEquipment.Application.Common;
using LabEquipment.Application.Maintenance;

namespace LabEquipment.Api.Endpoints;

internal static class MaintenanceEndpoints
{
    private static IResult Problem(Failure failure) =>
        failure.ToProblem("maintenance", reference: ("instrumentId", "instrument"));

    public static void MapMaintenanceEndpoints(this IEndpointRouteBuilder app)
    {
        var maintenance = app.MapGroup("/maintenance").WithTags("Maintenance");

        maintenance.MapGet("/", async (
                [AsParameters] MaintenanceSearchQuery query, MaintenanceService service, CancellationToken ct) =>
            TypedResults.Ok(await service.SearchAsync(query.ToFilter(), query.ToPageRequest(), ct)))
            .WithName("SearchMaintenance")
            .ProducesValidationProblem();

        maintenance.MapGet("/{id:guid}", async Task<IResult> (Guid id, MaintenanceService service, CancellationToken ct) =>
            await service.GetAsync(id, ct) is { } task ? TypedResults.Ok(task) : Problem(Failure.NotFound))
            .WithName("GetMaintenance")
            .Produces<MaintenanceResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        maintenance.MapPost("/", async Task<IResult> (
            MaintenanceRequest request, MaintenanceService service, CancellationToken ct) =>
        {
            var outcome = await service.ScheduleAsync(request, ct);
            if (outcome.Failure is { } failure)
            {
                return Problem(failure);
            }

            var task = await service.GetAsync(outcome.Value, ct);
            return TypedResults.Created($"/maintenance/{outcome.Value}", task);
        })
            .WithName("ScheduleMaintenance")
            .Produces<MaintenanceResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        maintenance.MapPut("/{id:guid}", async (
                Guid id, MaintenanceRequest request, MaintenanceService service, CancellationToken ct) =>
            (await service.UpdateAsync(id, request, ct)).NoContentOr(Problem))
            .WithName("UpdateMaintenance")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        maintenance.MapDelete("/{id:guid}", async (Guid id, MaintenanceService service, CancellationToken ct) =>
            (await service.DeleteAsync(id, ct)).NoContentOr(Problem))
            .WithName("DeleteMaintenance")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
