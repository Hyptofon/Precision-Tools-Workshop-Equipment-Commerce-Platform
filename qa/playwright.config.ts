import { defineConfig } from '@playwright/test';

/**
 * Playwright configuration for TORQ QA suite.
 * - `api-parallel`: isolated users/data and unique `X-Test-Client-Ip` headers.
 * - `api-serial`: single worker for global catalog cache, Redis namespace versioning, and `stock = 1`.
 */
export default defineConfig({
  testDir: './tests',
  fullyParallel: true,
  forbidOnly: Boolean(process.env.CI),
  retries: process.env.CI ? 1 : 0,
  workers: process.env.CI ? 2 : 4,
  timeout: 30_000,
  expect: {
    timeout: 10_000,
  },
  reporter: process.env.CI
    ? [['list'], ['html', { open: 'never', outputFolder: 'playwright-report' }]]
    : [['list'], ['html', { open: 'never', outputFolder: 'playwright-report' }]],
  globalSetup: require.resolve('./globalSetup'),
  use: {
    baseURL: process.env.API_BASE_URL ?? 'http://localhost:18080',
    extraHTTPHeaders: {
      Accept: 'application/json',
    },
    trace: 'retain-on-failure',
  },
  projects: [
    {
      name: 'api-parallel',
      testMatch: /tests\/api\/.*\.parallel\.spec\.ts/,
      fullyParallel: true,
    },
    {
      name: 'api-serial',
      testMatch: /tests\/api\/.*\.serial\.spec\.ts/,
      fullyParallel: false,
      workers: 1,
    },
  ],
});
