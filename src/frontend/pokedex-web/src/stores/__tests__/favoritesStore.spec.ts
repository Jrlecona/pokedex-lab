// oxlint-disable vitest/require-mock-type-parameters
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import { useFavoritesStore } from '@/stores/favoritesStore'

const favorite = {
  pokemonId: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: 'https://images.test/25.png',
  createdAtUtc: '2026-07-23T18:00:00Z',
}
const candidate = {
  id: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: favorite.imageUrl,
}
const bulbasaurFavorite = {
  pokemonId: 1,
  name: 'bulbasaur',
  displayName: 'Bulbasaur',
  imageUrl: 'https://images.test/1.png',
  createdAtUtc: '2026-07-23T18:01:00Z',
}

describe('favoritesStore', () => {
  beforeEach(() => setActivePinia(createPinia()))
  afterEach(() => vi.unstubAllGlobals())

  it('starts empty and initializes only once from the backend', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValue(new Response(JSON.stringify([favorite]), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)
    const store = useFavoritesStore()

    expect(store.favorites).toEqual([])
    expect(store.initialized).toBe(false)
    await store.loadFavorites()
    await store.loadFavorites()

    expect(store.initialized).toBe(true)
    expect(store.isFavorite(25)).toBe(true)
    expect(fetchMock).toHaveBeenCalledTimes(1)
  })

  it('orders loaded and newly added favorites by Pokemon number', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(
        new Response(JSON.stringify([favorite, bulbasaurFavorite]), { status: 200 }),
      )
      .mockResolvedValueOnce(new Response(JSON.stringify(favorite), { status: 201 }))
    vi.stubGlobal('fetch', fetchMock)
    const store = useFavoritesStore()

    await store.loadFavorites()
    expect(store.favorites.map((item) => item.pokemonId)).toEqual([1, 25])

    store.favorites = [bulbasaurFavorite]
    await store.addFavorite(candidate)
    expect(store.favorites.map((item) => item.pokemonId)).toEqual([1, 25])
  })

  it('adds, prevents duplicate local adds, and removes favorites', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(new Response(JSON.stringify(favorite), { status: 201 }))
      .mockResolvedValueOnce(new Response(null, { status: 204 }))
    vi.stubGlobal('fetch', fetchMock)
    const store = useFavoritesStore()
    store.initialized = true

    await store.addFavorite(candidate)
    await store.addFavorite(candidate)
    expect(store.isFavorite(25)).toBe(true)
    expect(store.favorites).toEqual([favorite])
    expect(fetchMock).toHaveBeenCalledTimes(1)

    await store.removeFavorite(25)
    await store.removeFavorite(25)
    expect(store.isFavorite(25)).toBe(false)
    expect(fetchMock).toHaveBeenCalledTimes(2)
  })

  it('tracks pending state and prevents concurrent operations', async () => {
    let finish!: (response: Response) => void
    vi.stubGlobal(
      'fetch',
      vi.fn().mockReturnValue(
        new Promise<Response>((resolve) => {
          finish = resolve
        }),
      ),
    )
    const store = useFavoritesStore()
    store.initialized = true

    const first = store.toggleFavorite(candidate)
    const second = store.toggleFavorite(candidate)
    expect(store.isPending(25)).toBe(true)
    finish(new Response(JSON.stringify(favorite), { status: 201 }))
    await Promise.all([first, second])

    expect(store.isPending(25)).toBe(false)
    expect(store.isFavorite(25)).toBe(true)
  })

  it('preserves confirmed state after add and remove failures', async () => {
    vi.stubGlobal(
      'fetch',
      vi
        .fn()
        .mockImplementation(() =>
          Promise.resolve(
            new Response(JSON.stringify({ title: 'Write failed.' }), { status: 500 }),
          ),
        ),
    )
    const store = useFavoritesStore()
    store.initialized = true

    await expect(store.addFavorite(candidate)).rejects.toThrow('Write failed.')
    expect(store.isFavorite(25)).toBe(false)
    expect(store.error).toBe('The favorite could not be saved.')

    store.favorites = [favorite]
    await expect(store.removeFavorite(25)).rejects.toThrow('Write failed.')
    expect(store.isFavorite(25)).toBe(true)
    expect(store.error).toBe('The favorite could not be removed.')
  })

  it('retries failed initialization and never reads localStorage', async () => {
    const localStorageSpy = vi.spyOn(Storage.prototype, 'getItem')
    vi.stubGlobal(
      'fetch',
      vi
        .fn()
        .mockResolvedValueOnce(
          new Response(JSON.stringify({ title: 'Unavailable.' }), { status: 500 }),
        )
        .mockResolvedValueOnce(new Response(JSON.stringify([]), { status: 200 })),
    )
    const store = useFavoritesStore()

    await expect(store.loadFavorites()).rejects.toThrow('Unavailable.')
    expect(store.initialized).toBe(false)
    expect(store.error).toBe('Favorites are temporarily unavailable.')
    await store.retry()

    expect(store.initialized).toBe(true)
    expect(store.error).toBeNull()
    expect(localStorageSpy).not.toHaveBeenCalled()
  })
})
