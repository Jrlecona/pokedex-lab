using System.Globalization;
using System.Text.RegularExpressions;

namespace Pokedex.Application.Pokemon;

/// <summary>Validates and normalizes public Pokémon identifiers.</summary>
public static partial class PokemonIdentifier
{
    /// <summary>Normalizes a canonical name or positive numeric identifier.</summary>
    public static string Normalize(string nameOrId)
    {
        if (string.IsNullOrWhiteSpace(nameOrId))
        {
            throw new InvalidPokemonIdentifierException();
        }

        var value = nameOrId.Trim();
        if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var id))
        {
            if (id < 1)
            {
                throw new InvalidPokemonIdentifierException();
            }

            return id.ToString(CultureInfo.InvariantCulture);
        }

        var normalized = value.ToLowerInvariant();
        if (!CanonicalNamePattern().IsMatch(normalized))
        {
            throw new InvalidPokemonIdentifierException();
        }

        return normalized;
    }

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex CanonicalNamePattern();
}

/// <summary>Represents an invalid public Pokémon identifier.</summary>
public sealed class InvalidPokemonIdentifierException : Exception
{
    /// <summary>Initializes the validation exception.</summary>
    public InvalidPokemonIdentifierException()
        : base("A Pokémon identifier must be a positive number or canonical name.")
    {
    }
}
