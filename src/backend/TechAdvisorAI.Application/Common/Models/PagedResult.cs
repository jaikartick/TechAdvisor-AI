namespace TechAdvisorAI.Application.Common.Models;

public sealed record PagedResult<T>
{
    public IReadOnlyList<T> Items { get; }

    public int TotalCount { get; }

    public int PageNumber { get; }

    public int PageSize { get; }

    public int TotalPages =>
        (int)Math.Ceiling((double)TotalCount / PageSize);

    public bool HasNextPage =>
        PageNumber < TotalPages;

    public bool HasPreviousPage =>
        PageNumber > 1;

    public PagedResult(
        IEnumerable<T> items,
        int totalCount,
        PaginationRequest pagination)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(pagination);
        ArgumentOutOfRangeException.ThrowIfNegative(totalCount);

        Items = items.ToArray().AsReadOnly();
        TotalCount = totalCount;
        PageNumber = pagination.PageNumber;
        PageSize = pagination.PageSize;
    }
}