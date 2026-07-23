import { getJson, requestJson, requestWithoutResponse } from '@/api/httpClient'
import type { AddFavoritePokemonRequest, FavoritePokemon } from '@/models/favorite'

const favoritesUrl = '/api/favorites'

export function getFavorites(signal?: AbortSignal): Promise<FavoritePokemon[]> {
  return getJson<FavoritePokemon[]>(favoritesUrl, signal)
}

export function getFavorite(
  pokemonId: number,
  signal?: AbortSignal,
): Promise<FavoritePokemon> {
  return getJson<FavoritePokemon>(`${favoritesUrl}/${pokemonId}`, signal)
}

export function addFavorite(
  request: AddFavoritePokemonRequest,
  signal?: AbortSignal,
): Promise<FavoritePokemon> {
  return requestJson<FavoritePokemon>(favoritesUrl, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(request),
    signal,
  })
}

export function removeFavorite(pokemonId: number, signal?: AbortSignal): Promise<void> {
  return requestWithoutResponse(`${favoritesUrl}/${pokemonId}`, {
    method: 'DELETE',
    signal,
  })
}
