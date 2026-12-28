import { test, expect } from '../../src/fixtures/qaFixtures';
import { qaEnv } from '../../src/config/env';
import { authResponseSchema } from '../../src/schemas/auth.schema';
import { productDetailSchema } from '../../src/schemas/catalog.schema';
import { orderDetailSchema } from '../../src/schemas/commerce.schema';
import { problemDetailsSchema } from '../../src/schemas/problemDetails.schema';
import {
  buildShippingAddress,
  uniqueClientIp,
  uniqueEmail,
  uniqueIdempotencyKey,
} from '../../src/utils/testData';

const STACK_TRACE_PATTERNS = [
  /System\.\w+Exception/i,
  /\bat Torq\./,
  /Npgsql/i,
  /StackTrace/i,
  /SELECT\s+.*\s+FROM\s+/i,
  /PostgresException/i,
];

function expectNoInternalLeakage(rawBody: string): void {
  for (const pattern of STACK_TRACE_PATTERNS) {
    expect(rawBody, `Response leaked internal detail matching ${pattern}`).not.toMatch(pattern);
  }
}

function toBase64Url(input: string): string {
  return Buffer.from(input, 'utf8').toString('base64url');
}

function buildUnsignedNoneJwt(sub: string, email: string, role: string): string {
  const header = toBase64Url(JSON.stringify({ alg: 'none', typ: 'JWT' }));
  const payload = toBase64Url(
    JSON.stringify({
      sub,
      email,
      role,
      exp: Math.floor(Date.now() / 1000) + 3600,
    }),
  );
  return `${header}.${payload}.`;
}

function tamperJwtRole(token: string, newRole: string): string {
  const parts = token.split('.');
  if (parts.length !== 3 || !parts[0] || !parts[1] || !parts[2]) {
    throw new Error('Expected a valid 3-part JWT.');
  }
  const decoded = JSON.parse(Buffer.from(parts[1], 'base64url').toString('utf8')) as Record<string, unknown>;
  decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] = newRole;
  decoded['role'] = newRole;
  return `${parts[0]}.${toBase64Url(JSON.stringify(decoded))}.${parts[2]}`;
}

test.describe('L6 OWASP API Security Suite', () => {
  test('blocks IDOR/BOLA cross-user access to orders and PDF invoices (403)', async ({
    request,
    torqApi,
  }) => {
    const owner = await torqApi.registerAndGetSession(
      uniqueEmail('sec-owner'),
      qaEnv.seed.password,
      'Order Owner',
    );
    const attacker = await torqApi.registerAndGetSession(
      uniqueEmail('sec-attacker'),
      qaEnv.seed.password,
      'Other Customer',
    );

    const productRes = await request.get(`/api/v1/products/${qaEnv.seed.bulkSlug}`);
    expect(productRes.status()).toBe(200);
    const product = productDetailSchema.parse(await productRes.json());

    const cartRes = await request.post('/api/v1/cart/items', {
      headers: torqApi.authHeaders(owner.accessToken),
      data: { productId: product.id, quantity: 1 },
    });
    expect(cartRes.status()).toBe(200);

    const orderRes = await request.post('/api/v1/orders', {
      headers: {
        ...torqApi.authHeaders(owner.accessToken),
        'Idempotency-Key': uniqueIdempotencyKey('sec-idor'),
      },
      data: {
        shippingAddress: buildShippingAddress(),
        paymentMethod: 'card',
      },
    });
    expect(orderRes.status()).toBe(201);
    const order = orderDetailSchema.parse(await orderRes.json());

    const readOrderAttempt = await request.get(`/api/v1/orders/${order.id}`, {
      headers: torqApi.authHeaders(attacker.accessToken),
    });
    expect(readOrderAttempt.status()).toBe(403);
    const readText = await readOrderAttempt.text();
    expectNoInternalLeakage(readText);
    expect(readText).not.toContain(order.orderNumber);
    expect(problemDetailsSchema.parse(JSON.parse(readText)).errorCode).toBe('FORBIDDEN');

    const invoiceAttempt = await request.get(`/api/v1/orders/${order.id}/invoice`, {
      headers: torqApi.authHeaders(attacker.accessToken),
    });
    expect(invoiceAttempt.status()).toBe(403);
    expect(invoiceAttempt.headers()['content-type'] ?? '').not.toContain('application/pdf');
    const invoiceText = await invoiceAttempt.text();
    expectNoInternalLeakage(invoiceText);
    expect(problemDetailsSchema.parse(JSON.parse(invoiceText)).errorCode).toBe('FORBIDDEN');
  });

  test('enforces RBAC on /api/v1/admin/* (401 unauthenticated, 403 customer)', async ({
    request,
    torqApi,
  }) => {
    const customer = await torqApi.registerAndGetSession(
      uniqueEmail('sec-rbac'),
      qaEnv.seed.password,
      'Regular Customer',
    );

    const endpoints: Array<{ method: 'GET' | 'POST'; path: string }> = [
      { method: 'GET', path: '/api/v1/admin/orders' },
      { method: 'GET', path: '/api/v1/admin/audit-logs' },
      { method: 'POST', path: '/api/v1/admin/products' },
    ];

    for (const ep of endpoints) {
      const unauth =
        ep.method === 'GET'
          ? await request.get(ep.path)
          : await request.post(ep.path, { data: {} });
      expect(unauth.status(), `${ep.method} ${ep.path} without token`).toBe(401);

      const forbidden =
        ep.method === 'GET'
          ? await request.get(ep.path, { headers: torqApi.authHeaders(customer.accessToken) })
          : await request.post(ep.path, {
              headers: torqApi.authHeaders(customer.accessToken),
              data: {},
            });
      expect(forbidden.status(), `${ep.method} ${ep.path} as customer`).toBe(403);
    }
  });

  test('rejects unsigned alg:none, tampered-role, and malformed JWTs (401)', async ({
    request,
    torqApi,
  }) => {
    const customer = await torqApi.registerAndGetSession(
      uniqueEmail('sec-jwt'),
      qaEnv.seed.password,
      'JWT Target',
    );

    const badTokens = [
      buildUnsignedNoneJwt(customer.auth.user.id, customer.auth.user.email, 'admin'),
      tamperJwtRole(customer.accessToken, 'admin'),
      'not-a-jwt',
    ];

    for (const token of badTokens) {
      const res = await request.get('/api/v1/auth/me', {
        headers: { Authorization: `Bearer ${token}` },
      });
      expect(res.status()).toBe(401);
      const body = await res.text();
      expectNoInternalLeakage(body);
      expect(problemDetailsSchema.parse(JSON.parse(body)).errorCode).toBe('UNAUTHORIZED');
    }
  });

  test('ignores client-supplied role on register and price/total on checkout', async ({
    request,
    torqApi,
  }) => {
    const email = uniqueEmail('sec-mass');
    const regRes = await request.post('/api/v1/auth/register', {
      data: {
        email,
        password: qaEnv.seed.password,
        fullName: 'Mass Assignment Probe',
        role: 'admin',
        isAdmin: true,
      },
    });
    expect(regRes.status()).toBe(201);
    const auth = authResponseSchema.parse(await regRes.json());
    expect(auth.user.role).toBe('customer');

    const productRes = await request.get(`/api/v1/products/${qaEnv.seed.bulkSlug}`);
    expect(productRes.status()).toBe(200);
    const product = productDetailSchema.parse(await productRes.json());

    const cartRes = await request.post('/api/v1/cart/items', {
      headers: torqApi.authHeaders(auth.accessToken),
      data: {
        productId: product.id,
        quantity: 2,
        unitPrice: 0.01,
        price: 0.01,
      },
    });
    expect(cartRes.status()).toBe(200);

    const orderRes = await request.post('/api/v1/orders', {
      headers: {
        ...torqApi.authHeaders(auth.accessToken),
        'Idempotency-Key': uniqueIdempotencyKey('sec-price'),
      },
      data: {
        shippingAddress: buildShippingAddress(),
        paymentMethod: 'card',
        subtotal: 0.01,
        taxAmount: 0,
        shippingAmount: 0,
        totalAmount: 0.01,
        discount: 99999,
        currency: 'USD',
      },
    });
    expect(orderRes.status()).toBe(201);
    const order = orderDetailSchema.parse(await orderRes.json());
    expect(order.currency).toBe('UAH');
    expect(order.items[0]?.unitPrice).toBe(product.price);
    expect(order.subtotal).toBeCloseTo(product.price * 2, 2);
    expect(order.totalAmount).toBeGreaterThan(product.price);
  });

  test('handles SQL injection probes safely without breaking products table', async ({
    request,
    pg,
  }) => {
    const beforeCount = await pg.countProducts();
    const searchProbe = await request.get(
      `/api/v1/products?q=${encodeURIComponent("' OR 1=1--")}`,
    );
    expect(searchProbe.status()).toBe(200);
    expectNoInternalLeakage(await searchProbe.text());

    const slugProbe = await request.get(
      `/api/v1/products/${encodeURIComponent("nonexistent'; DROP TABLE products;--")}`,
    );
    expect([400, 404]).toContain(slugProbe.status());
    expectNoInternalLeakage(await slugProbe.text());

    const afterCount = await pg.countProducts();
    expect(afterCount).toBe(beforeCount);
    expect(afterCount).toBeGreaterThan(0);
  });

  test('enforces API4 pagination and price-range validation limits', async ({ request }) => {
    const hugePage = await request.get('/api/v1/products?pageSize=200');
    expect(hugePage.status()).toBe(400);
    expect(problemDetailsSchema.parse(await hugePage.json()).errorCode).toBe('VALIDATION_ERROR');

    const invertedRange = await request.get('/api/v1/products?minPrice=5000&maxPrice=100');
    expect(invertedRange.status()).toBe(400);
    expect(problemDetailsSchema.parse(await invertedRange.json()).errorCode).toBe('VALIDATION_ERROR');

    const negativePrice = await request.get('/api/v1/products?minPrice=-10');
    expect(negativePrice.status()).toBe(400);
    expect(problemDetailsSchema.parse(await negativePrice.json()).errorCode).toBe('VALIDATION_ERROR');
  });

  test('enforces brute-force login rate limit 429 with Retry-After', async ({ torqApi }) => {
    const isolatedIp = uniqueClientIp();
    const email = uniqueEmail('sec-brute');

    for (let attempt = 1; attempt <= 5; attempt++) {
      const res = await torqApi.login(email, 'InvalidPass1!', isolatedIp);
      expect(res.status()).toBe(401);
    }

    const blocked = await torqApi.login(email, 'InvalidPass1!', isolatedIp);
    expect(blocked.status()).toBe(429);
    expect(Number(blocked.headers()['retry-after'])).toBeGreaterThan(0);
    expect(problemDetailsSchema.parse(await blocked.json()).errorCode).toBe('RATE_LIMIT_EXCEEDED');
  });

  test('returns baseline HTTP security headers on both API and Web responses', async ({
    request,
  }) => {
    const apiRes = await request.get('/health/ready');
    expect(apiRes.status()).toBe(200);
    const apiHeaders = apiRes.headers();
    expect(apiHeaders['x-content-type-options']).toBe('nosniff');
    expect(apiHeaders['x-frame-options']).toBe('DENY');
    expect(apiHeaders['referrer-policy']).toBe('strict-origin-when-cross-origin');
    expect(apiHeaders['permissions-policy']).toContain('camera=()');
    expect(apiHeaders['content-security-policy']).toContain("frame-ancestors 'none'");

    const webRes = await request.get(`${qaEnv.webBaseUrl}/`);
    expect(webRes.status()).toBe(200);
    const webHeaders = webRes.headers();
    expect(webHeaders['x-content-type-options']).toBe('nosniff');
    expect(webHeaders['x-frame-options']).toBe('DENY');
    expect(webHeaders['referrer-policy']).toBe('strict-origin-when-cross-origin');
    expect(webHeaders['permissions-policy']).toContain('camera=()');
    expect(webHeaders['content-security-policy']).toContain("default-src 'self'");
    expect(webHeaders['content-security-policy']).toContain("frame-ancestors 'none'");
  });

  test('never leaks stack traces or SQL details on malformed requests', async ({ request }) => {
    const badGuid = await request.get('/api/v1/orders/not-a-valid-guid');
    expect([400, 401, 404]).toContain(badGuid.status());
    expectNoInternalLeakage(await badGuid.text());

    const badJson = await request.post('/api/v1/auth/login', {
      headers: { 'Content-Type': 'application/json' },
      data: '{broken-json',
    });
    expect(badJson.status()).toBe(400);
    expectNoInternalLeakage(await badJson.text());
  });
});
