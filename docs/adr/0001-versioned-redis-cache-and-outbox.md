# ADR 0001: Versioned Redis Cache Namespace & Transactional Outbox

- **Status:** Accepted
- **Date:** 2026-12-28

## Context
TORQ requires fast catalog reads (`p95 < 100 ms`), immediate consistency after admin price edits or checkout stock changes, and reliable order confirmation emails even if SMTP/Mailpit is temporarily unavailable.

## Decision
1. Embed a persisted Redis counter `torq:catalog:version` into catalog list/facet cache keys (`torq:catalog:v{ver}:list:{sha256}`). On write, execute `INCR torq:catalog:version` (`O(1)`) and `DEL torq:product:slug:{slug}` post-commit.
2. Persist `OrderConfirmed` / `OrderStatusUpdated` messages inside `outbox_messages` in the same PostgreSQL transaction as the order mutation. A background `OutboxEmailWorker` delivers messages via MailKit with exponential backoff.

## Alternatives
- **`KEYS *` + `DEL` on Redis:** Rejected — blocks Redis single-threaded event loop (`O(N)`).
- **Direct SMTP call inside checkout handler:** Rejected — SMTP outage would fail or stall checkout (`500`) after payment/stock mutation.

## Consequences
- **Positive:** Constant-time cache invalidation, zero partial failures between DB commit and email dispatch, graceful `X-Cache: BYPASS` degradation when Redis is down.
- **Negative:** Superseded versioned cache keys occupy Redis memory briefly until TTL expires; email delivery is eventually consistent (bounded polling in L3 tests).
