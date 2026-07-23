namespace Pokedex.Application.Pokemon;

/// <summary>Provides the Pokémon details use case.</summary>
public interface IPokemonDetailsService
{
    /// <summary>Gets a Pokémon by canonical name or positive numeric identifier.</summary>
    Task<PokemonDetailsDto?> GetAsync(
        string nameOrId,
        CancellationToken cancellationToken);
}
