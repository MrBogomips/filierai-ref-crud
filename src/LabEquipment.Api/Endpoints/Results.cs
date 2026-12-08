using LabEquipment.Application.Common;

namespace LabEquipment.Api.Endpoints;

/// <summary>Maps the application's failures to problem details responses.</summary>
internal static class FailureResults
{
    /// <param name="failure">The failure to report.</param>
    /// <param name="resource">The resource, as named in messages ("site").</param>
    /// <param name="reference">For a missing reference: the request field and the resource it names.</param>
    /// <param name="duplicate">For a duplicate: what must be unique.</param>
    /// <param name="inUse">For a delete refused: what still refers to the resource.</param>
    public static IResult ToProblem(
        this Failure failure,
        string resource,
        (string Field, string Resource)? reference = null,
        string? duplicate = null,
        string? inUse = null) => failure switch
        {
            Failure.NotFound => TypedResults.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: $"The {resource} does not exist.",
                extensions: Code(failure)),
            Failure.MissingReference when reference is { } r => TypedResults.ValidationProblem(
                new Dictionary<string, string[]> { [r.Field] = [$"The {r.Resource} does not exist."] },
                extensions: Code(failure)),
            Failure.Duplicate => TypedResults.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: $"Another {resource} already has this {duplicate ?? "value"}.",
                extensions: Code(failure)),
            Failure.InUse => TypedResults.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: $"The {resource} still has {inUse ?? "dependent records"}.",
                extensions: Code(failure)),
            _ => throw new InvalidOperationException($"No response is defined for {failure} on a {resource}."),
        };

    private static Dictionary<string, object?> Code(Failure failure) =>
        new() { [ErrorCodes.Member] = ErrorCodes.For(failure) };

    public static IResult NoContentOr(this Outcome outcome, Func<Failure, IResult> problem) =>
        outcome.Failure is { } failure ? problem(failure) : TypedResults.NoContent();
}
