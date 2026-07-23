namespace Pokedex.Application.Pokemon;

/// <summary>Provides paginated Pokémon search.</summary>
public interface IPokemonSearchService
{
    /// <summary>Searches by partial canonical name or exact numeric identifier.</summary>
    Task<PaginatedResult<PokemonListItemDto>> SearchAsync(
        string query,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
