using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Pokedex.Application.Pokemon;

namespace Pokedex.Api.Controllers;

/// <summary>Provides Pokémon browsing operations.</summary>
[ApiController]
[Route("api/pokemon")]
public sealed class PokemonController : ControllerBase
{
    private readonly IPokemonListService _pokemonListService;
    private readonly IPokemonDetailsService _pokemonDetailsService;
    private readonly IPokemonSearchService _pokemonSearchService;

    /// <summary>Initializes the controller.</summary>
    public PokemonController(
        IPokemonListService pokemonListService,
        IPokemonDetailsService pokemonDetailsService,
        IPokemonSearchService pokemonSearchService)
    {
        _pokemonListService = pokemonListService;
        _pokemonDetailsService = pokemonDetailsService;
        _pokemonSearchService = pokemonSearchService;
    }

    /// <summary>Gets a paginated list of Pokémon.</summary>
    /// <remarks>
    /// Returns stable frontend-facing models. Upstream failures are returned as Problem Details.
    /// </remarks>
    /// <param name="page">The one-based page number. Defaults to 1.</param>
    /// <param name="pageSize">The number of items per page, from 1 through 100. Defaults to 20.</param>
    /// <param name="cancellationToken">Cancels the request when the client disconnects.</param>
    [HttpGet]
    [ProducesResponseType<PaginatedResult<PokemonListItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<PaginatedResult<PokemonListItemDto>>> Get(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _pokemonListService.GetAsync(page, pageSize, cancellationToken);
        return Ok(result);
    }

    /// <summary>Searches Pokémon by partial canonical name or exact numeric identifier.</summary>
    /// <remarks>
    /// Text matching is case-insensitive and ranked by exact match, prefix match, then contains match.
    /// Numeric queries match an exact Pokémon ID. No matches return an empty successful page.
    /// </remarks>
    /// <param name="query">A canonical-name fragment or positive numeric identifier.</param>
    /// <param name="page">The one-based result page. Defaults to 1.</param>
    /// <param name="pageSize">The result page size, from 1 through 100. Defaults to 20.</param>
    /// <param name="cancellationToken">Cancels index loading when the client disconnects.</param>
    [HttpGet("search")]
    [ProducesResponseType<PaginatedResult<PokemonListItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<PaginatedResult<PokemonListItemDto>>> Search(
        [FromQuery] string? query,
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _pokemonSearchService.SearchAsync(
            query ?? string.Empty,
            page,
            pageSize,
            cancellationToken);
        return Ok(result);
    }

    /// <summary>Gets Pokémon details by canonical name or positive numeric identifier.</summary>
    /// <remarks>
    /// Height is returned in decimetres and metres. Weight is returned in hectograms and kilograms.
    /// Types and abilities preserve source slot order, and stats use stable canonical fields.
    /// </remarks>
    /// <param name="nameOrId">A canonical Pokémon name such as pikachu, or an ID such as 25.</param>
    /// <param name="cancellationToken">Cancels the request when the client disconnects.</param>
    [HttpGet("{nameOrId}")]
    [ProducesResponseType<PokemonDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<PokemonDetailsDto>> GetByNameOrId(
        string nameOrId,
        CancellationToken cancellationToken)
    {
        var result = await _pokemonDetailsService.GetAsync(nameOrId, cancellationToken);
        if (result is null)
        {
            return Problem(
                type: "https://pokedex-lab.example/problems/pokemon-not-found",
                title: "Pokémon not found.",
                detail: "No Pokémon matched the requested name or identifier.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(result);
    }
}
