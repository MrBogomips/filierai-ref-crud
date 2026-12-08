using LabEquipment.Application.Common;
using LabEquipment.Application.Sites;

namespace LabEquipment.Api.Endpoints;

internal static class SiteEndpoints
{
    private static IResult Problem(Failure failure) =>
        failure.ToProblem("site", duplicate: "name", inUse: "instruments");

    public static void MapSiteEndpoints(this IEndpointRouteBuilder app)
    {
        var sites = app.MapGroup("/sites").WithTags("Sites");

        sites.MapGet("/", async ([AsParameters] SiteListQuery query, SiteService service, CancellationToken ct) =>
            TypedResults.Ok(await service.ListAsync(query.ToPageRequest(), ct)))
            .WithName("ListSites")
            .ProducesValidationProblem();

        sites.MapGet("/{id:guid}", async Task<IResult> (Guid id, SiteService service, CancellationToken ct) =>
            await service.GetAsync(id, ct) is { } site ? TypedResults.Ok(site) : Problem(Failure.NotFound))
            .WithName("GetSite")
            .Produces<SiteResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        sites.MapPost("/", async Task<IResult> (SiteRequest request, SiteService service, CancellationToken ct) =>
        {
            var outcome = await service.CreateAsync(request, ct);
            if (outcome.Failure is { } failure)
            {
                return Problem(failure);
            }

            var site = await service.GetAsync(outcome.Value, ct);
            return TypedResults.Created($"/sites/{outcome.Value}", site);
        })
            .WithName("CreateSite")
            .Produces<SiteResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);

        sites.MapPut("/{id:guid}", async (Guid id, SiteRequest request, SiteService service, CancellationToken ct) =>
            (await service.UpdateAsync(id, request, ct)).NoContentOr(Problem))
            .WithName("UpdateSite")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        sites.MapDelete("/{id:guid}", async (Guid id, SiteService service, CancellationToken ct) =>
            (await service.DeleteAsync(id, ct)).NoContentOr(Problem))
            .WithName("DeleteSite")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
