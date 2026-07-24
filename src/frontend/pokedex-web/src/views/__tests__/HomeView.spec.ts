// oxlint-disable vitest/require-mock-type-parameters
import { afterEach, describe, expect, it, vi } from 'vitest'
import { flushPromises, mount } from '@vue/test-utils'
import { createMemoryHistory, createRouter } from 'vue-router'
import { createPinia, setActivePinia } from 'pinia'
import PokemonSearch from '@/components/pokemon/PokemonSearch.vue'
import HomeView from '@/views/HomeView.vue'
import { useFavoritesStore } from '@/stores/favoritesStore'

const successfulPage = {
  page: 1,
  pageSize: 20,
  totalCount: 1,
  totalPages: 1,
  items: [
    {
      id: 1,
      name: 'bulbasaur',
      displayName: 'Bulbasaur',
      imageUrl: 'https://images.test/1.png',
    },
  ],
}

describe('HomeView', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('normalizes route pagination and renders success', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(new Response(JSON.stringify(successfulPage), { status: 200 })),
    )
    const { wrapper, router } = await mountHome('/?page=invalid')

    await flushPromises()
    expect(router.currentRoute.value.query.page).toBe('1')
    expect(wrapper.text()).toContain('Bulbasaur')
    expect(wrapper.text()).toContain('#001')
  })

  it('renders loading, empty, error, and retry states', async () => {
    let finish!: (response: Response) => void
    const pending = new Promise<Response>((resolve) => {
      finish = resolve
    })
    const fetchMock = vi
      .fn()
      .mockReturnValueOnce(pending)
      .mockResolvedValueOnce(new Response(JSON.stringify(successfulPage), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)
    const { wrapper } = await mountHome('/?page=1')

    expect(wrapper.get('[role="status"]').text()).toContain('Loading Pokémon')
    finish(new Response(JSON.stringify({ title: 'Temporarily unavailable' }), { status: 502 }))
    await flushPromises()
    expect(wrapper.get('[role="alert"]').text()).toContain('Temporarily unavailable')

    await wrapper.get('[role="alert"] button').trigger('click')
    await flushPromises()
    expect(wrapper.text()).toContain('Bulbasaur')

    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(
        new Response(JSON.stringify({ ...successfulPage, items: [] }), { status: 200 }),
      ),
    )
    const empty = await mountHome('/?page=1')
    await flushPromises()
    expect(empty.wrapper.text()).toContain('No Pokémon were found')
  })

  it('loads route-driven search results and reports their count', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValue(new Response(JSON.stringify(successfulPage), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)
    const { wrapper } = await mountHome('/?query=PIKA&page=1')

    await flushPromises()
    expect(fetchMock).toHaveBeenCalledWith(
      '/api/pokemon/search?query=pika&page=1&pageSize=20',
      expect.any(Object),
    )
    expect(wrapper.text()).toContain('1 result for “pika”')
    expect(wrapper.get('input').element.value).toBe('pika')
  })

  it('renders search no-results and clears back to the normal list', async () => {
    const emptySearch = { ...successfulPage, totalCount: 0, totalPages: 0, items: [] }
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(new Response(JSON.stringify(emptySearch), { status: 200 }))
      .mockResolvedValueOnce(new Response(JSON.stringify(successfulPage), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)
    const { wrapper, router } = await mountHome('/?query=unknown&page=1')
    await flushPromises()

    expect(wrapper.text()).toContain('No Pokémon found for “unknown”')
    await wrapper.get('.empty-state button').trigger('click')
    await flushPromises()

    expect(router.currentRoute.value.query).toEqual({ page: '1' })
    expect(fetchMock).toHaveBeenLastCalledWith(
      '/api/pokemon?page=1&pageSize=20',
      expect.any(Object),
    )
  })

  it('preserves search through pagination and resets new searches to page one', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(new Response(JSON.stringify({
        ...successfulPage,
        page: 2,
        totalCount: 40,
        totalPages: 2,
      }), { status: 200 })),
    )
    const { wrapper, router } = await mountHome('/?query=pika&page=2')
    await flushPromises()

    await wrapper.get('[aria-label="Previous page"]').trigger('click')
    await flushPromises()
    expect(router.currentRoute.value.query).toEqual({ query: 'pika', page: '1' })

    wrapper.getComponent(PokemonSearch).vm.$emit('search', 'char')
    await flushPromises()
    expect(router.currentRoute.value.query).toEqual({ query: 'char', page: '1' })

    await router.push('/?query=pika&page=2')
    await flushPromises()
    expect(wrapper.get('input').element.value).toBe('pika')
  })
})

async function mountHome(path: string) {
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [
      { path: '/', component: HomeView },
      { path: '/pokemon/:nameOrId', component: { template: '<p>Details</p>' } },
    ],
  })
  await router.push(path)
  await router.isReady()
  const pinia = createPinia()
  setActivePinia(pinia)
  useFavoritesStore().initialized = true
  const wrapper = mount(HomeView, {
    global: { plugins: [router, pinia] },
  })
  return { wrapper, router }
}
