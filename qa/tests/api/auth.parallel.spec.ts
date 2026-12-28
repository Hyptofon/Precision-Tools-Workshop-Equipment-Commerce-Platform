import { request as playwrightRequest } from '@playwright/test';
import { test, expect } from '../../src/fixtures/qaFixtures';
import { REFRESH_COOKIE_NAME } from '../../src/api/torqApi';
import { qaEnv } from '../../src/config/env';
import { authResponseSchema, userSchema } from '../../src/schemas/auth.schema';
import { problemDetailsSchema } from '../../src/schemas/problemDetails.schema';
import { extractCookieValue, getSetCookieHeaders, uniqueClientIp, uniqueEmail } from '../../src/utils/testData';

test.describe('L3 Auth API + PostgreSQL contracts (parallel)', () => {
  test('registers customer ignoring client role and persists refresh token row', async ({
    request,
    pg,
  }) => {
    const email = uniqueEmail('l3-reg');
    const response = await request.post('/api/v1/auth/register', {
      data: {
        email,
        password: qaEnv.seed.password,
        fullName: 'QA Register User',
        role: 'admin',
      },
    });

    expect(response.status()).toBe(201);
    const body = authResponseSchema.parse(await response.json());
    expect(body.user.email).toBe(email);
    expect(body.user.role).toBe('customer');

    const tokens = await pg.getRefreshTokensByUser(body.user.id);
    expect(tokens).toHaveLength(1);
    expect(tokens[0]?.revokedAt).toBeNull();
  });

  test('rejects duplicate email registration with RFC 7807 409', async ({ request, torqApi }) => {
    const email = uniqueEmail('l3-dup');
    await torqApi.registerAndGetSession(email, qaEnv.seed.password, 'First User');

    const dup = await request.post('/api/v1/auth/register', {
      data: { email, password: qaEnv.seed.password, fullName: 'Second User' },
    });

    expect(dup.status()).toBe(409);
    const problem = problemDetailsSchema.parse(await dup.json());
    expect(problem.status).toBe(409);
    expect(problem.errorCode).toBe('EMAIL_ALREADY_EXISTS');
  });

  test('enforces login rate limit 429 with Retry-After using X-Test-Client-Ip', async ({ torqApi }) => {
    const isolatedIp = uniqueClientIp();
    const email = uniqueEmail('l3-rl');

    for (let attempt = 1; attempt <= 5; attempt++) {
      const res = await torqApi.login(email, 'WrongPassword1!', isolatedIp);
      expect(res.status()).toBe(401);
    }

    const blocked = await torqApi.login(email, 'WrongPassword1!', isolatedIp);
    expect(blocked.status()).toBe(429);
    expect(Number(blocked.headers()['retry-after'])).toBeGreaterThan(0);

    const problem = problemDetailsSchema.parse(await blocked.json());
    expect(problem.errorCode).toBe('RATE_LIMIT_EXCEEDED');
  });

  test('rotates refresh token and revokes token family on reuse', async ({ pg }) => {
    const freshCtx = await playwrightRequest.newContext({ baseURL: qaEnv.apiBaseUrl });
    try {
      const email = uniqueEmail('l3-reuse');
      const regRes = await freshCtx.post('/api/v1/auth/register', {
        data: { email, password: qaEnv.seed.password, fullName: 'Reuse Test User' },
      });
      expect(regRes.status()).toBe(201);
      const regBody = authResponseSchema.parse(await regRes.json());
      const firstToken = extractCookieValue(
        getSetCookieHeaders(regRes.headersArray()),
        REFRESH_COOKIE_NAME,
      );
      expect(firstToken).toBeTruthy();

      const rotatedRes = await freshCtx.post('/api/v1/auth/refresh', {
        data: { refreshToken: firstToken },
      });
      expect(rotatedRes.status()).toBe(200);
      authResponseSchema.parse(await rotatedRes.json());

      // Replay the spent token from a clean context so cookies do not mask the body token.
      const replayCtx = await playwrightRequest.newContext({ baseURL: qaEnv.apiBaseUrl });
      try {
        const reuseRes = await replayCtx.post('/api/v1/auth/refresh', {
          data: { refreshToken: firstToken },
        });
        expect(reuseRes.status()).toBe(401);
        const problem = problemDetailsSchema.parse(await reuseRes.json());
        expect(problem.errorCode).toBe('REFRESH_TOKEN_REUSED');
      } finally {
        await replayCtx.dispose();
      }

      const tokens = await pg.getRefreshTokensByUser(regBody.user.id);
      expect(tokens.length).toBeGreaterThanOrEqual(2);
      expect(tokens.every((t) => t.revokedAt !== null)).toBe(true);
    } finally {
      await freshCtx.dispose();
    }
  });

  test('GET /api/v1/auth/me validates bearer JWT', async ({ request, torqApi }) => {
    const email = uniqueEmail('l3-me');
    const session = await torqApi.registerAndGetSession(email, qaEnv.seed.password, 'Me User');

    const okRes = await request.get('/api/v1/auth/me', {
      headers: torqApi.authHeaders(session.accessToken),
    });
    expect(okRes.status()).toBe(200);
    expect(userSchema.parse(await okRes.json()).email).toBe(email);

    const badRes = await request.get('/api/v1/auth/me', {
      headers: { Authorization: 'Bearer invalid.jwt.token' },
    });
    expect(badRes.status()).toBe(401);
    expect(problemDetailsSchema.parse(await badRes.json()).errorCode).toBe('UNAUTHORIZED');
  });
});
