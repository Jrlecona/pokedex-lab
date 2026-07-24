import { afterEach, describe, expect, it, vi } from 'vitest'
import { flushPromises, mount, RouterLinkStub } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import { createMemoryHistory, createRouter } from 'vue-router'
import PokemonAbilities from '@/components/pokemon/PokemonAbilities.vue'
import PokemonCard from '@/components/pokemon/PokemonCard.vue'
import PokemonGrid from '@/components/pokemon/PokemonGrid.vue'
import PokemonStats from '@/components/pokemon/PokemonStats.vue'
import PokemonTypeBadge from '@/components/pokemon/PokemonTypeBadge.vue'
import {
  getPokemonTypePresentation,
  pokemonTypeDefinitions,
  pokemonTypeNames,
} from '@/models/pokemonTypes'
import { useFavoritesStore } from '@/stores/favoritesStore'

const pokemon = {
  id: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: 'https://images.test/25.png',
}

describe('PokemonCard', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('renders accessible list information and falls back after an image failure', async () => {
    const pinia = initializedPinia()
    const wrapper = mount(PokemonCard, {
      props: { pokemon },
      global: { plugins: [pinia], stubs: { RouterLink: RouterLinkStub } },
    })
    const image = wrapper.get('img')

    expect(wrapper.text()).toContain('#025')
    expect(wrapper.text()).toContain('Pikachu')
    expect(image.attributes('alt')).toBe('Pikachu official artwork')
    expect(image.attributes('loading')).toBe('lazy')
    expect(wrapper.getComponent(RouterLinkStub).props('to')).toBe('/pokemon/pikachu')
    expect(wrapper.get('.favorite-button').element.closest('a')).toBeNull()
    expect(wrapper.get('.favorite-button').attributes('aria-label')).toBe(
      'Add Pikachu to favorites',
    )
    expect(wrapper.get('.favorite-button').attributes('aria-pressed')).toBe('false')
    expect(wrapper.get('.favorite-button').classes()).toContain('favorite-button--icon')
    expect(wrapper.get('.pokemon-card__favorite')).toBeDefined()
    expect(wrapper.text()).not.toContain('Favorite')

    await image.trigger('error')
    expect(image.attributes('src')).toContain('data:image/svg+xml')
  })

  it('keeps the heart action separate from card navigation and reflects store state', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue(
        new Response(
          JSON.stringify({
            pokemonId: pokemon.id,
            name: pokemon.name,
            displayName: pokemon.displayName,
            imageUrl: pokemon.imageUrl,
            createdAtUtc: '2026-07-23T18:00:00Z',
          }),
          { status: 201 },
        ),
      ),
    )
    const router = createRouter({
      history: createMemoryHistory(),
      routes: [
        { path: '/', component: { template: '<p>Home</p>' } },
        { path: '/pokemon/:nameOrId', component: { template: '<p>Details</p>' } },
      ],
    })
    await router.push('/')
    await router.isReady()
    const pinia = initializedPinia()
    const wrapper = mount(PokemonCard, {
      props: { pokemon },
      global: { plugins: [pinia, router] },
    })

    const heart = wrapper.get('[aria-label="Add Pikachu to favorites"]')
    expect(heart.element.closest('a')).toBeNull()
    await heart.trigger('click')
    await flushPromises()

    expect(router.currentRoute.value.fullPath).toBe('/')
    expect(wrapper.get('button').attributes('aria-pressed')).toBe('true')
    expect(wrapper.get('button').attributes('aria-label')).toBe(
      'Remove Pikachu from favorites',
    )

    await wrapper.get('.pokemon-card__link').trigger('click')
    await flushPromises()
    expect(router.currentRoute.value.fullPath).toBe('/pokemon/pikachu')
  })

  it('disables a pending card heart', () => {
    const pinia = initializedPinia()
    useFavoritesStore().pendingPokemonIds = new Set([pokemon.id])
    const wrapper = mount(PokemonCard, {
      props: { pokemon },
      global: { plugins: [pinia], stubs: { RouterLink: RouterLinkStub } },
    })

    expect(wrapper.get('button').attributes('disabled')).toBeDefined()
    expect(wrapper.get('button').classes()).toContain('favorite-button--pending')
  })
})

describe('PokemonGrid', () => {
  it('renders each Pokémon and accepts an empty list', () => {
    const global = {
      plugins: [initializedPinia()],
      stubs: { RouterLink: RouterLinkStub },
    }
    expect(mount(PokemonGrid, { props: { pokemon: [pokemon] }, global }).findAll('article')).toHaveLength(1)
    expect(mount(PokemonGrid, { props: { pokemon: [] } }).findAll('article')).toHaveLength(0)
  })
})

function initializedPinia() {
  const pinia = createPinia()
  setActivePinia(pinia)
  useFavoritesStore().initialized = true
  return pinia
}

describe('PokemonTypeBadge', () => {
  it.each(pokemonTypeNames)('maps the canonical %s type to a complete presentation', (name) => {
    const presentation = getPokemonTypePresentation(name)

    expect(presentation).toMatchObject({
      name,
      displayName: pokemonTypeDefinitions[name].displayName,
      color: pokemonTypeDefinitions[name].color,
      isKnown: true,
    })
    expect(presentation.icon).not.toBe('')
  })

  it('renders an icon and visible type name in the badge variant', () => {
    const wrapper = mount(PokemonTypeBadge, {
      props: { name: 'flying', variant: 'badge' },
    })

    expect(wrapper.text()).toBe('Flying')
    expect(wrapper.attributes('title')).toBe('Flying type')
    expect(wrapper.attributes('role')).toBeUndefined()
    expect(wrapper.get('svg').attributes('aria-hidden')).toBe('true')
    expect(wrapper.get('svg').attributes('focusable')).toBe('false')
  })

  it('renders a labeled icon without visible text in the compact variant', () => {
    const wrapper = mount(PokemonTypeBadge, {
      props: { name: 'water', variant: 'icon' },
    })

    expect(wrapper.text()).toBe('')
    expect(wrapper.attributes('role')).toBe('img')
    expect(wrapper.attributes('aria-label')).toBe('Water type')
    expect(wrapper.attributes('title')).toBe('Water type')
    expect(wrapper.get('svg').attributes('aria-hidden')).toBe('true')
  })

  it('uses a safe fallback for unknown types', () => {
    const wrapper = mount(PokemonTypeBadge, {
      props: { name: 'cosmic-type' },
    })

    expect(wrapper.text()).toBe('Cosmic Type')
    expect(wrapper.attributes('data-known-type')).toBe('false')
    expect(wrapper.attributes('title')).toBe('Cosmic Type type')
    expect(wrapper.get('path').attributes('d')).not.toBe('')
  })
})

describe('Pokemon detail components', () => {
  it('renders hidden abilities', () => {
    const abilities = mount(PokemonAbilities, {
      props: {
        abilities: [
          { name: 'static', displayName: 'Static', isHidden: false },
          { name: 'lightning-rod', displayName: 'Lightning Rod', isHidden: true },
        ],
      },
    })
    expect(abilities.text()).toContain('Static')
    expect(abilities.text()).toContain('Lightning Rod (Hidden ability)')
  })

  it('renders all six accessible base stats', () => {
    const wrapper = mount(PokemonStats, {
      props: {
        stats: {
          hp: 35,
          attack: 55,
          defense: 40,
          specialAttack: 50,
          specialDefense: 50,
          speed: 90,
        },
      },
    })

    expect(wrapper.findAll('dt')).toHaveLength(6)
    expect(wrapper.get('[aria-label="HP: 35"]').text()).toBe('35')
    expect(wrapper.get('[aria-label="Special Attack: 50"]').text()).toBe('50')
    expect(wrapper.get('[aria-label="Speed: 90"]').text()).toBe('90')
  })
})
