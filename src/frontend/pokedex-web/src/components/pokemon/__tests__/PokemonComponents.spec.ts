import { describe, expect, it } from 'vitest'
import { mount, RouterLinkStub } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import PokemonAbilities from '@/components/pokemon/PokemonAbilities.vue'
import PokemonCard from '@/components/pokemon/PokemonCard.vue'
import PokemonGrid from '@/components/pokemon/PokemonGrid.vue'
import PokemonStats from '@/components/pokemon/PokemonStats.vue'
import PokemonTypeBadge from '@/components/pokemon/PokemonTypeBadge.vue'
import { useFavoritesStore } from '@/stores/favoritesStore'

const pokemon = {
  id: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: 'https://images.test/25.png',
}

describe('PokemonCard', () => {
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

    await image.trigger('error')
    expect(image.attributes('src')).toContain('data:image/svg+xml')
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

describe('Pokemon detail components', () => {
  it('renders readable types and hidden abilities', () => {
    expect(mount(PokemonTypeBadge, { props: { name: 'flying' } }).text()).toBe('Flying')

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
