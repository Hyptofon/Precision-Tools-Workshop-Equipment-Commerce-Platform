import { test as base, expect } from '@playwright/test';
import { TorqApiClient } from '../api/torqApi';
import { MailpitClient } from '../clients/mailpitClient';
import { PgClient } from '../clients/pgClient';
import { RedisClient } from '../clients/redisClient';

export interface QaFixtures {
  torqApi: TorqApiClient;
  pg: PgClient;
  redis: RedisClient;
  mailpit: MailpitClient;
}

/** Shared Playwright test fixture injecting typed API, PostgreSQL, Redis, and Mailpit clients. */
export const test = base.extend<QaFixtures>({
  torqApi: async ({ request }, use) => {
    await use(new TorqApiClient(request));
  },
  // Worker-scoped clients avoid re-opening DB/Redis pools per test case.
  pg: async ({}, use) => {
    const client = new PgClient();
    try {
      await use(client);
    } finally {
      await client.close();
    }
  },
  redis: async ({}, use) => {
    const client = new RedisClient();
    try {
      await use(client);
    } finally {
      await client.close();
    }
  },
  mailpit: async ({}, use) => {
    await use(new MailpitClient());
  },
});

export { expect };
