namespace Pokedex.Application.Pokemon;

/// <summary>Defines the application boundary for retrieving Pokémon list resources.</summary>
public interface IPokeApiClient
{
    /// <summary>Retrieves a page of resources using zero-based offset pagination.</summary>
    Task<PokemonSourcePage> GetPokemonAsync(int offset, int limit, CancellationToken cancellationToken);

    /// <summary>Retrieves details by a normalized canonical name or numeric identifier.</summary>
    Task<PokemonDetailsSource?> GetPokemonDetailsAsync(
        string normalizedNameOrId,
        CancellationToken cancellationToken);
}
