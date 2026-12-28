import { test, expect } from '../../src/fixtures/qaFixtures';
import { torqCacheKeys } from '../../src/clients/redisClient';
import {
  catalogFacetListSchema,
  pagedProductsSchema,
  productDetailSchema,
} from '../../src/schemas/catalog.schema';
import { problemDetailsSchema } from '../../src/schemas/problemDetails.schema';

test.describe('L3 Catalog API + Redis Cache-Aside (serial)', () => {
  test('returns Zod-valid product list and transitions X-Cache MISS -> HIT', async ({ request }) => {
    const query = '/api/v1/products?page=1&pageSize=6&sort=price_asc';

    const first = await request.get(query);
    expect(first.status()).toBe(200);
    expect(first.headers()['x-cache']).toBe('MISS');
    const body = pagedProductsSchema.parse(await first.json());
    expect(body.items.length).toBeGreaterThan(0);

    const second = await request.get(query);
    expect(second.status()).toBe(200);
    expect(second.headers()['x-cache']).toBe('HIT');
    pagedProductsSchema.parse(await second.json());
  });

  test('caches product detail in Redis with positive TTL', async ({ request, redis }) => {
    const slug = 'bosch-gsr-18v-50';

    const first = await request.get(`/api/v1/products/${slug}`);
    expect(first.status()).toBe(200);
    expect(first.headers()['x-cache']).toBe('MISS');
    productDetailSchema.parse(await first.json());

    const cacheKey = torqCacheKeys.productBySlug(slug);
    expect(await redis.exists(cacheKey)).toBe(true);
    expect(await redis.ttl(cacheKey)).toBeGreaterThan(0);

    const second = await request.get(`/api/v1/products/${slug}`);
    expect(second.status()).toBe(200);
    expect(second.headers()['x-cache']).toBe('HIT');
  });

  test('returns Zod-valid category and brand facets with cache headers', async ({ request }) => {
    const categories = await request.get('/api/v1/categories');
    expect(categories.status()).toBe(200);
    expect(['MISS', 'HIT']).toContain(categories.headers()['x-cache']);
    expect(catalogFacetListSchema.parse(await categories.json()).length).toBeGreaterThan(0);

    const brands = await request.get('/api/v1/brands');
    expect(brands.status()).toBe(200);
    expect(['MISS', 'HIT']).toContain(brands.headers()['x-cache']);
    expect(catalogFacetListSchema.parse(await brands.json()).length).toBeGreaterThan(0);
  });

  test('returns RFC 7807 404 for unknown product slug', async ({ request }) => {
    const res = await request.get('/api/v1/products/does-not-exist-torq-999');
    expect(res.status()).toBe(404);
    const problem = problemDetailsSchema.parse(await res.json());
    expect(problem.status).toBe(404);
    expect(problem.errorCode).toBe('RESOURCE_NOT_FOUND');
  });
});
