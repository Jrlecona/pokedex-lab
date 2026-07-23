import { getJson } from '@/api/httpClient'
import type { PaginatedResponse } from '@/models/pagination'
import type { PokemonDetails, PokemonListItem } from '@/models/pokemon'

export function getPokemonPage(
  page: number,
  pageSize: number,
  signal?: AbortSignal,
): Promise<PaginatedResponse<PokemonListItem>> {
  const query = new URLSearchParams({
    page: String(page),
    pageSize: String(pageSize),
  })

  return getJson<PaginatedResponse<PokemonListItem>>(`/api/pokemon?${query}`, signal)
}

export function getPokemonDetails(
  nameOrId: string,
  signal?: AbortSignal,
): Promise<PokemonDetails> {
  return getJson<PokemonDetails>(`/api/pokemon/${encodeURIComponent(nameOrId)}`, signal)
}
