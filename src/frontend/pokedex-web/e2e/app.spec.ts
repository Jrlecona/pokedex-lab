import { expect, test } from '@playwright/test'

test('loads the application shell and handles unknown routes', async ({ page }) => {
  await page.route('**/health', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'text/plain',
      body: 'Healthy',
    })
  })

  await page.goto('/')

  await expect(page.getByRole('heading', { name: 'Pokedex Lab' })).toBeVisible()
  await expect(page.getByRole('main')).toBeVisible()
  await expect(page.getByRole('status')).toHaveText('API available')

  await page.goto('/route-that-does-not-exist')

  await expect(page.getByRole('heading', { name: 'Page not found' })).toBeVisible()
  await page.getByRole('link', { name: 'Return to Home' }).click()

  await expect(page).toHaveURL('/')
  await expect(page.getByRole('heading', { name: 'Pokedex Lab' })).toBeVisible()
})
