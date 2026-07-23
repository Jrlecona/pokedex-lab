import { computed, onScopeDispose, ref } from 'vue'
import { getPokemonPage } from '@/api/pokemonApi'
import type { PaginatedResponse } from '@/models/pagination'
import type { PokemonListItem } from '@/models/pokemon'

type PokemonPageLoader = (
  page: number,
  pageSize: number,
  signal?: AbortSignal,
) => Promise<PaginatedResponse<PokemonListItem>>

export function usePokemonList(loader: PokemonPageLoader = getPokemonPage) {
  const items = ref<PokemonListItem[]>([])
  const page = ref(1)
  const pageSize = ref(20)
  const totalCount = ref(0)
  const totalPages = ref(0)
  const isLoading = ref(false)
  const error = ref<string | null>(null)
  let currentController: AbortController | undefined
  let requestSequence = 0

  async function loadPage(requestedPage: number): Promise<void> {
    currentController?.abort()
    const controller = new AbortController()
    currentController = controller
    const sequence = ++requestSequence
    isLoading.value = true
    error.value = null

    try {
      const result = await loader(requestedPage, pageSize.value, controller.signal)
      if (sequence !== requestSequence) return

      items.value = result.items
      page.value = result.page
      totalCount.value = result.totalCount
      totalPages.value = result.totalPages
    } catch (cause) {
      if (controller.signal.aborted || sequence !== requestSequence) return

      items.value = []
      error.value =
        cause instanceof Error && cause.message
          ? cause.message
          : 'Unable to load Pokémon. Please try again.'
    } finally {
      if (sequence === requestSequence) {
        isLoading.value = false
      }
    }
  }

  function retry(): Promise<void> {
    return loadPage(page.value)
  }

  onScopeDispose(() => currentController?.abort())

  return {
    items,
    page,
    pageSize,
    totalCount,
    totalPages,
    isLoading,
    error,
    hasItems: computed(() => items.value.length > 0),
    loadPage,
    retry,
  }
}
