// oxlint-disable vitest/require-mock-type-parameters
import { afterEach, describe, expect, it, vi } from 'vitest'
import { flushPromises, mount } from '@vue/test-utils'
import { createMemoryHistory, createRouter } from 'vue-router'
import { createPinia, setActivePinia } from 'pinia'
import PokemonDetailsView from '@/views/PokemonDetailsView.vue'
import { useFavoritesStore } from '@/stores/favoritesStore'

const detailsResponse = {
  id: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: 'https://images.test/25.png',
  height: { decimetres: 4, metres: 0.4 },
  weight: { hectograms: 60, kilograms: 6 },
  types: [{ name: 'electric', slot: 1 }],
  abilities: [
    { name: 'static', displayName: 'Static', isHidden: false },
    { name: 'lightning-rod', displayName: 'Lightning Rod', isHidden: true },
  ],
  stats: {
    hp: 35,
    attack: 55,
    defense: 40,
    specialAttack: 50,
    specialDefense: 50,
    speed: 90,
  },
}

describe('PokemonDetailsView', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('renders loading and complete details with back navigation', async () => {
    let finish!: (response: Response) => void
    vi.stubGlobal(
      'fetch',
      vi.fn().mockReturnValue(
        new Promise<Response>((resolve) => {
          finish = resolve
        }),
      ),
    )
    const { wrapper } = await mountDetails('/pokemon/pikachu')

    expect(wrapper.get('[role="status"]').text()).toContain('Loading Pokémon details')
    finish(new Response(JSON.stringify(detailsResponse), { status: 200 }))
    await flushPromises()

    expect(wrapper.get('h1').text()).toBe('Pikachu')
    expect(wrapper.text()).toContain('#025')
    expect(wrapper.text()).toContain('Electric')
    expect(wrapper.get('[data-type="electric"]').attributes('title')).toBe('Electric type')
    expect(wrapper.get('[data-type="electric"] svg').attributes('aria-hidden')).toBe('true')
    expect(wrapper.text()).toContain('0.4 m')
    expect(wrapper.text()).toContain('6 kg')
    expect(wrapper.text()).toContain('Hidden ability')
    expect(wrapper.get('a').attributes('href')).toBe('/')
    expect(wrapper.get('.details__favorite .favorite-button').classes()).toContain(
      'favorite-button--icon',
    )
    expect(wrapper.get('.details__favorite svg').attributes('aria-hidden')).toBe('true')
    expect(wrapper.get('[aria-label="Add Pikachu to favorites"]').attributes('aria-pressed')).toBe(
      'false',
    )
    expect(wrapper.text()).not.toContain('Favorite')
  })

  it('renders not-found and generic retry states', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(
        new Response(JSON.stringify({ title: 'Pokémon not found.' }), { status: 404 }),
      )
      .mockResolvedValueOnce(
        new Response(JSON.stringify({ title: 'Service unavailable.' }), { status: 502 }),
      )
      .mockResolvedValueOnce(new Response(JSON.stringify(detailsResponse), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)

    const missing = await mountDetails('/pokemon/missing')
    await flushPromises()
    expect(missing.wrapper.get('h1').text()).toBe('Pokémon not found')
    expect(missing.wrapper.text()).toContain('missing')

    const failed = await mountDetails('/pokemon/pikachu')
    await flushPromises()
    expect(failed.wrapper.get('[role="alert"]').text()).toContain('Service unavailable.')
    await failed.wrapper.get('button').trigger('click')
    await flushPromises()
    expect(failed.wrapper.get('h1').text()).toBe('Pikachu')
  })

  it('loads again when the reused route parameter changes', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(new Response(JSON.stringify(detailsResponse), { status: 200 }))
      .mockResolvedValueOnce(
        new Response(
          JSON.stringify({ ...detailsResponse, id: 1, name: 'bulbasaur', displayName: 'Bulbasaur' }),
          { status: 200 },
        ),
      )
    vi.stubGlobal('fetch', fetchMock)
    const { wrapper, router } = await mountDetails('/pokemon/pikachu')
    await flushPromises()

    await router.push('/pokemon/bulbasaur')
    await flushPromises()

    expect(wrapper.get('h1').text()).toBe('Bulbasaur')
    expect(fetchMock).toHaveBeenLastCalledWith(
      '/api/pokemon/bulbasaur',
      expect.objectContaining({ signal: expect.any(AbortSignal) }),
    )
  })

  it('adds and removes a favorite through synchronized Pinia state', async () => {
    const favoriteResponse = {
      pokemonId: 25,
      name: 'pikachu',
      displayName: 'Pikachu',
      imageUrl: 'https://images.test/25.png',
      createdAtUtc: '2026-07-23T18:00:00Z',
    }
    vi.stubGlobal(
      'fetch',
      vi
        .fn()
        .mockResolvedValueOnce(new Response(JSON.stringify(detailsResponse), { status: 200 }))
        .mockResolvedValueOnce(new Response(JSON.stringify(favoriteResponse), { status: 201 }))
        .mockResolvedValueOnce(new Response(null, { status: 204 })),
    )
    const { wrapper } = await mountDetails('/pokemon/pikachu')
    await flushPromises()
    const store = useFavoritesStore()

    await wrapper.get('[aria-label="Add Pikachu to favorites"]').trigger('click')
    await flushPromises()
    expect(store.isFavorite(25)).toBe(true)
    expect(
      wrapper.get('[aria-label="Remove Pikachu from favorites"]').attributes('aria-pressed'),
    ).toBe('true')

    await wrapper.get('[aria-label="Remove Pikachu from favorites"]').trigger('click')
    await flushPromises()
    expect(store.isFavorite(25)).toBe(false)
  })
})

async function mountDetails(path: string) {
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [
      { path: '/', component: { template: '<p>List</p>' } },
      { path: '/pokemon/:nameOrId', component: PokemonDetailsView },
    ],
  })
  await router.push(path)
  await router.isReady()
  const pinia = createPinia()
  setActivePinia(pinia)
  useFavoritesStore().initialized = true
  const wrapper = mount(PokemonDetailsView, { global: { plugins: [router, pinia] } })
  return { wrapper, router }
}
