import { getJson } from '@/api/httpClient'
import type { PaginatedResponse } from '@/models/pagination'
import type { PokemonListItem } from '@/models/pokemon'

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
