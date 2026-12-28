import { request } from '@playwright/test';
import { qaEnv } from './src/config/env';

/**
 * Resets PostgreSQL, Redis, and Mailpit via the Testing-only reset endpoint once per test run.
 * Parallel tests then isolate via unique users/keys; global state mutations live in `api-serial`.
 */
export default async function globalSetup(): Promise<void> {
  const apiContext = await request.newContext({ baseURL: qaEnv.apiBaseUrl });
  try {
    const response = await apiContext.post('/api/v1/testing/reset');
    if (!response.ok()) {
      const body = await response.text();
      throw new Error(
        `globalSetup failed: POST ${qaEnv.apiBaseUrl}/api/v1/testing/reset returned ${response.status()}: ${body}`,
      );
    }
  } finally {
    await apiContext.dispose();
  }
}
