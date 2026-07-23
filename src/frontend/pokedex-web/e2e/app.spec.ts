import { expect, test } from '@playwright/test'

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

test('browses paginated Pokémon and preserves browser history', async ({ page }) => {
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
