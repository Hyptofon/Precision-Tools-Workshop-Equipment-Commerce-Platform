import type { Page } from '@playwright/test';
import { qaEnv } from '../../src/config/env';
import { expect, test } from '../../src/fixtures/qaFixtures';

async function waitForStableShell(page: Page): Promise<void> {
  await expect(page.getByRole('link', { name: 'Увійти' })).toBeVisible();
  await page.evaluate(() => document.fonts.ready);
}

test.describe('L5 — Visual regression baselines (Linux Docker)', () => {
  test('home page matches baseline', async ({ page }) => {
    await page.goto('/');
    await waitForStableShell(page);
    await expect(page).toHaveScreenshot('home.png', { fullPage: true });
  });

  test('catalog page matches baseline', async ({ page }) => {
    await page.goto('/catalog?sort=name_asc');
    await waitForStableShell(page);
    await expect(page).toHaveScreenshot('catalog.png', { fullPage: true });
  });

  test('product detail page matches baseline with dynamic stock masked', async ({ page }) => {
    await page.goto(`/products/${qaEnv.seed.bulkSlug}`);
    await waitForStableShell(page);
    await expect(page).toHaveScreenshot('product-detail.png', {
      fullPage: true,
      mask: [page.getByText(/В наявності.*\d+/).first()],
    });
  });

  test('login page matches baseline', async ({ page }) => {
    await page.goto('/login');
    await waitForStableShell(page);
    await expect(page).toHaveScreenshot('login.png', { fullPage: true });
  });
});
