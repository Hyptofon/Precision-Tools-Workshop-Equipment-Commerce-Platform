import http from 'k6/http';
import { check, sleep } from 'k6';
import { Trend, Rate } from 'k6/metrics';

const BASE_URL = __ENV.API_BASE_URL || 'http://localhost:18080';

const catalogHitDuration = new Trend('torq_catalog_hit_duration', true);
const catalogMissDuration = new Trend('torq_catalog_miss_duration', true);
const errorRate = new Rate('torq_errors');

export const options = {
  scenarios: {
    // 50 VUs hitting a warmed catalog endpoint (Redis Cache-Aside HIT).
    redis_hit: {
      executor: 'constant-vus',
      exec: 'catalogHit',
      vus: 50,
      duration: '20s',
    },
    // Separate VUs using unique query strings to force PostgreSQL Cache MISS reads.
    pg_miss: {
      executor: 'constant-vus',
      exec: 'catalogMiss',
      vus: 10,
      duration: '20s',
    },
  },
  thresholds: {
    torq_catalog_hit_duration: ['p(95)<100'],
    torq_catalog_miss_duration: ['p(95)<250'],
    torq_errors: ['rate<0.01'],
    http_req_failed: ['rate<0.01'],
  },
};

export function setup() {
  // Warm the shared catalog list cache key before measuring HIT latency.
  const warmup = http.get(`${BASE_URL}/api/v1/products?page=1&pageSize=12`);
  check(warmup, { 'warmup succeeded': (r) => r.status === 200 });
}

export function catalogHit() {
  const res = http.get(`${BASE_URL}/api/v1/products?page=1&pageSize=12`);
  catalogHitDuration.add(res.timings.duration);
  const ok = check(res, {
    'hit status is 200': (r) => r.status === 200,
    'hit served from Redis': (r) => r.headers['X-Cache'] === 'HIT',
  });
  errorRate.add(!ok);
  sleep(0.1);
}

export function catalogMiss() {
  const nonce = `${__VU}-${__ITER}-${Date.now()}`;
  const res = http.get(`${BASE_URL}/api/v1/products?page=1&pageSize=12&q=${nonce}`);
  catalogMissDuration.add(res.timings.duration);
  const ok = check(res, {
    'miss status is 200': (r) => r.status === 200,
    'miss loaded from PostgreSQL': (r) => r.headers['X-Cache'] === 'MISS',
  });
  errorRate.add(!ok);
  sleep(0.2);
}
