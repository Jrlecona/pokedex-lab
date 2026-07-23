import { afterEach, describe, expect, it, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import PokemonSearch from '@/components/pokemon/PokemonSearch.vue'

describe('PokemonSearch', () => {
  afterEach(() => {
    vi.useRealTimers()
  })

  it('renders a visible label and initial route query', () => {
    const wrapper = mount(PokemonSearch, { props: { modelValue: 'pika' } })

    expect(wrapper.get('label').text()).toBe('Search by name or Pokédex number')
    expect((wrapper.get('input[type="search"]').element as HTMLInputElement).value).toBe('pika')
    expect(wrapper.get('[aria-label="Clear Pokémon search"]').attributes('type')).toBe('button')
  })

  it('emits a normalized search after debounce', async () => {
    vi.useFakeTimers()
    const wrapper = mount(PokemonSearch, { props: { modelValue: '' } })

    await wrapper.get('input').setValue('  PIKA  ')
    expect(wrapper.emitted('search')).toBeUndefined()
    vi.advanceTimersByTime(300)

    expect(wrapper.emitted('search')).toEqual([['pika']])
  })

  it('submits on Enter without a duplicate and clears accessibly', async () => {
    vi.useFakeTimers()
    const wrapper = mount(PokemonSearch, { props: { modelValue: '' } })

    await wrapper.get('input').setValue('Pikachu')
    await wrapper.get('form').trigger('submit')
    vi.runAllTimers()
    expect(wrapper.emitted('search')).toEqual([['pikachu']])

    await wrapper.get('[aria-label="Clear Pokémon search"]').trigger('click')
    expect(wrapper.emitted('search')).toEqual([['pikachu'], ['']])
  })

  it('synchronizes external route-query changes without emitting', async () => {
    vi.useFakeTimers()
    const wrapper = mount(PokemonSearch, { props: { modelValue: 'pika' } })

    await wrapper.setProps({ modelValue: 'char' })
    vi.runAllTimers()

    expect(wrapper.get('input').element.value).toBe('char')
    expect(wrapper.emitted('search')).toBeUndefined()
  })
})
