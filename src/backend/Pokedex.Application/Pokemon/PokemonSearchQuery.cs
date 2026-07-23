using System.Globalization;
using System.Text.RegularExpressions;

namespace Pokedex.Application.Pokemon;

/// <summary>Validates and normalizes Pokémon search queries.</summary>
public static partial class PokemonSearchQuery
{
    /// <summary>Gets the maximum supported normalized query length.</summary>
    public const int MaximumLength = 100;

    /// <summary>Normalizes a valid text query or positive numeric identifier.</summary>
    public static string Normalize(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            throw new InvalidPokemonSearchQueryException();
        }

        var normalized = query.Trim().ToLowerInvariant();
        if (normalized.Length > MaximumLength || !SearchPattern().IsMatch(normalized))
        {
            throw new InvalidPokemonSearchQueryException();
        }

        if (normalized.All(char.IsDigit)
            && (!int.TryParse(
                normalized,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var id)
                || id < 1))
        {
            throw new InvalidPokemonSearchQueryException();
        }

        return normalized;
    }

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex SearchPattern();
}

/// <summary>Represents an invalid Pokémon search query.</summary>
public sealed class InvalidPokemonSearchQueryException : Exception
{
    /// <summary>Initializes the search validation exception.</summary>
    public InvalidPokemonSearchQueryException()
        : base("A search query must be a canonical-name fragment or positive numeric identifier.")
    {
    }
}
