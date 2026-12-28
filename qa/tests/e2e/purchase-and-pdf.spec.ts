import { request as playwrightRequest } from '@playwright/test';
import { TorqApiClient } from '../../src/api/torqApi';
import { qaEnv } from '../../src/config/env';
import { expect, test } from '../../src/fixtures/qaFixtures';
import { CheckoutPage } from '../../src/pages/CheckoutPage';
import { LoginPage } from '../../src/pages/LoginPage';
import { OrderDetailPage } from '../../src/pages/OrderDetailPage';
import { ProductPage } from '../../src/pages/ProductPage';
import { catalogFacetListSchema, productDetailSchema } from '../../src/schemas/catalog.schema';
import { extractPdfText } from '../../src/utils/pdf';
import { uniqueEmail } from '../../src/utils/testData';

const SHIPPING_SAMPLE = {
  recipientName: 'Олена Коваленко',
  phone: '+380671234567',
  city: 'Київ',
  streetAddress: 'вул. Хрещатик, 22, кв. 5',
  postalCode: '01001',
};

test.describe('L4 — Hybrid E2E purchase, PDF invoice, and live cache update', () => {
  test('registers via API, purchases via UI, and verifies downloaded PDF invoice text', async ({
    page,
  }) => {
    const apiContext = await playwrightRequest.newContext({ baseURL: qaEnv.apiBaseUrl });
    const api = new TorqApiClient(apiContext);
    try {
      const email = uniqueEmail('e2e-buyer');
      await api.registerAndGetSession(email, qaEnv.seed.password, 'E2E Buyer');

      const loginPage = new LoginPage(page);
      await loginPage.goto(`/products/${qaEnv.seed.bulkSlug}`);
      await loginPage.login(email, qaEnv.seed.password);

      const productPage = new ProductPage(page);
      await expect(productPage.heading).toBeVisible();
      await productPage.addToCart();
      await expect(productPage.cartSuccessStatus).toBeVisible();

      const checkoutPage = new CheckoutPage(page);
      await checkoutPage.goto();
      await checkoutPage.fillShippingAddress(SHIPPING_SAMPLE);
      await checkoutPage.submit();

      await expect(checkoutPage.confirmationHeading).toBeVisible();
      const orderNumberMatch = await page.getByText(/TORQ-\d{4}-[A-Z0-9]+/).first().textContent();
      const orderNumber = orderNumberMatch?.trim() ?? '';
      expect(orderNumber).toMatch(/^TORQ-\d{4}-[A-Z0-9]+$/);

      await checkoutPage.myOrdersLink.click();
      await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
      await page.getByRole('link', { name: new RegExp(orderNumber) }).click();

      const orderDetailPage = new OrderDetailPage(page);
      await expect(orderDetailPage.orderHeading).toContainText(orderNumber);

      const pdfBuffer = await orderDetailPage.downloadInvoiceBuffer();
      expect(pdfBuffer.subarray(0, 4).toString('ascii')).toBe('%PDF');

      const pdfText = await extractPdfText(pdfBuffer);
      expect(pdfText).toContain('TORQ');
      expect(pdfText).toContain(orderNumber);
    } finally {
      await apiContext.dispose();
    }
  });

  test('reflects Admin API price update live on the Storefront via Redis invalidation', async ({
    page,
  }) => {
    const apiContext = await playwrightRequest.newContext({ baseURL: qaEnv.apiBaseUrl });
    const api = new TorqApiClient(apiContext);
    try {
      const admin = await api.loginAndGetSession(qaEnv.seed.adminEmail, qaEnv.seed.password);
      const productRes = await apiContext.get(`/api/v1/products/${qaEnv.seed.bulkSlug}`);
      expect(productRes.status()).toBe(200);
      const original = productDetailSchema.parse(await productRes.json());
      const categories = catalogFacetListSchema.parse(
        await (await apiContext.get('/api/v1/categories')).json(),
      );
      const brands = catalogFacetListSchema.parse(
        await (await apiContext.get('/api/v1/brands')).json(),
      );
      const categoryId = categories.find((c) => c.slug === original.categorySlug)?.id ?? categories[0]!.id;
      const brandId = brands.find((b) => b.slug === original.brandSlug)?.id ?? brands[0]!.id;
      const updatedPrice = original.price + 125;

      const buildPayload = (price: number, expectedVersion: number) => ({
        expectedVersion,
        name: original.name,
        shortDescription: original.shortDescription,
        description: original.description,
        price,
        stockQuantity: original.stockQuantity,
        categoryId,
        brandId,
        imageUrl: original.imageUrl,
        imageAlt: original.imageAlt,
        isActive: true,
      });

      const updateRes = await apiContext.put(`/api/v1/admin/products/${original.id}`, {
        headers: api.authHeaders(admin.accessToken),
        data: buildPayload(updatedPrice, original.version),
      });
      expect(updateRes.status()).toBe(200);
      const updated = productDetailSchema.parse(await updateRes.json());

      try {
        await page.goto(`/products/${qaEnv.seed.bulkSlug}`);
        const expectedFragment = updatedPrice.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ' ');
        await expect(
          page.getByText(new RegExp(expectedFragment.replace(/\s+/g, '\\s+'))),
        ).toBeVisible();
      } finally {
        await apiContext.put(`/api/v1/admin/products/${original.id}`, {
          headers: api.authHeaders(admin.accessToken),
          data: buildPayload(original.price, updated.version),
        });
      }
    } finally {
      await apiContext.dispose();
    }
  });
});
