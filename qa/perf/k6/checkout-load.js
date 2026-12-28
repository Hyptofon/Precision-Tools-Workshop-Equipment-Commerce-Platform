import http from 'k6/http';
import { check } from 'k6';
import { Trend, Rate } from 'k6/metrics';

const BASE_URL = __ENV.API_BASE_URL || 'http://localhost:18080';
const BULK_SLUG = __ENV.BULK_SLUG || 'knipex-cobra-250';
const PASSWORD = __ENV.SEED_PASSWORD || 'TorqPassword123!';

const checkoutDuration = new Trend('torq_checkout_duration', true);
const checkoutErrors = new Rate('torq_checkout_errors');

export const options = {
  scenarios: {
    // 10 VUs × 2 iterations = 20 orders (well within seeded knipex-cobra-250 stock of 40).
    checkout_burst: {
      executor: 'per-vu-iterations',
      vus: 10,
      iterations: 2,
      maxDuration: '60s',
    },
  },
  thresholds: {
    torq_checkout_duration: ['p(95)<450'],
    torq_checkout_errors: ['rate<0.01'],
    http_req_failed: ['rate<0.01'],
  },
};

export function setup() {
  const productRes = http.get(`${BASE_URL}/api/v1/products/${BULK_SLUG}`);
  if (productRes.status !== 200) {
    throw new Error(`Failed to fetch product ${BULK_SLUG}: ${productRes.status}`);
  }
  const product = productRes.json();

  const users = [];
  for (let i = 1; i <= 10; i++) {
    const email = `k6-buyer-${i}-${Date.now()}@torq.dev`;
    const regRes = http.post(
      `${BASE_URL}/api/v1/auth/register`,
      JSON.stringify({ email, password: PASSWORD, fullName: `K6 Buyer ${i}` }),
      { headers: { 'Content-Type': 'application/json' } },
    );
    if (regRes.status !== 201) {
      throw new Error(`Failed to register ${email}: ${regRes.status}`);
    }
    users.push({ email, token: regRes.json('accessToken') });
  }

  return { productId: product.id, users };
}

export default function (data) {
  const user = data.users[(__VU - 1) % data.users.length];
  const authHeaders = {
    'Content-Type': 'application/json',
    Authorization: `Bearer ${user.token}`,
  };

  const addRes = http.post(
    `${BASE_URL}/api/v1/cart/items`,
    JSON.stringify({ productId: data.productId, quantity: 1 }),
    { headers: authHeaders },
  );
  if (!check(addRes, { 'add to cart 200': (r) => r.status === 200 })) {
    checkoutErrors.add(true);
    return;
  }

  const idempotencyKey = `k6-${__VU}-${__ITER}-${Date.now()}`;
  const orderRes = http.post(
    `${BASE_URL}/api/v1/orders`,
    JSON.stringify({
      shippingAddress: {
        recipientName: 'K6 Load Tester',
        phone: '+380501234567',
        city: 'Kyiv',
        streetAddress: 'Khreshchatyk St, 10',
        postalCode: '01001',
      },
      paymentMethod: 'card',
    }),
    {
      headers: {
        ...authHeaders,
        'Idempotency-Key': idempotencyKey,
      },
    },
  );

  checkoutDuration.add(orderRes.timings.duration);
  const ok = check(orderRes, {
    'checkout status is 201': (r) => r.status === 201,
  });
  checkoutErrors.add(!ok);
}
