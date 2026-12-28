import { test, expect } from '../../src/fixtures/qaFixtures';
import { qaEnv } from '../../src/config/env';
import { pagedProductsSchema } from '../../src/schemas/catalog.schema';
import { cartSchema, orderDetailSchema } from '../../src/schemas/commerce.schema';
import { problemDetailsSchema } from '../../src/schemas/problemDetails.schema';
import { buildShippingAddress, uniqueEmail, uniqueIdempotencyKey } from '../../src/utils/testData';

const SAFE_BULK_SLUG = 'knipex-cobra-250';

async function getProductIdBySlug(
  request: import('@playwright/test').APIRequestContext,
  slug: string,
): Promise<string> {
  const res = await request.get(`/api/v1/products/${slug}`);
  expect(res.status()).toBe(200);
  const body = (await res.json()) as { id: string };
  return body.id;
}

test.describe('L3 Cart, Checkout, PDF, Mailpit & RBAC (parallel)', () => {
  test('completes checkout, persists PG order/outbox, returns PDF, and delivers Mailpit email', async ({
    request,
    torqApi,
    pg,
    mailpit,
  }) => {
    const email = uniqueEmail('l3-checkout');
    const session = await torqApi.registerAndGetSession(email, qaEnv.seed.password, 'Checkout Buyer');
    const headers = torqApi.authHeaders(session.accessToken);
    const productId = await getProductIdBySlug(request, SAFE_BULK_SLUG);

    const addRes = await request.post('/api/v1/cart/items', {
      headers,
      data: { productId, quantity: 1 },
    });
    expect(addRes.status()).toBe(200);
    cartSchema.parse(await addRes.json());

    const orderRes = await request.post('/api/v1/orders', {
      headers: { ...headers, 'Idempotency-Key': uniqueIdempotencyKey('l3-ok') },
      data: { shippingAddress: buildShippingAddress(), paymentMethod: 'card' },
    });
    expect(orderRes.status()).toBe(201);
    expect(orderRes.headers()['x-idempotent-replay']).toBe('false');
    const order = orderDetailSchema.parse(await orderRes.json());

    const dbOrder = await pg.getOrderById(order.id);
    expect(dbOrder?.orderNumber).toBe(order.orderNumber);
    expect(dbOrder?.userId).toBe(session.auth.user.id);
    expect(await pg.countOrderItems(order.id)).toBe(1);
    expect(await pg.countOutboxMessages('OrderConfirmed', order.orderNumber)).toBeGreaterThanOrEqual(1);

    const cartAfter = await request.get('/api/v1/cart', { headers });
    expect(cartSchema.parse(await cartAfter.json()).items).toHaveLength(0);

    const pdfRes = await request.get(order.invoiceUrl, { headers });
    expect(pdfRes.status()).toBe(200);
    expect(pdfRes.headers()['content-type']).toContain('application/pdf');
    expect((await pdfRes.body()).subarray(0, 4).toString('ascii')).toBe('%PDF');

    const mail = await mailpit.waitForMessage(email, `Order Confirmed — ${order.orderNumber}`);
    expect(mail.Subject).toContain(order.orderNumber);
  });

  test('rejects checkout without Idempotency-Key with 422', async ({ request, torqApi }) => {
    const session = await torqApi.registerAndGetSession(uniqueEmail('l3-no-key'), qaEnv.seed.password, 'No Key User');
    const headers = torqApi.authHeaders(session.accessToken);
    const productId = await getProductIdBySlug(request, SAFE_BULK_SLUG);

    await request.post('/api/v1/cart/items', { headers, data: { productId, quantity: 1 } });

    const res = await request.post('/api/v1/orders', {
      headers,
      data: { shippingAddress: buildShippingAddress(), paymentMethod: 'card' },
    });
    expect(res.status()).toBe(422);
    expect(problemDetailsSchema.parse(await res.json()).errorCode).toBe('IDEMPOTENCY_KEY_MISSING');
  });

  test('replays identical idempotency key and rejects mismatched payload', async ({
    request,
    torqApi,
  }) => {
    const session = await torqApi.registerAndGetSession(uniqueEmail('l3-idem'), qaEnv.seed.password, 'Idem User');
    const headers = torqApi.authHeaders(session.accessToken);
    const productId = await getProductIdBySlug(request, SAFE_BULK_SLUG);
    await request.post('/api/v1/cart/items', { headers, data: { productId, quantity: 1 } });

    const key = uniqueIdempotencyKey('l3-replay');
    const payload = { shippingAddress: buildShippingAddress(), paymentMethod: 'card' };

    const first = await request.post('/api/v1/orders', {
      headers: { ...headers, 'Idempotency-Key': key },
      data: payload,
    });
    expect(first.status()).toBe(201);
    const firstOrder = orderDetailSchema.parse(await first.json());

    const replay = await request.post('/api/v1/orders', {
      headers: { ...headers, 'Idempotency-Key': key },
      data: payload,
    });
    expect(replay.status()).toBe(201);
    expect(replay.headers()['x-idempotent-replay']).toBe('true');
    expect(orderDetailSchema.parse(await replay.json()).id).toBe(firstOrder.id);

    const mismatch = await request.post('/api/v1/orders', {
      headers: { ...headers, 'Idempotency-Key': key },
      data: { shippingAddress: buildShippingAddress({ city: 'Lviv' }), paymentMethod: 'card' },
    });
    expect(mismatch.status()).toBe(422);
    expect(problemDetailsSchema.parse(await mismatch.json()).errorCode).toBe('IDEMPOTENCY_PAYLOAD_MISMATCH');
  });

  test('blocks cross-user IDOR on order detail and PDF invoice with 403', async ({
    request,
    torqApi,
  }) => {
    const owner = await torqApi.registerAndGetSession(uniqueEmail('l3-owner'), qaEnv.seed.password, 'Owner User');
    const attacker = await torqApi.registerAndGetSession(uniqueEmail('l3-other'), qaEnv.seed.password, 'Other User');
    const productId = await getProductIdBySlug(request, SAFE_BULK_SLUG);

    await request.post('/api/v1/cart/items', {
      headers: torqApi.authHeaders(owner.accessToken),
      data: { productId, quantity: 1 },
    });
    const orderRes = await request.post('/api/v1/orders', {
      headers: { ...torqApi.authHeaders(owner.accessToken), 'Idempotency-Key': uniqueIdempotencyKey('l3-idor') },
      data: { shippingAddress: buildShippingAddress(), paymentMethod: 'card' },
    });
    const order = orderDetailSchema.parse(await orderRes.json());

    const orderAttempt = await request.get(`/api/v1/orders/${order.id}`, {
      headers: torqApi.authHeaders(attacker.accessToken),
    });
    expect(orderAttempt.status()).toBe(403);
    expect(problemDetailsSchema.parse(await orderAttempt.json()).errorCode).toBe('FORBIDDEN');

    const invoiceAttempt = await request.get(order.invoiceUrl, {
      headers: torqApi.authHeaders(attacker.accessToken),
    });
    expect(invoiceAttempt.status()).toBe(403);
    expect(problemDetailsSchema.parse(await invoiceAttempt.json()).errorCode).toBe('FORBIDDEN');
  });

  test('blocks customer role from admin endpoints with 403', async ({ request, torqApi }) => {
    const customer = await torqApi.registerAndGetSession(uniqueEmail('l3-cust'), qaEnv.seed.password, 'Customer');
    const catalogRes = await request.get('/api/v1/products?pageSize=1');
    pagedProductsSchema.parse(await catalogRes.json());

    const ordersRes = await request.get('/api/v1/admin/orders', {
      headers: torqApi.authHeaders(customer.accessToken),
    });
    expect(ordersRes.status()).toBe(403);

    const auditRes = await request.get('/api/v1/admin/audit-logs', {
      headers: torqApi.authHeaders(customer.accessToken),
    });
    expect(auditRes.status()).toBe(403);
  });
});
