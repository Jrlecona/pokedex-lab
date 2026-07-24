using System.Text.RegularExpressions;

namespace Pokedex.Application.Favorites;

/// <summary>Validates and normalizes favorite input independent of HTTP transport.</summary>
public static partial class FavoritePokemonInput
{
    /// <summary>Maximum canonical-name length persisted by the application.</summary>
    public const int MaximumNameLength = 100;

    /// <summary>Maximum display-name length persisted by the application.</summary>
    public const int MaximumDisplayNameLength = 200;

    /// <summary>Maximum image URL length persisted by the application.</summary>
    public const int MaximumImageUrlLength = 2048;

    /// <summary>Creates a validated favorite record with a server-owned timestamp.</summary>
    public static FavoritePokemonRecord Normalize(
        AddFavoritePokemonRequest request,
        DateTime createdAtUtc)
    {
        ArgumentNullException.ThrowIfNull(request);

        var name = request.Name?.Trim().ToLowerInvariant() ?? string.Empty;
        var displayName = request.DisplayName?.Trim() ?? string.Empty;
        var imageUrl = request.ImageUrl?.Trim() ?? string.Empty;

        if (request.PokemonId < 1
            || name.Length is 0 or > MaximumNameLength
            || !CanonicalNamePattern().IsMatch(name)
            || displayName.Length is 0 or > MaximumDisplayNameLength
            || imageUrl.Length is 0 or > MaximumImageUrlLength
            || !Uri.TryCreate(imageUrl, UriKind.Absolute, out var imageUri)
            || (imageUri.Scheme != Uri.UriSchemeHttp && imageUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidFavoritePokemonException();
        }

        return new FavoritePokemonRecord(
            request.PokemonId,
            name,
            displayName,
            imageUri.AbsoluteUri,
            DateTime.SpecifyKind(createdAtUtc, DateTimeKind.Utc));
    }

    /// <summary>Validates a positive Pokémon identifier.</summary>
    public static void ValidatePokemonId(int pokemonId)
    {
        if (pokemonId < 1)
        {
            throw new InvalidFavoritePokemonException();
        }
    }

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex CanonicalNamePattern();
}

/// <summary>Represents invalid favorite input.</summary>
public sealed class InvalidFavoritePokemonException : Exception
{
    /// <summary>Initializes the validation exception.</summary>
    public InvalidFavoritePokemonException()
        : base("Favorite Pokémon input is invalid.")
    {
    }
}
