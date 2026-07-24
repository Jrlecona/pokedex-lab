import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import {
  addFavorite as addFavoriteRequest,
  getFavorites,
  removeFavorite as removeFavoriteRequest,
} from '@/api/favoritesApi'
import type { FavoriteCandidate, FavoritePokemon } from '@/models/favorite'

function orderByPokemonId(favorites: FavoritePokemon[]): FavoritePokemon[] {
  return [...favorites].sort((left, right) => left.pokemonId - right.pokemonId)
}

export const useFavoritesStore = defineStore('favorites', () => {
  const favorites = ref<FavoritePokemon[]>([])
  const isLoading = ref(false)
  const error = ref<string | null>(null)
  const initialized = ref(false)
  const pendingPokemonIds = ref(new Set<number>())
  let loadPromise: Promise<void> | undefined

  const favoriteIds = computed(() => new Set(favorites.value.map((favorite) => favorite.pokemonId)))

  function isFavorite(pokemonId: number): boolean {
    return favoriteIds.value.has(pokemonId)
  }

  function isPending(pokemonId: number): boolean {
    return pendingPokemonIds.value.has(pokemonId)
  }

  function loadFavorites(signal?: AbortSignal): Promise<void> {
    if (initialized.value) return Promise.resolve()
    if (loadPromise) return loadPromise

    isLoading.value = true
    error.value = null
    loadPromise = getFavorites(signal)
      .then((result) => {
        favorites.value = orderByPokemonId(result)
        initialized.value = true
      })
      .catch((loadError: unknown) => {
        if (loadError instanceof DOMException && loadError.name === 'AbortError') throw loadError
        error.value = 'Favorites are temporarily unavailable.'
        throw loadError
      })
      .finally(() => {
        isLoading.value = false
        loadPromise = undefined
      })

    return loadPromise
  }

  function retry(): Promise<void> {
    return loadFavorites()
  }

  async function addFavorite(pokemon: FavoriteCandidate): Promise<void> {
    if (isPending(pokemon.id) || isFavorite(pokemon.id)) return
    setPending(pokemon.id, true)
    error.value = null

    try {
      const favorite = await addFavoriteRequest({
        pokemonId: pokemon.id,
        name: pokemon.name,
        displayName: pokemon.displayName,
        imageUrl: pokemon.imageUrl,
      })
      favorites.value = orderByPokemonId([
        favorite,
        ...favorites.value.filter((candidate) => candidate.pokemonId !== favorite.pokemonId),
      ])
    } catch (actionError) {
      error.value = 'The favorite could not be saved.'
      throw actionError
    } finally {
      setPending(pokemon.id, false)
    }
  }

  async function removeFavorite(pokemonId: number): Promise<void> {
    if (isPending(pokemonId) || !isFavorite(pokemonId)) return
    setPending(pokemonId, true)
    error.value = null

    try {
      await removeFavoriteRequest(pokemonId)
      favorites.value = favorites.value.filter(
        (favorite) => favorite.pokemonId !== pokemonId,
      )
    } catch (actionError) {
      error.value = 'The favorite could not be removed.'
      throw actionError
    } finally {
      setPending(pokemonId, false)
    }
  }

  function toggleFavorite(pokemon: FavoriteCandidate): Promise<void> {
    return isFavorite(pokemon.id) ? removeFavorite(pokemon.id) : addFavorite(pokemon)
  }

  function setPending(pokemonId: number, pending: boolean): void {
    const next = new Set(pendingPokemonIds.value)
    if (pending) next.add(pokemonId)
    else next.delete(pokemonId)
    pendingPokemonIds.value = next
  }

  return {
    favorites,
    favoriteIds,
    isLoading,
    error,
    initialized,
    pendingPokemonIds,
    loadFavorites,
    retry,
    addFavorite,
    removeFavorite,
    toggleFavorite,
    isFavorite,
    isPending,
  }
})
