export interface PokemonListItem {
  id: number
  name: string
  displayName: string
  imageUrl: string
}

export interface PokemonType {
  name: string
  slot: number
}

export interface PokemonAbility {
  name: string
  displayName: string
  isHidden: boolean
}

export interface PokemonStats {
  hp: number
  attack: number
  defense: number
  specialAttack: number
  specialDefense: number
  speed: number
}

export interface PokemonDetails {
  id: number
  name: string
  displayName: string
  height: {
    decimetres: number
    metres: number
  }
  weight: {
    hectograms: number
    kilograms: number
  }
  imageUrl: string
  types: PokemonType[]
  abilities: PokemonAbility[]
  stats: PokemonStats
}
