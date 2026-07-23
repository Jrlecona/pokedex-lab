// oxlint-disable vitest/require-mock-type-parameters
import { afterEach, describe, expect, it, vi } from 'vitest'
import {
  addFavorite,
  getFavorite,
  getFavorites,
  removeFavorite,
} from '@/api/favoritesApi'

const favorite = {
  pokemonId: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: 'https://images.test/25.png',
  createdAtUtc: '2026-07-23T18:00:00Z',
}

describe('favoritesApi', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('gets all favorites and one favorite by ID', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(new Response(JSON.stringify([favorite]), { status: 200 }))
      .mockResolvedValueOnce(new Response(JSON.stringify(favorite), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)

    await expect(getFavorites()).resolves.toEqual([favorite])
    await expect(getFavorite(25)).resolves.toEqual(favorite)
    expect(fetchMock).toHaveBeenNthCalledWith(
      1,
      '/api/favorites',
      expect.objectContaining({ headers: { Accept: 'application/json' } }),
    )
    expect(fetchMock).toHaveBeenNthCalledWith(
      2,
      '/api/favorites/25',
      expect.objectContaining({ headers: { Accept: 'application/json' } }),
    )
  })

  it('posts the stable snapshot and deletes by ID', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(new Response(JSON.stringify(favorite), { status: 201 }))
      .mockResolvedValueOnce(new Response(null, { status: 204 }))
    vi.stubGlobal('fetch', fetchMock)
    const request = {
      pokemonId: 25,
      name: 'pikachu',
      displayName: 'Pikachu',
      imageUrl: favorite.imageUrl,
    }

    await expect(addFavorite(request)).resolves.toEqual(favorite)
    await expect(removeFavorite(25)).resolves.toBeUndefined()
    expect(fetchMock).toHaveBeenNthCalledWith(
      1,
      '/api/favorites',
      expect.objectContaining({
        method: 'POST',
        body: JSON.stringify(request),
        headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
      }),
    )
    expect(fetchMock).toHaveBeenNthCalledWith(
      2,
      '/api/favorites/25',
      expect.objectContaining({ method: 'DELETE' }),
    )
  })

  it('parses Problem Details and preserves abort behavior', async () => {
    vi.stubGlobal(
      'fetch',
      vi
        .fn()
        .mockResolvedValueOnce(
          new Response(JSON.stringify({ title: 'Favorites unavailable.' }), { status: 500 }),
        )
        .mockRejectedValueOnce(new DOMException('Aborted', 'AbortError')),
    )

    await expect(getFavorites()).rejects.toMatchObject({
      message: 'Favorites unavailable.',
      status: 500,
    })
    await expect(getFavorites(new AbortController().signal)).rejects.toMatchObject({
      name: 'AbortError',
    })
  })
})
