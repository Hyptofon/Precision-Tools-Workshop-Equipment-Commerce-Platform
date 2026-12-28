import { defineConfig } from '@playwright/test';

const apiBaseUrl = process.env.API_BASE_URL ?? 'http://localhost:18080';
const webBaseUrl = process.env.WEB_BASE_URL ?? 'http://localhost:13000';

/**
 * Playwright configuration for TORQ QA suite (L3–L9).
 * - `api-parallel`: isolated users/data and unique `X-Test-Client-Ip` headers.
 * - `api-serial`: single worker for global catalog cache, Redis versioning, and `stock = 1`.
 * - `e2e-desktop` / `e2e-mobile`: L4 Hybrid E2E + Chaos + PDF invoice verification.
 * - `visual-desktop` / `visual-mobile`: L5 Visual Regression (run in Linux Docker only).
 * - `security`: L6 OWASP API Top 10, headers, IDOR/RBAC, JWT tampering, SQLi/XSS, and leakage checks.
 * - `a11y`: L7 `@axe-core/playwright` WCAG 2.2 AA + keyboard navigation.
 * - `seo`: L9 raw SSR HTML, JSON-LD, robots.txt, sitemap.xml, and link checks.
 */
export default defineConfig({
  testDir: './tests',
  fullyParallel: true,
  forbidOnly: Boolean(process.env.CI),
  retries: process.env.CI ? 1 : 0,
  workers: process.env.CI ? 2 : 4,
  timeout: 45_000,
  expect: {
    timeout: 10_000,
    toHaveScreenshot: {
      maxDiffPixelRatio: 0.01,
      animations: 'disabled',
    },
  },
  snapshotPathTemplate: '{testDir}/__snapshots__/{projectName}/{arg}{ext}',
  reporter: [
    ['list'],
    ['html', { open: 'never', outputFolder: 'playwright-report' }],
    ['allure-playwright', { resultsDir: 'allure-results', detail: true, suiteTitle: true }],
  ],
  globalSetup: require.resolve('./globalSetup'),
  use: {
    baseURL: apiBaseUrl,
    extraHTTPHeaders: {
      Accept: 'application/json',
    },
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
    video: 'retain-on-failure',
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
    {
      name: 'e2e-desktop',
      testMatch: /tests\/e2e\/(?!.*\.mobile\.spec\.ts$).*\.spec\.ts/,
      fullyParallel: false,
      workers: 1,
      use: {
        baseURL: webBaseUrl,
        viewport: { width: 1440, height: 900 },
        extraHTTPHeaders: {},
      },
    },
    {
      name: 'e2e-mobile',
      testMatch: /tests\/e2e\/.*\.mobile\.spec\.ts/,
      fullyParallel: false,
      workers: 1,
      use: {
        baseURL: webBaseUrl,
        viewport: { width: 390, height: 844 },
        isMobile: true,
        hasTouch: true,
        extraHTTPHeaders: {},
      },
    },
    {
      name: 'visual-desktop',
      testMatch: /tests\/visual\/.*\.spec\.ts/,
      fullyParallel: true,
      use: {
        baseURL: webBaseUrl,
        viewport: { width: 1440, height: 900 },
        extraHTTPHeaders: {},
      },
    },
    {
      name: 'visual-mobile',
      testMatch: /tests\/visual\/.*\.spec\.ts/,
      fullyParallel: true,
      use: {
        baseURL: webBaseUrl,
        viewport: { width: 390, height: 844 },
        isMobile: true,
        hasTouch: true,
        extraHTTPHeaders: {},
      },
    },
    {
      name: 'security',
      testMatch: /tests\/security\/.*\.spec\.ts/,
      fullyParallel: true,
    },
    {
      name: 'a11y',
      testMatch: /tests\/a11y\/.*\.spec\.ts/,
      fullyParallel: true,
      use: {
        baseURL: webBaseUrl,
        viewport: { width: 1440, height: 900 },
        extraHTTPHeaders: {},
      },
    },
    {
      name: 'seo',
      testMatch: /tests\/seo\/.*\.spec\.ts/,
      fullyParallel: true,
      use: {
        baseURL: webBaseUrl,
        extraHTTPHeaders: {
          Accept: 'text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8',
        },
      },
    },
  ],
});
