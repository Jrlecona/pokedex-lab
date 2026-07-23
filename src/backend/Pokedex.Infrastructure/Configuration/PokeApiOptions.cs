namespace Pokedex.Infrastructure.Configuration;

/// <summary>
/// Defines configuration required for future PokéAPI integration.
/// </summary>
public sealed class PokeApiOptions
{
    /// <summary>
    /// Gets the configuration section name.
    /// </summary>
    public const string SectionName = "PokeApi";

    /// <summary>
    /// Gets the minimum supported request timeout in seconds.
    /// </summary>
    public const int MinimumTimeoutSeconds = 1;

    /// <summary>
    /// Gets the maximum supported request timeout in seconds.
    /// </summary>
    public const int MaximumTimeoutSeconds = 120;

    /// <summary>
    /// Gets the PokéAPI base URL.
    /// </summary>
    public string BaseUrl { get; init; } = string.Empty;

    /// <summary>
    /// Gets the future PokéAPI request timeout in seconds.
    /// </summary>
    public int TimeoutSeconds { get; init; }

    /// <summary>
    /// Determines whether a base URL is an absolute HTTP or HTTPS URI.
    /// </summary>
    /// <param name="value">The configured base URL.</param>
    /// <returns><see langword="true"/> when the value is valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsValidBaseUrl(string value)
    {
        return Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    /// <summary>
    /// Determines whether a timeout is within the supported range.
    /// </summary>
    /// <param name="value">The configured timeout in seconds.</param>
    /// <returns><see langword="true"/> when the value is valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsValidTimeout(int value)
    {
        return value is >= MinimumTimeoutSeconds and <= MaximumTimeoutSeconds;
    }
}
