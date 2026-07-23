// oxlint-disable vitest/require-mock-type-parameters
import { effectScope } from 'vue'
import { describe, expect, it, vi } from 'vitest'
import { usePokemonList } from '@/composables/usePokemonList'

const pokemon = {
  id: 1,
  name: 'bulbasaur',
  displayName: 'Bulbasaur',
  imageUrl: 'https://images.test/1.png',
}

describe('usePokemonList', () => {
  it('loads success and empty pages', async () => {
    const loader = vi
      .fn()
      .mockResolvedValueOnce({
        page: 1,
        pageSize: 20,
        totalCount: 1,
        totalPages: 1,
        items: [pokemon],
      })
      .mockResolvedValueOnce({
        page: 2,
        pageSize: 20,
        totalCount: 1,
        totalPages: 1,
        items: [],
      })
    const scope = effectScope()
    const list = scope.run(() => usePokemonList(loader))!

    const firstLoad = list.loadPage(1)
    expect(list.isLoading.value).toBe(true)
    await firstLoad
    expect(list.items.value).toEqual([pokemon])
    expect(list.totalPages.value).toBe(1)

    await list.loadPage(2)
    expect(list.items.value).toEqual([])
    expect(list.error.value).toBeNull()
    scope.stop()
  })

  it('shows errors and retries the current page', async () => {
    const loader = vi
      .fn()
      .mockRejectedValueOnce(new Error('Friendly failure'))
      .mockResolvedValueOnce({
        page: 1,
        pageSize: 20,
        totalCount: 1,
        totalPages: 1,
        items: [pokemon],
      })
    const scope = effectScope()
    const list = scope.run(() => usePokemonList(loader))!

    await list.loadPage(1)
    expect(list.error.value).toBe('Friendly failure')
    await list.retry()
    expect(list.items.value).toEqual([pokemon])
    expect(list.error.value).toBeNull()
    scope.stop()
  })

  it('cancels an older request and ignores its stale result', async () => {
    let finishFirst!: (value: ReturnType<typeof page>) => void
    const first = new Promise<ReturnType<typeof page>>((resolve) => {
      finishFirst = resolve
    })
    const loader = vi.fn().mockReturnValueOnce(first).mockResolvedValueOnce(page(2))
    const scope = effectScope()
    const list = scope.run(() => usePokemonList(loader))!

    const firstLoad = list.loadPage(1)
    await list.loadPage(2)
    finishFirst(page(1))
    await firstLoad

    expect(list.page.value).toBe(2)
    expect(loader.mock.calls[0]?.[2].aborted).toBe(true)
    scope.stop()
  })

  it('uses normal-list and search modes without duplicating request state', async () => {
    const listLoader = vi.fn().mockResolvedValue(page(1))
    const searchLoader = vi.fn().mockResolvedValue({
      ...page(1),
      totalCount: 1,
      totalPages: 1,
      items: [pokemon],
    })
    const scope = effectScope()
    const list = scope.run(() => usePokemonList(listLoader, searchLoader))!

    await list.loadPage(1)
    expect(listLoader).toHaveBeenCalledOnce()
    expect(list.isSearchActive.value).toBe(false)

    await list.loadPage(2, 'pika')
    expect(searchLoader).toHaveBeenCalledWith('pika', 2, 20, expect.any(AbortSignal))
    expect(list.query.value).toBe('pika')
    expect(list.isSearchActive.value).toBe(true)
    scope.stop()
  })

  it('retries the active search and clears back to list mode', async () => {
    const listLoader = vi.fn().mockResolvedValue(page(1))
    const searchLoader = vi
      .fn()
      .mockRejectedValueOnce(new Error('Search unavailable'))
      .mockResolvedValueOnce(page(2))
    const scope = effectScope()
    const list = scope.run(() => usePokemonList(listLoader, searchLoader))!

    await list.loadPage(2, 'char')
    expect(list.error.value).toBe('Search unavailable')
    await list.retry()
    expect(searchLoader).toHaveBeenLastCalledWith('char', 2, 20, expect.any(AbortSignal))

    await list.loadPage(1, '')
    expect(listLoader).toHaveBeenCalledWith(1, 20, expect.any(AbortSignal))
    expect(list.isSearchActive.value).toBe(false)
    scope.stop()
  })

  it('ignores stale rapid-search results', async () => {
    let finishOld!: (value: ReturnType<typeof page>) => void
    const oldSearch = new Promise<ReturnType<typeof page>>((resolve) => {
      finishOld = resolve
    })
    const searchLoader = vi.fn().mockReturnValueOnce(oldSearch).mockResolvedValueOnce(page(2))
    const scope = effectScope()
    const list = scope.run(() => usePokemonList(vi.fn(), searchLoader))!

    const oldLoad = list.loadPage(1, 'pi')
    await list.loadPage(1, 'pika')
    finishOld(page(1))
    await oldLoad

    expect(list.query.value).toBe('pika')
    expect(list.items.value[0]?.id).toBe(2)
    expect(searchLoader.mock.calls[0]?.[3].aborted).toBe(true)
    scope.stop()
  })
})

function page(pageNumber: number) {
  return {
    page: pageNumber,
    pageSize: 20,
    totalCount: 40,
    totalPages: 2,
    items: [{ ...pokemon, id: pageNumber }],
  }
}
