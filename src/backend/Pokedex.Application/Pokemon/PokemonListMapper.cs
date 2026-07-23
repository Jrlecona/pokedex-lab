using System.Globalization;

namespace Pokedex.Application.Pokemon;

/// <summary>Maps source Pokémon resources to stable public list items.</summary>
public static class PokemonListMapper
{
    private const string ArtworkBaseUrl =
        "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork";

    /// <summary>Maps a source resource to the public list contract.</summary>
    public static PokemonListItemDto Map(PokemonSourceResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        var id = ParseId(resource.ResourceUrl);
        var name = resource.Name?.Trim()
            ?? throw new InvalidExternalResponseException("A Pokémon resource name was missing.");

        if (name.Length == 0)
        {
            throw new InvalidExternalResponseException("A Pokémon resource name was empty.");
        }

        return new(id, name, FormatDisplayName(name), CreateArtworkUrl(id));
    }

    /// <summary>Extracts a positive numeric identifier from the final resource URL segment.</summary>
    public static int ParseId(string resourceUrl)
    {
        if (!Uri.TryCreate(resourceUrl, UriKind.Absolute, out var uri))
        {
            throw new InvalidExternalResponseException("A Pokémon resource URL was invalid.");
        }

        var segment = uri.AbsolutePath.TrimEnd('/').Split('/').LastOrDefault();
        if (!int.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0)
        {
            throw new InvalidExternalResponseException(
                "A Pokémon resource URL did not contain a valid identifier.");
        }

        return id;
    }

    /// <summary>Converts a canonical hyphenated name into a readable display name.</summary>
    public static string FormatDisplayName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return string.Join(
            ' ',
            name.Split('-', StringSplitOptions.RemoveEmptyEntries)
                .Select(part => char.ToUpperInvariant(part[0]) + part[1..]));
    }

    /// <summary>Creates the shared official-artwork URL for a positive Pokémon identifier.</summary>
    public static string CreateArtworkUrl(int id)
    {
        if (id < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        return $"{ArtworkBaseUrl}/{id}.png";
    }
}
