using System.Globalization;

namespace Pokedex.Application.Pokemon;

/// <summary>Searches the cached lightweight Pokémon resource index.</summary>
public sealed class PokemonSearchService : IPokemonSearchService
{
    private readonly IPokeApiClient _pokeApiClient;

    /// <summary>Initializes the service.</summary>
    public PokemonSearchService(IPokeApiClient pokeApiClient)
    {
        _pokeApiClient = pokeApiClient;
    }

    /// <inheritdoc />
    public async Task<PaginatedResult<PokemonListItemDto>> SearchAsync(
        string query,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var normalized = PokemonSearchQuery.Normalize(query);
        var resources = await _pokeApiClient.GetAllPokemonResourcesAsync(cancellationToken);
        var items = resources.Select(PokemonListMapper.Map);

        IReadOnlyList<PokemonListItemDto> matches;
        if (int.TryParse(
            normalized,
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out var identifier))
        {
            matches = items.Where(item => item.Id == identifier).ToArray();
        }
        else
        {
            matches = items
                .Where(item => item.Name.Contains(normalized, StringComparison.Ordinal))
                .OrderBy(item => GetRank(item.Name, normalized))
                .ThenBy(item => item.Id)
                .ToArray();
        }

        return Pagination.Create(matches, page, pageSize);
    }

    private static int GetRank(string name, string query)
    {
        if (name.Equals(query, StringComparison.Ordinal))
        {
            return 0;
        }

        return name.StartsWith(query, StringComparison.Ordinal) ? 1 : 2;
    }
}
