namespace Pokedex.Application.Pokemon;

/// <summary>Implements the paginated Pokémon list use case.</summary>
public sealed class PokemonListService : IPokemonListService
{
    private readonly IPokeApiClient _pokeApiClient;

    /// <summary>Initializes the service.</summary>
    public PokemonListService(IPokeApiClient pokeApiClient)
    {
        _pokeApiClient = pokeApiClient;
    }

    /// <inheritdoc />
    public async Task<PaginatedResult<PokemonListItemDto>> GetAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var offset = checked((page - 1) * pageSize);
        var sourcePage = await _pokeApiClient.GetPokemonAsync(offset, pageSize, cancellationToken);
        var items = sourcePage.Items.Select(PokemonListMapper.Map).ToArray();
        var totalPages = sourcePage.TotalCount == 0
            ? 0
            : (sourcePage.TotalCount + pageSize - 1) / pageSize;

        return new(page, pageSize, sourcePage.TotalCount, totalPages, items);
    }
}
