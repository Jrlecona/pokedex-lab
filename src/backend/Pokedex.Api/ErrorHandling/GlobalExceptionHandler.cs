using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pokedex.Application.Favorites;
using Pokedex.Application.Pokemon;

namespace Pokedex.Api.ErrorHandling;

internal sealed class GlobalExceptionHandler : IExceptionHandler
{
    private const string ProblemType = "https://pokedex-lab.example/problems/internal-server-error";
    private const string ProblemTitle = "An unexpected error occurred.";
    private const string ProblemDetail = "The request could not be completed.";

    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested || httpContext.RequestAborted.IsCancellationRequested)
        {
            return false;
        }

        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        var (status, type, title, detail) = exception switch
        {
            InvalidFavoritePokemonException => (
                StatusCodes.Status400BadRequest,
                "https://pokedex-lab.example/problems/invalid-favorite-pokemon",
                "Invalid favorite Pokémon.",
                "Use a positive Pokémon ID, canonical name, display name, and absolute HTTP or HTTPS image URL."),
            InvalidPokemonSearchQueryException => (
                StatusCodes.Status400BadRequest,
                "https://pokedex-lab.example/problems/invalid-pokemon-search-query",
                "Invalid Pokémon search query.",
                "Use a canonical-name fragment or positive numeric identifier of at most 100 characters."),
            InvalidPokemonIdentifierException => (
                StatusCodes.Status400BadRequest,
                "https://pokedex-lab.example/problems/invalid-pokemon-identifier",
                "Invalid Pokémon identifier.",
                "Use a positive numeric identifier or canonical Pokémon name."),
            ExternalServiceTimeoutException => (
                StatusCodes.Status504GatewayTimeout,
                "https://pokedex-lab.example/problems/external-service-timeout",
                "The Pokémon service timed out.",
                "The request could not be completed because an upstream service timed out."),
            ExternalServiceException => (
                StatusCodes.Status502BadGateway,
                "https://pokedex-lab.example/problems/external-service-failure",
                "The Pokémon service is unavailable.",
                "The request could not be completed because an upstream service failed."),
            _ => (
                StatusCodes.Status500InternalServerError,
                ProblemType,
                ProblemTitle,
                ProblemDetail),
        };

        _logger.LogError(
            exception,
            "Unhandled exception for {RequestPath}. Trace identifier: {TraceId}",
            httpContext.Request.Path,
            traceId);

        httpContext.Response.StatusCode = status;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Type = type,
                Title = title,
                Status = status,
                Detail = detail,
                Instance = httpContext.Request.Path,
            },
        });
    }
}
