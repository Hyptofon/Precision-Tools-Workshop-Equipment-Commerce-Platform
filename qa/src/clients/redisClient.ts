import Redis from 'ioredis';
import { qaEnv } from '../config/env';

/** Centralized Redis key constants mirroring `TorqCacheKeys` on the backend. */
export const torqCacheKeys = {
  catalogVersion: 'torq:catalog:version',
  productBySlug: (slug: string) => `torq:product:slug:${slug.trim().toLowerCase()}`,
} as const;

/** Focused Redis client for L3 cache-aside, TTL, and namespace versioning assertions. */
export class RedisClient {
  private readonly redis: Redis;

  constructor(redisUrl: string = qaEnv.redisUrl) {
    this.redis = new Redis(redisUrl, {
      lazyConnect: true,
      maxRetriesPerRequest: 2,
    });
  }

  private async ensureConnected(): Promise<void> {
    if (this.redis.status === 'wait') {
      await this.redis.connect();
    }
  }

  async getCatalogVersion(): Promise<number> {
    await this.ensureConnected();
    const raw = await this.redis.get(torqCacheKeys.catalogVersion);
    return raw ? Number(raw) : 0;
  }

  async exists(key: string): Promise<boolean> {
    await this.ensureConnected();
    return (await this.redis.exists(key)) === 1;
  }

  async ttl(key: string): Promise<number> {
    await this.ensureConnected();
    return this.redis.ttl(key);
  }

  async get(key: string): Promise<string | null> {
    await this.ensureConnected();
    return this.redis.get(key);
  }

  async close(): Promise<void> {
    if (this.redis.status !== 'end') {
      await this.redis.quit();
    }
  }
}
