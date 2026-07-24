using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Pokedex.Application.Favorites;

namespace Pokedex.Api.Controllers;

/// <summary>Manages the single shared local Pokémon favorites collection.</summary>
[ApiController]
[Route("api/favorites")]
public sealed class FavoritesController : ControllerBase
{
    private readonly IFavoritePokemonService _favoritePokemonService;

    /// <summary>Initializes the controller.</summary>
    public FavoritesController(IFavoritePokemonService favoritePokemonService)
    {
        _favoritePokemonService = favoritePokemonService;
    }

    /// <summary>Gets all saved favorites ordered by ascending Pokémon identifier.</summary>
    /// <remarks>Returns an empty array when the shared local collection has no favorites.</remarks>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<FavoritePokemonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<FavoritePokemonDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await _favoritePokemonService.GetAllAsync(cancellationToken));
    }

    /// <summary>Gets a saved favorite by Pokémon identifier.</summary>
    [HttpGet("{pokemonId:int}")]
    [ProducesResponseType<FavoritePokemonDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<FavoritePokemonDto>> GetByPokemonId(
        [Range(1, int.MaxValue)] int pokemonId,
        CancellationToken cancellationToken)
    {
        var favorite = await _favoritePokemonService.GetByPokemonIdAsync(
            pokemonId,
            cancellationToken);
        if (favorite is null)
        {
            return Problem(
                type: "https://pokedex-lab.example/problems/favorite-not-found",
                title: "Favorite Pokémon not found.",
                detail: "The requested Pokémon is not in the shared favorites collection.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(favorite);
    }

    /// <summary>Adds a Pokémon snapshot to the shared favorites collection.</summary>
    /// <remarks>
    /// A new favorite returns 201. Repeating the same Pokémon ID is idempotent and returns the
    /// existing favorite with 200. The server assigns the creation timestamp.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType<FavoritePokemonDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<FavoritePokemonDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<FavoritePokemonDto>> Add(
        AddFavoritePokemonRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _favoritePokemonService.AddAsync(request, cancellationToken);
        if (!result.Created)
        {
            return Ok(result.Favorite);
        }

        return CreatedAtAction(
            nameof(GetByPokemonId),
            new { pokemonId = result.Favorite.PokemonId },
            result.Favorite);
    }

    /// <summary>Removes a Pokémon favorite when present.</summary>
    /// <remarks>Deleting a missing favorite is idempotent and also returns 204.</remarks>
    [HttpDelete("{pokemonId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Remove(
        [Range(1, int.MaxValue)] int pokemonId,
        CancellationToken cancellationToken)
    {
        await _favoritePokemonService.RemoveAsync(pokemonId, cancellationToken);
        return NoContent();
    }
}
