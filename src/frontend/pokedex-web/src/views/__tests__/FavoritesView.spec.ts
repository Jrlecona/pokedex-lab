import { afterEach, describe, expect, it, vi } from 'vitest'
import { flushPromises, mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import { createMemoryHistory, createRouter } from 'vue-router'
import FavoritesView from '@/views/FavoritesView.vue'
import { useFavoritesStore } from '@/stores/favoritesStore'

const favorite = {
  pokemonId: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: 'https://images.test/25.png',
  createdAtUtc: '2026-07-23T18:00:00Z',
}

describe('FavoritesView', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('renders loading, empty, success count, and favorite snapshots', async () => {
    const { wrapper, store } = await mountFavorites()
    store.isLoading = true
    await wrapper.vm.$nextTick()
    expect(wrapper.get('[role="status"]').text()).toContain('Loading favorite Pokémon')

    store.isLoading = false
    store.initialized = true
    await wrapper.vm.$nextTick()
    expect(wrapper.text()).toContain('You have not added any favorite Pokémon yet.')
    expect(wrapper.get('a').attributes('href')).toBe('/')

    store.favorites = [favorite]
    await wrapper.vm.$nextTick()
    expect(wrapper.text()).toContain('1 favorite')
    expect(wrapper.text()).toContain('Pikachu')
  })

  it('renders initial-load errors with retry', async () => {
    const { wrapper, store } = await mountFavorites()
    store.error = 'Favorites are temporarily unavailable.'
    await wrapper.vm.$nextTick()

    expect(wrapper.get('[role="alert"]').text()).toContain('Favorites are temporarily unavailable.')
    expect(wrapper.get('button').text()).toContain('Try again')
  })

  it('removes a favorite from the persisted grid', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, { status: 204 })))
    const { wrapper, store } = await mountFavorites()
    store.initialized = true
    store.favorites = [favorite]
    await wrapper.vm.$nextTick()

    await wrapper.get('[aria-label="Remove Pikachu from favorites"]').trigger('click')
    await flushPromises()

    expect(store.favorites).toEqual([])
    expect(wrapper.text()).toContain('You have not added any favorite Pokémon yet.')
  })
})

async function mountFavorites() {
  const pinia = createPinia()
  setActivePinia(pinia)
  const store = useFavoritesStore()
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [
      { path: '/', component: { template: '<p>Home</p>' } },
      { path: '/favorites', component: FavoritesView },
      { path: '/pokemon/:nameOrId', component: { template: '<p>Details</p>' } },
    ],
  })
  await router.push('/favorites')
  await router.isReady()
  const wrapper = mount(FavoritesView, { global: { plugins: [pinia, router] } })
  return { wrapper, store }
}
