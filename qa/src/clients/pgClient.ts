import { Pool } from 'pg';
import { qaEnv } from '../config/env';

export interface ProductDbRow {
  id: string;
  sku: string;
  slug: string;
  stock_quantity: number;
  is_active: boolean;
  version: string;
  price: string;
}

export interface OrderDbRow {
  id: string;
  orderNumber: string;
  userId: string;
  status: string;
  subtotal: string;
  taxAmount: string;
  shippingAmount: string;
  totalAmount: string;
  currency: string;
}

export interface RefreshTokenDbRow {
  id: string;
  userId: string;
  tokenFamilyId: string;
  revokedAt: Date | null;
}

/** Focused PostgreSQL query client for L3 source-of-truth assertions. */
export class PgClient {
  private readonly pool: Pool;

  constructor(connectionString: string = qaEnv.postgresUrl) {
    this.pool = new Pool({ connectionString, max: 4 });
  }

  async getProductBySlug(slug: string): Promise<ProductDbRow | null> {
    const res = await this.pool.query<ProductDbRow>(
      `SELECT id, sku, slug, stock_quantity, is_active, version, price
       FROM products WHERE slug = $1`,
      [slug],
    );
    return res.rows[0] ?? null;
  }

  async getOrderById(orderId: string): Promise<OrderDbRow | null> {
    const res = await this.pool.query<OrderDbRow>(
      `SELECT "Id" AS id, "OrderNumber" AS "orderNumber", "UserId" AS "userId",
              "Status" AS status, "Subtotal" AS subtotal, "TaxAmount" AS "taxAmount",
              "ShippingAmount" AS "shippingAmount", "TotalAmount" AS "totalAmount",
              "Currency" AS currency
       FROM orders WHERE "Id" = $1`,
      [orderId],
    );
    return res.rows[0] ?? null;
  }

  async countOrderItems(orderId: string): Promise<number> {
    const res = await this.pool.query<{ count: string }>(
      `SELECT COUNT(*)::text AS count FROM order_items WHERE "OrderId" = $1`,
      [orderId],
    );
    return Number(res.rows[0]?.count ?? 0);
  }

  async getRefreshTokensByUser(userId: string): Promise<RefreshTokenDbRow[]> {
    const res = await this.pool.query<RefreshTokenDbRow>(
      `SELECT "Id" AS id, "UserId" AS "userId",
              "TokenFamilyId" AS "tokenFamilyId", "RevokedAt" AS "revokedAt"
       FROM refresh_tokens WHERE "UserId" = $1 ORDER BY "CreatedAt" ASC`,
      [userId],
    );
    return res.rows;
  }

  async countAuditEvents(entityId: string, action: string): Promise<number> {
    const res = await this.pool.query<{ count: string }>(
      `SELECT COUNT(*)::text AS count FROM audit_events
       WHERE "EntityId" = $1 AND "Action" = $2`,
      [entityId, action],
    );
    return Number(res.rows[0]?.count ?? 0);
  }

  async countOutboxMessages(eventType: string, payloadSubstring: string): Promise<number> {
    const res = await this.pool.query<{ count: string }>(
      `SELECT COUNT(*)::text AS count FROM outbox_messages
       WHERE "EventType" = $1 AND "PayloadJson"::text LIKE $2`,
      [eventType, `%${payloadSubstring}%`],
    );
    return Number(res.rows[0]?.count ?? 0);
  }

  async countProducts(): Promise<number> {
    const res = await this.pool.query<{ count: string }>(
      `SELECT COUNT(*)::text AS count FROM products`,
    );
    return Number(res.rows[0]?.count ?? 0);
  }

  async close(): Promise<void> {
    await this.pool.end();
  }
}
