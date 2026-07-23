// oxlint-disable vitest/require-mock-type-parameters
import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '@/api/httpClient'
import { getPokemonPage } from '@/api/pokemonApi'

const pageResponse = {
  page: 2,
  pageSize: 20,
  totalCount: 21,
  totalPages: 2,
  items: [],
}

describe('pokemonApi', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('requests the backend list endpoint with pagination', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValue(new Response(JSON.stringify(pageResponse), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)

    await expect(getPokemonPage(2, 20)).resolves.toEqual(pageResponse)
    expect(fetchMock).toHaveBeenCalledWith(
      '/api/pokemon?page=2&pageSize=20',
      expect.objectContaining({ headers: { Accept: 'application/json' } }),
    )
  })

  it('parses backend Problem Details', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(
        new Response(JSON.stringify({ title: 'Upstream unavailable', status: 502 }), {
          status: 502,
        }),
      ),
    )

    const error = await getPokemonPage(1, 20).catch((cause: unknown) => cause)

    expect(error).toBeInstanceOf(ApiError)
    expect(error).toMatchObject({ message: 'Upstream unavailable', status: 502 })
  })

  it('normalizes network failures', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('network details')))

    await expect(getPokemonPage(1, 20)).rejects.toMatchObject({
      message: 'Unable to reach the Pokedex API.',
    })
  })

  it('preserves abort failures', async () => {
    const aborted = new DOMException('aborted', 'AbortError')
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(aborted))

    await expect(getPokemonPage(1, 20)).rejects.toBe(aborted)
  })
})
