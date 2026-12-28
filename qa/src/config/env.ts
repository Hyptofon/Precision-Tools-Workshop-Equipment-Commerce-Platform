/** Centralized environment configuration for TORQ QA tests (L3–L9). */
export const qaEnv = {
  apiBaseUrl: process.env.API_BASE_URL ?? 'http://localhost:18080',
  webBaseUrl: process.env.WEB_BASE_URL ?? 'http://localhost:13000',
  postgresUrl:
    process.env.POSTGRES_URL ??
    'postgresql://torq:torq_dev_password@localhost:5432/torq_db',
  redisUrl: process.env.REDIS_URL ?? 'redis://localhost:6379',
  mailpitApiUrl: process.env.MAILPIT_API_URL ?? 'http://localhost:8025',
  seed: {
    customerEmail: process.env.SEED_CUSTOMER_EMAIL ?? 'customer@torq.dev',
    customer2Email: process.env.SEED_CUSTOMER2_EMAIL ?? 'customer2@torq.dev',
    adminEmail: process.env.SEED_ADMIN_EMAIL ?? 'admin@torq.dev',
    password: process.env.SEED_PASSWORD ?? 'TorqPassword123!',
    bulkSlug: 'knipex-cobra-250',
    lowStockSlug: 'makita-hr2470',
    outOfStockSlug: 'makita-ddf486z-pro',
  },
} as const;
