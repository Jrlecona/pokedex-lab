// oxlint-disable vitest/require-mock-type-parameters
import { afterEach, describe, expect, it, vi } from 'vitest'
import { flushPromises, mount } from '@vue/test-utils'
import { createMemoryHistory, createRouter } from 'vue-router'
import HomeView from '@/views/HomeView.vue'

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

    await wrapper.get('button').trigger('click')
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
})

async function mountHome(path: string) {
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [{ path: '/', component: HomeView }],
  })
  await router.push(path)
  await router.isReady()
  const wrapper = mount(HomeView, {
    global: { plugins: [router] },
  })
  return { wrapper, router }
}
