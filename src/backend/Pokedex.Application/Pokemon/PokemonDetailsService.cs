namespace Pokedex.Application.Pokemon;

/// <summary>Implements the Pokémon details use case.</summary>
public sealed class PokemonDetailsService : IPokemonDetailsService
{
    private readonly IPokeApiClient _pokeApiClient;

    /// <summary>Initializes the service.</summary>
    public PokemonDetailsService(IPokeApiClient pokeApiClient)
    {
        _pokeApiClient = pokeApiClient;
    }

    /// <inheritdoc />
    public async Task<PokemonDetailsDto?> GetAsync(
        string nameOrId,
        CancellationToken cancellationToken)
    {
        var normalized = PokemonIdentifier.Normalize(nameOrId);
        var source = await _pokeApiClient.GetPokemonDetailsAsync(normalized, cancellationToken);
        return source is null ? null : PokemonDetailsMapper.Map(source);
    }
}
