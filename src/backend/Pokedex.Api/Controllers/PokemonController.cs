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

    /// <summary>Initializes the controller.</summary>
    public PokemonController(IPokemonListService pokemonListService)
    {
        _pokemonListService = pokemonListService;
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
}
