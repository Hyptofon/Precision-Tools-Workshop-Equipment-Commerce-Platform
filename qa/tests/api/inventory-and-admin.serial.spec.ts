import { randomUUID } from 'node:crypto';
import { test, expect } from '../../src/fixtures/qaFixtures';
import { torqCacheKeys } from '../../src/clients/redisClient';
import { qaEnv } from '../../src/config/env';
import { catalogFacetListSchema, productDetailSchema } from '../../src/schemas/catalog.schema';
import {
  adminOrderSummarySchema,
  orderDetailSchema,
  pagedAuditEventsSchema,
} from '../../src/schemas/commerce.schema';
import { problemDetailsSchema } from '../../src/schemas/problemDetails.schema';
import { buildShippingAddress, uniqueEmail, uniqueIdempotencyKey } from '../../src/utils/testData';

test.describe('L3 Admin CRUD, Stock Invariants & Redis Invalidation (serial)', () => {
  test('admin product lifecycle writes audit_events, guards concurrency, and bumps Redis version', async ({
    request,
    torqApi,
    pg,
    redis,
  }) => {
    const admin = await torqApi.loginAndGetSession(qaEnv.seed.adminEmail, qaEnv.seed.password);
    const headers = torqApi.authHeaders(admin.accessToken);
    const categories = catalogFacetListSchema.parse(await (await request.get('/api/v1/categories')).json());
    const brands = catalogFacetListSchema.parse(await (await request.get('/api/v1/brands')).json());
    const suffix = randomUUID().slice(0, 8);
    const slug = `l3-test-drill-${suffix}`;

    const versionBefore = await redis.getCatalogVersion();
    const createRes = await request.post('/api/v1/admin/products', {
      headers,
      data: {
        sku: `L3-${suffix.toUpperCase()}`,
        slug,
        name: `L3 Test Drill ${suffix}`,
        shortDescription: 'Temporary L3 verification drill.',
        description: 'Created and deactivated inside Phase 3 serial test suite.',
        price: 3499.0,
        stockQuantity: 10,
        categoryId: categories[0]!.id,
        brandId: brands[0]!.id,
        imageUrl: '/images/products/bosch-gsr-18v-50.svg',
        imageAlt: 'L3 Test Drill',
      },
    });
    expect(createRes.status()).toBe(201);
    const created = productDetailSchema.parse(await createRes.json());
    expect(await redis.getCatalogVersion()).toBeGreaterThan(versionBefore);
    expect(await pg.countAuditEvents(created.id, 'product.created')).toBe(1);

    // Warm product cache before update so invalidation is directly observable.
    await request.get(`/api/v1/products/${slug}`);
    expect(await redis.exists(torqCacheKeys.productBySlug(slug))).toBe(true);

    const updateRes = await request.put(`/api/v1/admin/products/${created.id}`, {
      headers,
      data: {
        expectedVersion: created.version,
        name: created.name,
        shortDescription: created.shortDescription,
        description: created.description,
        price: 3999.0,
        stockQuantity: 12,
        categoryId: categories[0]!.id,
        brandId: brands[0]!.id,
        imageUrl: created.imageUrl,
        imageAlt: created.imageAlt,
        isActive: true,
      },
    });
    expect(updateRes.status()).toBe(200);
    const updated = productDetailSchema.parse(await updateRes.json());
    expect(updated.version).toBe(created.version + 1);
    expect(await redis.exists(torqCacheKeys.productBySlug(slug))).toBe(false);

    const staleRes = await request.put(`/api/v1/admin/products/${created.id}`, {
      headers,
      data: {
        expectedVersion: created.version,
        name: created.name,
        shortDescription: created.shortDescription,
        description: created.description,
        price: 2999.0,
        stockQuantity: 12,
        categoryId: categories[0]!.id,
        brandId: brands[0]!.id,
        imageUrl: created.imageUrl,
        imageAlt: created.imageAlt,
        isActive: true,
      },
    });
    expect(staleRes.status()).toBe(409);
    expect(problemDetailsSchema.parse(await staleRes.json()).errorCode).toBe('CONCURRENCY_CONFLICT');

    const deleteRes = await request.delete(`/api/v1/admin/products/${created.id}`, { headers });
    expect(deleteRes.status()).toBe(204);
    expect((await pg.getProductBySlug(slug))?.is_active).toBe(false);

    const auditRes = await request.get('/api/v1/admin/audit-logs?pageSize=20', { headers });
    expect(auditRes.status()).toBe(200);
    pagedAuditEventsSchema.parse(await auditRes.json());
  });

  test('out-of-stock seeded product rejects add-to-cart with 409', async ({ request, torqApi }) => {
    const buyer = await torqApi.registerAndGetSession(uniqueEmail('l3-oos'), qaEnv.seed.password, 'OOS Buyer');
    const product = await (await request.get(`/api/v1/products/${qaEnv.seed.outOfStockSlug}`)).json() as { id: string };

    const res = await request.post('/api/v1/cart/items', {
      headers: torqApi.authHeaders(buyer.accessToken),
      data: { productId: product.id, quantity: 1 },
    });
    expect(res.status()).toBe(409);
    expect(problemDetailsSchema.parse(await res.json()).errorCode).toBe('INSUFFICIENT_STOCK');
  });

  test('stock=1 checkout invalidates Redis, blocks oversell, and admin cancel restores stock', async ({
    request,
    torqApi,
    pg,
    redis,
    mailpit,
  }) => {
    const slug = qaEnv.seed.lowStockSlug;
    const before = await pg.getProductBySlug(slug);
    expect(before?.stock_quantity).toBe(1);

    // Warm product cache before checkout.
    await request.get(`/api/v1/products/${slug}`);
    expect(await redis.exists(torqCacheKeys.productBySlug(slug))).toBe(true);
    const versionBefore = await redis.getCatalogVersion();

    const buyerEmail = uniqueEmail('l3-last');
    const buyer1 = await torqApi.registerAndGetSession(buyerEmail, qaEnv.seed.password, 'First Buyer');
    const buyer2 = await torqApi.registerAndGetSession(uniqueEmail('l3-late'), qaEnv.seed.password, 'Second Buyer');

    await request.post('/api/v1/cart/items', {
      headers: torqApi.authHeaders(buyer1.accessToken),
      data: { productId: before!.id, quantity: 1 },
    });
    await request.post('/api/v1/cart/items', {
      headers: torqApi.authHeaders(buyer2.accessToken),
      data: { productId: before!.id, quantity: 1 },
    });

    const firstOrderRes = await request.post('/api/v1/orders', {
      headers: { ...torqApi.authHeaders(buyer1.accessToken), 'Idempotency-Key': uniqueIdempotencyKey('l3-last-1') },
      data: { shippingAddress: buildShippingAddress(), paymentMethod: 'card' },
    });
    expect(firstOrderRes.status()).toBe(201);
    const firstOrder = orderDetailSchema.parse(await firstOrderRes.json());

    expect((await pg.getProductBySlug(slug))?.stock_quantity).toBe(0);
    expect(await redis.getCatalogVersion()).toBeGreaterThan(versionBefore);
    expect(await redis.exists(torqCacheKeys.productBySlug(slug))).toBe(false);

    const secondOrderRes = await request.post('/api/v1/orders', {
      headers: { ...torqApi.authHeaders(buyer2.accessToken), 'Idempotency-Key': uniqueIdempotencyKey('l3-last-2') },
      data: { shippingAddress: buildShippingAddress(), paymentMethod: 'card' },
    });
    expect(secondOrderRes.status()).toBe(409);
    expect(problemDetailsSchema.parse(await secondOrderRes.json()).errorCode).toBe('INSUFFICIENT_STOCK');
    expect((await pg.getProductBySlug(slug))?.stock_quantity).toBe(0);

    // Admin cancels the order and restores stock back to 1.
    const admin = await torqApi.loginAndGetSession(qaEnv.seed.adminEmail, qaEnv.seed.password);
    const versionBeforeCancel = await redis.getCatalogVersion();
    const cancelRes = await request.patch(`/api/v1/admin/orders/${firstOrder.id}/status`, {
      headers: torqApi.authHeaders(admin.accessToken),
      data: { status: 'cancelled' },
    });
    expect(cancelRes.status()).toBe(200);
    expect(adminOrderSummarySchema.parse(await cancelRes.json()).status).toBe('cancelled');
    expect((await pg.getProductBySlug(slug))?.stock_quantity).toBe(1);
    expect(await redis.getCatalogVersion()).toBeGreaterThan(versionBeforeCancel);

    const statusMail = await mailpit.waitForMessage(buyerEmail, `Order ${firstOrder.orderNumber} — Status: cancelled`);
    expect(statusMail.Subject).toContain('Status: cancelled');
  });
});
