namespace Pokedex.Infrastructure.Persistence.Entities;

/// <summary>Stores the lightweight snapshot required to render a Pokémon favorite.</summary>
public sealed class FavoritePokemonEntity
{
    /// <summary>Gets or sets the persistence-only primary key.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the stable Pokémon identifier.</summary>
    public int PokemonId { get; set; }

    /// <summary>Gets or sets the normalized canonical Pokémon name.</summary>
    public required string Name { get; set; }

    /// <summary>Gets or sets the display name snapshot.</summary>
    public required string DisplayName { get; set; }

    /// <summary>Gets or sets the artwork URL snapshot.</summary>
    public required string ImageUrl { get; set; }

    /// <summary>Gets or sets the UTC creation timestamp.</summary>
    public DateTime CreatedAtUtc { get; set; }
}
