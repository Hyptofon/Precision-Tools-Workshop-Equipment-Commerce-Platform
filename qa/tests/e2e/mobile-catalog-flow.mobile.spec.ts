import { qaEnv } from '../../src/config/env';
import { expect, test } from '../../src/fixtures/qaFixtures';

test.describe('L4 — Mobile storefront responsiveness (390×844)', () => {
  test('navigates home -> catalog -> product without horizontal overflow', async ({ page }) => {
    await page.goto('/');
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    let hasOverflow = await page.evaluate(
      () => document.documentElement.scrollWidth > document.documentElement.clientWidth,
    );
    expect(hasOverflow, 'Home page overflows horizontally on 390px viewport').toBe(false);

    await page.goto('/catalog');
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    hasOverflow = await page.evaluate(
      () => document.documentElement.scrollWidth > document.documentElement.clientWidth,
    );
    expect(hasOverflow, 'Catalog page overflows horizontally on 390px viewport').toBe(false);

    await page.goto(`/products/${qaEnv.seed.bulkSlug}`);
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    hasOverflow = await page.evaluate(
      () => document.documentElement.scrollWidth > document.documentElement.clientWidth,
    );
    expect(hasOverflow, 'Product detail overflows horizontally on 390px viewport').toBe(false);

    const ctaBox = await page.getByRole('link', { name: /увійдіть, щоб купити/i }).boundingBox();
    expect(ctaBox).not.toBeNull();
    expect(ctaBox?.height ?? 0).toBeGreaterThanOrEqual(24);
  });
});
