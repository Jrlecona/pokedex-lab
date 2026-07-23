import type { ProblemDetails } from '@/models/problemDetails'

export class ApiError extends Error {
  readonly status?: number
  readonly problem?: ProblemDetails

  constructor(message: string, status?: number, problem?: ProblemDetails) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.problem = problem
  }
}

export async function getJson<T>(url: string, signal?: AbortSignal): Promise<T> {
  return requestJson<T>(url, { signal })
}

export async function requestJson<T>(
  url: string,
  options: RequestInit = {},
): Promise<T> {
  let response: Response
  const { headers, ...fetchOptions } = options

  try {
    response = await fetch(url, {
      ...fetchOptions,
      headers: {
        Accept: 'application/json',
        ...headers,
      },
    })
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') {
      throw error
    }

    throw new ApiError('Unable to reach the Pokedex API.')
  }

  if (!response.ok) {
    const problem = await readProblemDetails(response)
    throw new ApiError(
      problem?.title ?? 'The Pokedex API could not complete the request.',
      response.status,
      problem,
    )
  }

  try {
    return (await response.json()) as T
  } catch {
    throw new ApiError('The Pokedex API returned an invalid response.', response.status)
  }
}

export async function requestWithoutResponse(
  url: string,
  options: RequestInit = {},
): Promise<void> {
  let response: Response
  const { headers, ...fetchOptions } = options

  try {
    response = await fetch(url, {
      ...fetchOptions,
      headers: { Accept: 'application/json', ...headers },
    })
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') throw error
    throw new ApiError('Unable to reach the Pokedex API.')
  }

  if (!response.ok) {
    const problem = await readProblemDetails(response)
    throw new ApiError(
      problem?.title ?? 'The Pokedex API could not complete the request.',
      response.status,
      problem,
    )
  }
}

async function readProblemDetails(response: Response): Promise<ProblemDetails | undefined> {
  try {
    return (await response.json()) as ProblemDetails
  } catch {
    return undefined
  }
}
