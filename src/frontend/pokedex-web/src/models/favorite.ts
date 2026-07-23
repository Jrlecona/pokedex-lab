export interface FavoritePokemon {
  pokemonId: number
  name: string
  displayName: string
  imageUrl: string
  createdAtUtc: string
}

export interface AddFavoritePokemonRequest {
  pokemonId: number
  name: string
  displayName: string
  imageUrl: string
}

export interface FavoriteCandidate {
  id: number
  name: string
  displayName: string
  imageUrl: string
}
