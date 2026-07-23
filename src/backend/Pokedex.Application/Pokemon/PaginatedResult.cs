namespace Pokedex.Application.Pokemon;

/// <summary>Represents a one-based page of results.</summary>
public sealed record PaginatedResult<T>(
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    IReadOnlyList<T> Items);
