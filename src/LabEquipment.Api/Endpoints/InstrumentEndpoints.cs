using LabEquipment.Application.Common;
using LabEquipment.Application.Instruments;

namespace LabEquipment.Api.Endpoints;

internal static class InstrumentEndpoints
{
    private static IResult Problem(Failure failure) =>
        failure.ToProblem("instrument", reference: ("siteId", "site"), duplicate: "serial number", inUse: "maintenance");

    public static void MapInstrumentEndpoints(this IEndpointRouteBuilder app)
    {
        var instruments = app.MapGroup("/instruments").WithTags("Instruments");

        instruments.MapGet("/", async (
                [AsParameters] InstrumentSearchQuery query, InstrumentService service, CancellationToken ct) =>
            TypedResults.Ok(await service.SearchAsync(query.ToFilter(), query.ToPageRequest(), ct)))
            .WithName("SearchInstruments")
            .ProducesValidationProblem();

        instruments.MapGet("/{id:guid}", async Task<IResult> (Guid id, InstrumentService service, CancellationToken ct) =>
            await service.GetAsync(id, ct) is { } instrument ? TypedResults.Ok(instrument) : Problem(Failure.NotFound))
            .WithName("GetInstrument")
            .Produces<InstrumentResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        instruments.MapPost("/", async Task<IResult> (
            InstrumentRequest request, InstrumentService service, CancellationToken ct) =>
        {
            var outcome = await service.CreateAsync(request, ct);
            if (outcome.Failure is { } failure)
            {
                return Problem(failure);
            }

            var instrument = await service.GetAsync(outcome.Value, ct);
            return TypedResults.Created($"/instruments/{outcome.Value}", instrument);
        })
            .WithName("CreateInstrument")
            .Produces<InstrumentResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);

        instruments.MapPut("/{id:guid}", async (
                Guid id, InstrumentRequest request, InstrumentService service, CancellationToken ct) =>
            (await service.UpdateAsync(id, request, ct)).NoContentOr(Problem))
            .WithName("UpdateInstrument")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        instruments.MapDelete("/{id:guid}", async (Guid id, InstrumentService service, CancellationToken ct) =>
            (await service.DeleteAsync(id, ct)).NoContentOr(Problem))
            .WithName("DeleteInstrument")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
