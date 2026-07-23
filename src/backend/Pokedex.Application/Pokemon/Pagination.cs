namespace Pokedex.Application.Pokemon;

/// <summary>Creates consistent one-based paginated results.</summary>
public static class Pagination
{
    /// <summary>Creates a page after filtering and ordering the complete item collection.</summary>
    public static PaginatedResult<T> Create<T>(
        IReadOnlyList<T> items,
        int page,
        int pageSize)
    {
        ArgumentNullException.ThrowIfNull(items);
        var totalCount = items.Count;
        var totalPages = totalCount == 0 ? 0 : (totalCount + pageSize - 1) / pageSize;
        var offset = checked((page - 1) * pageSize);
        var pageItems = offset >= totalCount
            ? []
            : items.Skip(offset).Take(pageSize).ToArray();

        return new PaginatedResult<T>(page, pageSize, totalCount, totalPages, pageItems);
    }
}
