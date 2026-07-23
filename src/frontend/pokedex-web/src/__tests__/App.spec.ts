// oxlint-disable vitest/require-mock-type-parameters
import { afterEach, describe, expect, it, vi } from 'vitest'
import { flushPromises, mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import { createMemoryHistory, createRouter } from 'vue-router'
import App from '@/App.vue'
import { useFavoritesStore } from '@/stores/favoritesStore'

describe('App', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('renders favorites navigation and initializes persisted state once', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValue(new Response(JSON.stringify([]), { status: 200 }))
    vi.stubGlobal('fetch', fetchMock)
    const pinia = createPinia()
    setActivePinia(pinia)
    const router = createRouter({
      history: createMemoryHistory(),
      routes: [
        { path: '/', component: { template: '<p>Home</p>' } },
        { path: '/favorites', component: { template: '<p>Favorites</p>' } },
      ],
    })
    await router.push('/')
    await router.isReady()

    const wrapper = mount(App, { global: { plugins: [pinia, router] } })
    await flushPromises()

    expect(wrapper.get('a[href="/favorites"]').text()).toContain('Favorites')
    expect(useFavoritesStore().initialized).toBe(true)
    expect(fetchMock).toHaveBeenCalledTimes(1)
  })
})
