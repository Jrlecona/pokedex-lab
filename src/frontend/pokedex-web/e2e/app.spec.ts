import { expect, test } from '@playwright/test'

test.beforeEach(async ({ page }) => {
  await mockFavorites(page)
})

const bulbasaur = {
  id: 1,
  name: 'bulbasaur',
  displayName: 'Bulbasaur',
  imageUrl: 'data:image/svg+xml,%3Csvg xmlns="http://www.w3.org/2000/svg"/%3E',
}

const ivysaur = {
  id: 2,
  name: 'ivysaur',
  displayName: 'Ivysaur',
  imageUrl: 'data:image/svg+xml,%3Csvg xmlns="http://www.w3.org/2000/svg"/%3E',
}

const pikachu = {
  id: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: 'data:image/svg+xml,%3Csvg xmlns="http://www.w3.org/2000/svg"/%3E',
}

const pikachuDetails = {
  id: 25,
  name: 'pikachu',
  displayName: 'Pikachu',
  imageUrl: 'data:image/svg+xml,%3Csvg xmlns="http://www.w3.org/2000/svg"/%3E',
  height: { decimetres: 4, metres: 0.4 },
  weight: { hectograms: 60, kilograms: 6 },
  types: [{ name: 'electric', slot: 1 }],
  abilities: [
    { name: 'static', displayName: 'Static', isHidden: false },
    { name: 'lightning-rod', displayName: 'Lightning Rod', isHidden: true },
  ],
  stats: {
    hp: 35,
    attack: 55,
    defense: 40,
    specialAttack: 50,
    specialDefense: 50,
    speed: 90,
  },
}

async function mockList(page: import('@playwright/test').Page) {
  await page.route('**/api/pokemon?**', async (route) => {
    const requestedPage = new URL(route.request().url()).searchParams.get('page')
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        page: requestedPage === '2' ? 2 : 1,
        pageSize: 20,
        totalCount: 40,
        totalPages: 2,
        items: [requestedPage === '2' ? ivysaur : bulbasaur],
      }),
    })
  })
}

async function mockFavorites(
  page: import('@playwright/test').Page,
  initialFavorites: typeof favoriteFixture[] = [],
) {
  const favorites = [...initialFavorites]
  const handleFavorites = async (route: import('@playwright/test').Route) => {
    const request = route.request()
    const url = new URL(request.url())
    const id = Number(url.pathname.split('/').at(-1))

    if (request.method() === 'POST') {
      const body = request.postDataJSON() as {
        pokemonId: number
        name: string
        displayName: string
        imageUrl: string
      }
      const existing = favorites.find((favorite) => favorite.pokemonId === body.pokemonId)
      const saved = existing ?? {
        ...body,
        createdAtUtc: '2026-07-23T18:00:00Z',
      }
      if (!existing) favorites.unshift(saved)
      await route.fulfill({
        status: existing ? 200 : 201,
        contentType: 'application/json',
        body: JSON.stringify(saved),
      })
      return
    }

    if (request.method() === 'DELETE') {
      const index = favorites.findIndex((favorite) => favorite.pokemonId === id)
      if (index >= 0) favorites.splice(index, 1)
      await route.fulfill({ status: 204 })
      return
    }

    const favorite = Number.isFinite(id)
      ? favorites.find((candidate) => candidate.pokemonId === id)
      : undefined
    await route.fulfill({
      status: favorite === undefined && Number.isFinite(id) ? 404 : 200,
      contentType: 'application/json',
      body: JSON.stringify(Number.isFinite(id) ? favorite : favorites),
    })
  }
  await page.route('**/api/favorites', handleFavorites)
  await page.route('**/api/favorites/*', handleFavorites)
  return favorites
}

const favoriteFixture = {
  pokemonId: 1,
  name: 'bulbasaur',
  displayName: 'Bulbasaur',
  imageUrl: bulbasaur.imageUrl,
  createdAtUtc: '2026-07-23T17:00:00Z',
}

test('browses paginated Pokémon and preserves browser history', async ({ page }) => {
  await mockList(page)
  await page.goto('/')

  await expect(page.getByRole('heading', { name: 'Pokedex Lab' })).toBeVisible()
  await expect(page.getByRole('heading', { name: 'Bulbasaur' })).toBeVisible()
  await expect(page.getByText('#001')).toBeVisible()
  await expect(page.getByAltText('Bulbasaur official artwork')).toBeVisible()

  await page.getByRole('button', { name: 'Next page' }).click()
  await expect(page).toHaveURL('/?page=2')
  await expect(page.getByRole('heading', { name: 'Ivysaur' })).toBeVisible()

  await page.goBack()
  await expect(page).toHaveURL('/?page=1')
  await expect(page.getByRole('heading', { name: 'Bulbasaur' })).toBeVisible()
})

test('recovers from an API error and keeps unknown-route behavior', async ({ page }) => {
  let requestCount = 0
  await page.route('**/api/pokemon?**', async (route) => {
    requestCount++
    if (requestCount === 1) {
      await route.fulfill({
        status: 502,
        contentType: 'application/problem+json',
        body: JSON.stringify({ title: 'The Pokémon service is unavailable.', status: 502 }),
      })
      return
    }

    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        page: 1,
        pageSize: 20,
        totalCount: 1,
        totalPages: 1,
        items: [bulbasaur],
      }),
    })
  })

  await page.goto('/')
  await expect(page.getByRole('alert')).toContainText('The Pokémon service is unavailable.')
  await page.getByRole('button', { name: 'Try again' }).click()
  await expect(page.getByRole('heading', { name: 'Bulbasaur' })).toBeVisible()

  await page.goto('/route-that-does-not-exist')
  await expect(page.getByRole('heading', { name: 'Page not found' })).toBeVisible()
  await page.getByRole('link', { name: 'Return to Home' }).click()
  await expect(page).toHaveURL('/?page=1')
})

test('navigates from the list to complete Pokémon details and back', async ({ page }) => {
  await mockList(page)
  await page.route('**/api/pokemon/bulbasaur', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        ...pikachuDetails,
        id: 1,
        name: 'bulbasaur',
        displayName: 'Bulbasaur',
        imageUrl: bulbasaur.imageUrl,
        height: { decimetres: 7, metres: 0.7 },
        weight: { hectograms: 69, kilograms: 6.9 },
        types: [
          { name: 'grass', slot: 1 },
          { name: 'poison', slot: 2 },
        ],
        abilities: [{ name: 'overgrow', displayName: 'Overgrow', isHidden: false }],
      }),
    })
  })

  await page.goto('/')
  await page.getByRole('link', { name: /Bulbasaur/ }).click()

  await expect(page).toHaveURL('/pokemon/bulbasaur')
  await expect(page.getByRole('heading', { name: 'Bulbasaur', level: 1 })).toBeVisible()
  await expect(page.getByAltText('Bulbasaur official artwork')).toBeVisible()
  await expect(page.getByText('#001')).toBeVisible()
  await expect(page.getByText('Grass')).toBeVisible()
  await expect(page.getByText('Poison')).toBeVisible()
  await expect(page.getByTitle('Grass type')).toBeVisible()
  await expect(page.getByTitle('Poison type')).toBeVisible()
  await expect(page.locator('[data-type="grass"] svg')).toHaveAttribute('aria-hidden', 'true')
  await expect(page.getByText('0.7 m')).toBeVisible()
  await expect(page.getByText('6.9 kg')).toBeVisible()
  await expect(page.getByRole('heading', { name: 'Abilities' })).toBeVisible()
  await expect(page.getByRole('heading', { name: 'Base stats' })).toBeVisible()
  await expect(page.getByLabel('HP: 35')).toBeVisible()

  await page.goBack()
  await expect(page).toHaveURL('/?page=1')
  await expect(page.getByRole('heading', { name: 'Bulbasaur' })).toBeVisible()
})

test('supports direct details, refresh, not found, retry, and route changes', async ({ page }) => {
  let pikachuFailures = 0
  await page.route('**/api/pokemon/*', async (route) => {
    const identifier = decodeURIComponent(new URL(route.request().url()).pathname.split('/').at(-1)!)
    if (identifier === 'missing') {
      await route.fulfill({
        status: 404,
        contentType: 'application/problem+json',
        body: JSON.stringify({ title: 'Pokémon not found.', status: 404 }),
      })
      return
    }

    if (identifier === 'retry' && pikachuFailures++ === 0) {
      await route.fulfill({
        status: 502,
        contentType: 'application/problem+json',
        body: JSON.stringify({ title: 'The Pokémon service is unavailable.', status: 502 }),
      })
      return
    }

    const isBulbasaur = identifier === 'bulbasaur'
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify(
        isBulbasaur
          ? { ...pikachuDetails, id: 1, name: 'bulbasaur', displayName: 'Bulbasaur' }
          : pikachuDetails,
      ),
    })
  })

  await page.goto('/pokemon/pikachu')
  await expect(page.getByRole('heading', { name: 'Pikachu', level: 1 })).toBeVisible()
  await page.reload()
  await expect(page.getByRole('heading', { name: 'Pikachu', level: 1 })).toBeVisible()

  await page.goto('/pokemon/missing')
  await expect(page.getByRole('heading', { name: 'Pokémon not found' })).toBeVisible()
  await expect(page.getByText(/missing/)).toBeVisible()

  await page.goto('/pokemon/retry')
  await expect(page.getByRole('alert')).toContainText('The Pokémon service is unavailable.')
  await page.getByRole('button', { name: 'Try again' }).click()
  await expect(page.getByRole('heading', { name: 'Pikachu', level: 1 })).toBeVisible()

  await page.goto('/pokemon/pikachu')
  await page.goto('/pokemon/bulbasaur')
  await expect(page.getByRole('heading', { name: 'Bulbasaur', level: 1 })).toBeVisible()
})

test('searches after a debounce and preserves search pagination and history', async ({ page }) => {
  const requestedQueries: string[] = []
  await mockList(page)
  await page.route('**/api/pokemon/search?**', async (route) => {
    const searchParams = new URL(route.request().url()).searchParams
    requestedQueries.push(searchParams.get('query') ?? '')
    const requestedPage = Number(searchParams.get('page'))
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        page: requestedPage,
        pageSize: 20,
        totalCount: 21,
        totalPages: 2,
        items: [requestedPage === 2 ? ivysaur : pikachu],
      }),
    })
  })

  await page.goto('/')
  const search = page.getByRole('searchbox', { name: 'Search by name or Pokédex number' })
  await search.fill('pi')
  await search.fill('  PIKA  ')

  await expect(page).toHaveURL(/page=1&query=pika/)
  await expect(page.getByRole('heading', { name: 'Pikachu' })).toBeVisible()
  expect(requestedQueries).toEqual(['pika'])
  await expect(page.getByRole('status')).toContainText('21 results for “pika”')

  await page.getByRole('button', { name: 'Next page' }).click()
  await expect(page).toHaveURL(/page=2&query=pika/)
  await expect(page.getByRole('heading', { name: 'Ivysaur' })).toBeVisible()

  await page.goBack()
  await expect(page).toHaveURL(/page=1&query=pika/)
  await expect(page.getByRole('heading', { name: 'Pikachu' })).toBeVisible()
  await page.reload()
  await expect(search).toHaveValue('pika')
  await expect(page.getByRole('heading', { name: 'Pikachu' })).toBeVisible()
})

test('supports numeric search, no results, and clearing back to the list', async ({ page }) => {
  await mockList(page)
  await page.route('**/api/pokemon/search?**', async (route) => {
    const query = new URL(route.request().url()).searchParams.get('query')
    const hasResult = query === '25'
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        page: 1,
        pageSize: 20,
        totalCount: hasResult ? 1 : 0,
        totalPages: hasResult ? 1 : 0,
        items: hasResult ? [pikachu] : [],
      }),
    })
  })

  await page.goto('/')
  const search = page.getByRole('searchbox', { name: 'Search by name or Pokédex number' })
  await search.fill('25')
  await search.press('Enter')
  await expect(page.getByRole('heading', { name: 'Pikachu' })).toBeVisible()

  await search.fill('missing')
  await search.press('Enter')
  await expect(page.getByText('No Pokémon found for “missing”.')).toBeVisible()
  await page.getByRole('button', { name: 'Clear search' }).click()
  await expect(page).toHaveURL('/?page=1')
  await expect(page.getByRole('heading', { name: 'Bulbasaur' })).toBeVisible()
})

test('retries failed searches and opens details from search results', async ({ page }) => {
  let searchRequests = 0
  await page.route('**/api/pokemon/search?**', async (route) => {
    searchRequests++
    if (searchRequests === 1) {
      await route.fulfill({
        status: 502,
        contentType: 'application/problem+json',
        body: JSON.stringify({ title: 'The Pokémon service is unavailable.', status: 502 }),
      })
      return
    }

    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        page: 1,
        pageSize: 20,
        totalCount: 1,
        totalPages: 1,
        items: [pikachu],
      }),
    })
  })
  await page.route('**/api/pokemon/pikachu', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify(pikachuDetails),
    })
  })

  await page.goto('/?page=1&query=pika')
  await expect(page.getByRole('alert')).toContainText('The Pokémon service is unavailable.')
  await page.getByRole('button', { name: 'Try again' }).click()
  await expect(page.getByRole('heading', { name: 'Pikachu' })).toBeVisible()

  await page.getByRole('link', { name: /Pikachu/ }).click()
  await expect(page).toHaveURL('/pokemon/pikachu')
  await expect(page.getByRole('heading', { name: 'Pikachu', level: 1 })).toBeVisible()
})

test('adds from a card without navigation and synchronizes with details removal', async ({
  page,
}) => {
  await mockList(page)
  await page.route('**/api/pokemon/bulbasaur', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        ...pikachuDetails,
        id: 1,
        name: 'bulbasaur',
        displayName: 'Bulbasaur',
        imageUrl: bulbasaur.imageUrl,
      }),
    })
  })

  await page.goto('/')
  const addBulbasaur = page.getByRole('button', { name: 'Add Bulbasaur to favorites' })
  await expect(addBulbasaur).toHaveAttribute('aria-pressed', 'false')
  await addBulbasaur.click()
  await expect(page).toHaveURL('/?page=1')
  const removeBulbasaur = page.getByRole('button', {
    name: 'Remove Bulbasaur from favorites',
  })
  await expect(removeBulbasaur).toBeVisible()
  await expect(removeBulbasaur).toHaveAttribute('aria-pressed', 'true')

  await page.getByRole('link', { name: /Bulbasaur/ }).click()
  await expect(page).toHaveURL('/pokemon/bulbasaur')
  await expect(
    page.getByRole('button', { name: 'Remove Bulbasaur from favorites' }),
  ).toBeVisible()
  await page.getByRole('button', { name: 'Remove Bulbasaur from favorites' }).click()
  await expect(page.getByRole('button', { name: 'Add Bulbasaur to favorites' })).toBeVisible()
})

test('loads persisted favorites, adds from search, refreshes, and removes from favorites', async ({
  page,
}) => {
  await page.unroute('**/api/favorites')
  await page.unroute('**/api/favorites/*')
  await mockFavorites(page, [favoriteFixture])
  await mockList(page)
  await page.route('**/api/pokemon/search?**', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify({
        page: 1,
        pageSize: 20,
        totalCount: 1,
        totalPages: 1,
        items: [pikachu],
      }),
    })
  })

  await page.goto('/?page=1&query=pika')
  await page.getByRole('button', { name: 'Add Pikachu to favorites' }).click()
  await expect(page).toHaveURL('/?page=1&query=pika')
  await expect(
    page.getByRole('button', { name: 'Remove Pikachu from favorites' }),
  ).toHaveAttribute('aria-pressed', 'true')
  await page.getByRole('link', { name: /Favorites/ }).click()
  await expect(page.getByRole('heading', { name: 'Favorite Pokémon' })).toBeVisible()
  await expect(page.getByText('2 favorites')).toBeVisible()
  await expect(page.getByRole('heading', { name: 'Bulbasaur' })).toBeVisible()
  await expect(page.getByRole('heading', { name: 'Pikachu' })).toBeVisible()
  await expect(
    page.getByRole('button', { name: 'Remove Pikachu from favorites' }),
  ).toHaveAttribute('aria-pressed', 'true')

  await page.reload()
  await expect(page.getByText('2 favorites')).toBeVisible()
  await page.getByRole('button', { name: 'Remove Pikachu from favorites' }).click()
  await expect(page.getByText('1 favorite')).toBeVisible()
  await expect(page.getByRole('heading', { name: 'Pikachu' })).toBeHidden()
})

/* eslint-disable playwright/no-conditional-in-test -- route branching models deterministic API states */
test('recovers favorites loading and preserves confirmed state after write failures', async ({
  page,
}) => {
  await page.unroute('**/api/favorites')
  await page.unroute('**/api/favorites/*')
  await mockList(page)
  let getAttempts = 0
  let postAttempts = 0
  const handleFavoriteFailure = async (route: import('@playwright/test').Route) => {
    const method = route.request().method()
    if (method === 'GET' && getAttempts++ === 0) {
      await route.fulfill({
        status: 500,
        contentType: 'application/problem+json',
        body: JSON.stringify({ title: 'Favorites unavailable.' }),
      })
      return
    }
    if (method === 'POST' && postAttempts++ === 0) {
      await route.fulfill({
        status: 500,
        contentType: 'application/problem+json',
        body: JSON.stringify({ title: 'Write failed.' }),
      })
      return
    }
    if (method === 'DELETE') {
      await route.fulfill({
        status: 500,
        contentType: 'application/problem+json',
        body: JSON.stringify({ title: 'Delete failed.' }),
      })
      return
    }

    await route.fulfill({
      status: method === 'POST' ? 201 : 200,
      contentType: 'application/json',
      body: JSON.stringify(
        method === 'POST'
          ? { ...favoriteFixture, pokemonId: 1 }
          : [],
      ),
    })
  }
  await page.route('**/api/favorites', handleFavoriteFailure)
  await page.route('**/api/favorites/*', handleFavoriteFailure)

  await page.goto('/')
  await expect(page.getByRole('heading', { name: 'Bulbasaur' })).toBeVisible()
  await page.getByRole('button', { name: 'Retry favorites' }).click()
  await expect(page.getByRole('button', { name: 'Add Bulbasaur to favorites' })).toBeVisible()

  await page.getByRole('button', { name: 'Add Bulbasaur to favorites' }).click()
  await expect(page.getByRole('alert')).toContainText('Unable to update')
  await expect(page.getByRole('button', { name: 'Add Bulbasaur to favorites' })).toHaveAttribute(
    'aria-pressed',
    'false',
  )

  await page.getByRole('button', { name: 'Add Bulbasaur to favorites' }).click()
  await expect(
    page.getByRole('button', { name: 'Remove Bulbasaur from favorites' }),
  ).toBeVisible()
  await page.getByRole('button', { name: 'Remove Bulbasaur from favorites' }).click()
  await expect(page.getByRole('alert')).toContainText('Unable to update')
  await expect(
    page.getByRole('button', { name: 'Remove Bulbasaur from favorites' }),
  ).toHaveAttribute('aria-pressed', 'true')
})
/* eslint-enable playwright/no-conditional-in-test */
