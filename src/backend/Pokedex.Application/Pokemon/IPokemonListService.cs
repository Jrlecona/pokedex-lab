namespace Pokedex.Application.Pokemon;

/// <summary>Provides the paginated Pokémon list use case.</summary>
public interface IPokemonListService
{
    /// <summary>Gets one page of Pokémon prepared for the public API.</summary>
    Task<PaginatedResult<PokemonListItemDto>> GetAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
