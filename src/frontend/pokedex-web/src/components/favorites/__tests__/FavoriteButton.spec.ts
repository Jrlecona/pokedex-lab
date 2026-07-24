// oxlint-disable vitest/require-mock-type-parameters
import { afterEach, describe, expect, it, vi } from 'vitest'
import { flushPromises, mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import FavoriteButton from '@/components/favorites/FavoriteButton.vue'
import { useFavoritesStore } from '@/stores/favoritesStore'

const pokemon = {
  id: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: 'https://images.test/25.png',
}
const favorite = {
  pokemonId: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: pokemon.imageUrl,
  createdAtUtc: '2026-07-23T18:00:00Z',
}

describe('FavoriteButton', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('shows accessible add and remove states', async () => {
    const { store, wrapper } = mountButton()
    expect(wrapper.get('button').attributes('aria-label')).toBe('Add Pikachu to favorites')
    expect(wrapper.get('button').attributes('aria-pressed')).toBe('false')
    expect(wrapper.text()).toContain('Favorite')

    store.favorites = [favorite]
    await wrapper.vm.$nextTick()
    expect(wrapper.get('button').attributes('aria-label')).toBe('Remove Pikachu from favorites')
    expect(wrapper.get('button').attributes('aria-pressed')).toBe('true')
    expect(wrapper.text()).toContain('Favorited')
  })

  it('adds and removes through the store and disables while pending', async () => {
    let finish!: (response: Response) => void
    const fetchMock = vi.fn().mockReturnValue(
      new Promise<Response>((resolve) => {
        finish = resolve
      }),
    )
    vi.stubGlobal('fetch', fetchMock)
    const { store, wrapper } = mountButton()

    await wrapper.get('button').trigger('click')
    expect(wrapper.get('button').attributes('disabled')).toBeDefined()
    expect(wrapper.text()).toContain('Saving')
    finish(new Response(JSON.stringify(favorite), { status: 201 }))
    await flushPromises()
    expect(store.isFavorite(25)).toBe(true)

    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, { status: 204 })))
    await wrapper.get('button').trigger('click')
    await flushPromises()
    expect(store.isFavorite(25)).toBe(false)
  })

  it('keeps state and displays an error after failure', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(
        new Response(JSON.stringify({ title: 'Failed.' }), { status: 500 }),
      ),
    )
    const { store, wrapper } = mountButton()

    await wrapper.get('button').trigger('click')
    await flushPromises()

    expect(store.isFavorite(25)).toBe(false)
    expect(wrapper.get('[role="alert"]').text()).toContain('Unable to update')
    expect(wrapper.get('button').attributes('disabled')).toBeUndefined()
  })
})

function mountButton() {
  const pinia = createPinia()
  setActivePinia(pinia)
  const store = useFavoritesStore()
  store.initialized = true
  const wrapper = mount(FavoriteButton, {
    props: { pokemon },
    global: { plugins: [pinia] },
  })
  return { store, wrapper }
}
