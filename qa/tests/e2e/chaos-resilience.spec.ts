import { request as playwrightRequest, type APIRequestContext } from '@playwright/test';
import { TorqApiClient } from '../../src/api/torqApi';
import { qaEnv } from '../../src/config/env';
import { expect, test } from '../../src/fixtures/qaFixtures';
import { CheckoutPage } from '../../src/pages/CheckoutPage';
import { LoginPage } from '../../src/pages/LoginPage';
import { productDetailSchema } from '../../src/schemas/catalog.schema';
import { uniqueEmail } from '../../src/utils/testData';

const SHIPPING_SAMPLE = {
  recipientName: 'Ігор Мельник',
  phone: '+380679876543',
  city: 'Львів',
  streetAddress: 'вул. Городоцька, 10',
  postalCode: '79000',
};

async function createSeededBuyerWithCart(): Promise<{
  email: string;
  accessToken: string;
  apiContext: APIRequestContext;
  api: TorqApiClient;
}> {
  const apiContext = await playwrightRequest.newContext({ baseURL: qaEnv.apiBaseUrl });
  const api = new TorqApiClient(apiContext);
  const email = uniqueEmail('chaos-buyer');
  const auth = await api.registerAndGetSession(email, qaEnv.seed.password, 'Chaos Buyer');

  const productRes = await apiContext.get(`/api/v1/products/${qaEnv.seed.bulkSlug}`);
  expect(productRes.status()).toBe(200);
  const product = productDetailSchema.parse(await productRes.json());

  const addRes = await apiContext.post('/api/v1/cart/items', {
    headers: api.authHeaders(auth.accessToken),
    data: { productId: product.id, quantity: 1 },
  });
  expect(addRes.status()).toBe(200);

  return { email, accessToken: auth.accessToken, apiContext, api };
}

test.describe('L4 — Chaos resilience via page.route() and auth boundaries', () => {
  test('preserves cart and shows alert when payment gateway returns 502', async ({ page }) => {
    const buyer = await createSeededBuyerWithCart();
    try {
      const loginPage = new LoginPage(page);
      await loginPage.goto('/checkout');
      await loginPage.login(buyer.email, qaEnv.seed.password);

      const checkoutPage = new CheckoutPage(page);
      await expect(checkoutPage.submitButton).toBeVisible();

      await page.route('**/api/v1/orders', async (route) => {
        if (route.request().method() === 'POST') {
          await route.fulfill({
            status: 502,
            contentType: 'application/problem+json',
            body: JSON.stringify({
              type: 'https://torq.dev/errors/payment-failed',
              title: 'Payment gateway unavailable',
              status: 502,
              detail: 'Simulated gateway outage.',
              errorCode: 'PAYMENT_FAILED',
              traceId: 'qa-chaos-502',
            }),
          });
          return;
        }
        await route.continue();
      });

      await checkoutPage.fillShippingAddress(SHIPPING_SAMPLE);
      await checkoutPage.submit();

      await expect(checkoutPage.errorAlert).toBeVisible();
      await expect(checkoutPage.submitButton).toBeEnabled();

      const cartRes = await buyer.apiContext.get('/api/v1/cart', {
        headers: buyer.api.authHeaders(buyer.accessToken),
      });
      const cartBody = (await cartRes.json()) as { items: unknown[] };
      expect(cartBody.items.length).toBe(1);
    } finally {
      await buyer.apiContext.dispose();
    }
  });

  test('disables submit button during slow 3000ms checkout response to block double submit', async ({
    page,
  }) => {
    const buyer = await createSeededBuyerWithCart();
    try {
      const loginPage = new LoginPage(page);
      await loginPage.goto('/checkout');
      await loginPage.login(buyer.email, qaEnv.seed.password);

      const checkoutPage = new CheckoutPage(page);
      await expect(checkoutPage.submitButton).toBeVisible();

      await page.route('**/api/v1/orders', async (route) => {
        if (route.request().method() === 'POST') {
          await new Promise<void>((resolve) => {
            setTimeout(resolve, 3_000);
          });
        }
        await route.continue();
      });

      await checkoutPage.fillShippingAddress(SHIPPING_SAMPLE);
      await checkoutPage.submit();

      await expect(checkoutPage.submittingButton).toBeDisabled();
      await expect(checkoutPage.confirmationHeading).toBeVisible({ timeout: 15_000 });
    } finally {
      await buyer.apiContext.dispose();
    }
  });

  test('renders empty state gracefully when cart API returns zero items', async ({ page }) => {
    const buyer = await createSeededBuyerWithCart();
    try {
      await page.route('**/api/v1/cart', async (route) => {
        if (route.request().method() === 'GET') {
          await route.fulfill({
            status: 200,
            contentType: 'application/json',
            body: JSON.stringify({
              items: [],
              subtotal: 0,
              vatAmount: 0,
              shippingFee: 0,
              totalAmount: 0,
              freeShippingThreshold: 5000,
              totalQuantity: 0,
            }),
          });
          return;
        }
        await route.continue();
      });

      const loginPage = new LoginPage(page);
      await loginPage.goto('/checkout');
      await loginPage.login(buyer.email, qaEnv.seed.password);

      await expect(page.getByRole('link', { name: /каталог/i }).first()).toBeVisible();
      await expect(page.getByRole('button', { name: 'Підтвердити та оплатити' })).toHaveCount(0);
    } finally {
      await buyer.apiContext.dispose();
    }
  });

  test('blocks unauthenticated visitors from /account/orders and /admin data', async ({ page }) => {
    await page.goto('/account/orders');
    await expect(page.getByRole('link', { name: /увійти/i }).first()).toBeVisible();

    await page.goto('/admin');
    await expect(page.getByText(/доступ|увійдіть/i).first()).toBeVisible();
  });
});
