import { test, expect } from '@playwright/test';
import { qaEnv } from '../../src/config/env';

test.describe('L6 Storefront XSS & CSP Security', () => {
  test('escapes reflected XSS search payload on /catalog without script execution', async ({
    page,
  }) => {
    let dialogTriggered = false;
    page.on('dialog', async (dialog) => {
      dialogTriggered = true;
      await dialog.dismiss();
    });

    const payload = '<script>window.__torqXss=true;alert(1)</script>';
    await page.goto(`${qaEnv.webBaseUrl}/catalog?q=${encodeURIComponent(payload)}`);

    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    const xssFlag = await page.evaluate(() => (window as { __torqXss?: boolean }).__torqXss ?? false);
    expect(xssFlag).toBe(false);
    expect(dialogTriggered).toBe(false);
  });

  test('serves raw JSON-LD with escaped angle brackets on product page', async ({ request }) => {
    const response = await request.get(`${qaEnv.webBaseUrl}/products/${qaEnv.seed.bulkSlug}`, {
      headers: { Accept: 'text/html' },
    });
    expect(response.status()).toBe(200);
    const html = await response.text();
    const match = html.match(/<script type="application\/ld\+json">([\s\S]*?)<\/script>/);
    expect(match?.[1]).toBeTruthy();
    expect(match?.[1]).not.toContain('</script');
  });
});
