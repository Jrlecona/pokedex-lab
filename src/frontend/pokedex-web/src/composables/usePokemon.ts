import { onScopeDispose, ref } from 'vue'
import { ApiError } from '@/api/httpClient'
import { getPokemonDetails } from '@/api/pokemonApi'
import type { PokemonDetails } from '@/models/pokemon'

type PokemonDetailsLoader = (
  nameOrId: string,
  signal?: AbortSignal,
) => Promise<PokemonDetails>

export function usePokemon(loader: PokemonDetailsLoader = getPokemonDetails) {
  const pokemon = ref<PokemonDetails | null>(null)
  const isLoading = ref(false)
  const error = ref<string | null>(null)
  const isNotFound = ref(false)
  const requestedIdentifier = ref('')
  let currentController: AbortController | undefined
  let requestSequence = 0

  async function load(nameOrId: string): Promise<void> {
    currentController?.abort()
    const controller = new AbortController()
    currentController = controller
    const sequence = ++requestSequence
    requestedIdentifier.value = nameOrId
    pokemon.value = null
    error.value = null
    isNotFound.value = false
    isLoading.value = true

    try {
      const result = await loader(nameOrId, controller.signal)
      if (sequence !== requestSequence) return
      pokemon.value = result
    } catch (cause) {
      if (controller.signal.aborted || sequence !== requestSequence) return

      if (cause instanceof ApiError && cause.status === 404) {
        isNotFound.value = true
      } else {
        error.value =
          cause instanceof Error && cause.message
            ? cause.message
            : 'Unable to load Pokémon details. Please try again.'
      }
    } finally {
      if (sequence === requestSequence) {
        isLoading.value = false
      }
    }
  }

  function retry(): Promise<void> {
    return load(requestedIdentifier.value)
  }

  onScopeDispose(() => currentController?.abort())

  return {
    pokemon,
    isLoading,
    error,
    isNotFound,
    requestedIdentifier,
    load,
    retry,
  }
}
