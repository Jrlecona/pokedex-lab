import { describe, expect, it } from 'vitest'
import { mount } from '@vue/test-utils'
import PokemonCard from '@/components/pokemon/PokemonCard.vue'
import PokemonGrid from '@/components/pokemon/PokemonGrid.vue'

const pokemon = {
  id: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: 'https://images.test/25.png',
}

describe('PokemonCard', () => {
  it('renders accessible list information and falls back after an image failure', async () => {
    const wrapper = mount(PokemonCard, { props: { pokemon } })
    const image = wrapper.get('img')

    expect(wrapper.text()).toContain('#025')
    expect(wrapper.text()).toContain('Pikachu')
    expect(image.attributes('alt')).toBe('Pikachu official artwork')
    expect(image.attributes('loading')).toBe('lazy')

    await image.trigger('error')
    expect(image.attributes('src')).toContain('data:image/svg+xml')
  })
})

describe('PokemonGrid', () => {
  it('renders each Pokémon and accepts an empty list', () => {
    expect(mount(PokemonGrid, { props: { pokemon: [pokemon] } }).findAll('article')).toHaveLength(1)
    expect(mount(PokemonGrid, { props: { pokemon: [] } }).findAll('article')).toHaveLength(0)
  })
})
