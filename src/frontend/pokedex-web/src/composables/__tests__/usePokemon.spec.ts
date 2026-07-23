// oxlint-disable vitest/require-mock-type-parameters
import { effectScope } from 'vue'
import { describe, expect, it, vi } from 'vitest'
import { ApiError } from '@/api/httpClient'
import { usePokemon } from '@/composables/usePokemon'
import type { PokemonDetails } from '@/models/pokemon'

const pikachu = createPokemon(25, 'pikachu', 'Pikachu')

describe('usePokemon', () => {
  it('loads details and exposes initial loading', async () => {
    const loader = vi.fn().mockResolvedValue(pikachu)
    const scope = effectScope()
    const details = scope.run(() => usePokemon(loader))!

    const loading = details.load('pikachu')
    expect(details.isLoading.value).toBe(true)
    await loading
    expect(details.pokemon.value).toEqual(pikachu)
    expect(details.error.value).toBeNull()
    scope.stop()
  })

  it('classifies not found separately from generic errors and retries', async () => {
    const loader = vi
      .fn()
      .mockRejectedValueOnce(new ApiError('Pokémon not found.', 404))
      .mockRejectedValueOnce(new ApiError('Service unavailable.', 502))
      .mockResolvedValueOnce(pikachu)
    const scope = effectScope()
    const details = scope.run(() => usePokemon(loader))!

    await details.load('missing')
    expect(details.isNotFound.value).toBe(true)

    await details.load('pikachu')
    expect(details.error.value).toBe('Service unavailable.')

    await details.retry()
    expect(details.pokemon.value).toEqual(pikachu)
    scope.stop()
  })

  it('cancels stale route loads and cleanup requests', async () => {
    let finishFirst!: (value: PokemonDetails) => void
    const first = new Promise<PokemonDetails>((resolve) => {
      finishFirst = resolve
    })
    const loader = vi
      .fn()
      .mockReturnValueOnce(first)
      .mockResolvedValueOnce(createPokemon(1, 'bulbasaur', 'Bulbasaur'))
      .mockReturnValueOnce(new Promise<PokemonDetails>(() => undefined))
    const scope = effectScope()
    const details = scope.run(() => usePokemon(loader))!

    const oldLoad = details.load('pikachu')
    await details.load('bulbasaur')
    finishFirst(pikachu)
    await oldLoad
    expect(details.pokemon.value?.name).toBe('bulbasaur')
    expect(loader.mock.calls[0]?.[1].aborted).toBe(true)

    void details.load('ivysaur')
    const cleanupSignal = loader.mock.calls[2]?.[1]
    scope.stop()
    expect(cleanupSignal.aborted).toBe(true)
  })
})

function createPokemon(id: number, name: string, displayName: string): PokemonDetails {
  return {
    id,
    name,
    displayName,
    imageUrl: `https://images.test/${id}.png`,
    height: { decimetres: 4, metres: 0.4 },
    weight: { hectograms: 60, kilograms: 6 },
    types: [{ name: 'electric', slot: 1 }],
    abilities: [{ name: 'static', displayName: 'Static', isHidden: false }],
    stats: {
      hp: 35,
      attack: 55,
      defense: 40,
      specialAttack: 50,
      specialDefense: 50,
      speed: 90,
    },
  }
}
