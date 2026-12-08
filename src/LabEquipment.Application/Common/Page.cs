namespace LabEquipment.Application.Common;

/// <summary>One page of a search result, with the number of records matching the search.</summary>
public sealed record Page<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int TotalCount)
{
    public Page<TOut> Map<TOut>(Func<T, TOut> map) => new(Items.Select(map).ToList(), PageNumber, PageSize, TotalCount);
}

/// <summary>Which page of a search to return. Bounds are checked where the request enters the system.</summary>
public sealed record PageRequest(int PageNumber, int PageSize)
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    /// <summary>The highest page number whose offset still fits in an <see cref="int"/> at the largest page size.</summary>
    public const int MaxPageNumber = int.MaxValue / MaxPageSize;

    public int Skip => (PageNumber - 1) * PageSize;
}
