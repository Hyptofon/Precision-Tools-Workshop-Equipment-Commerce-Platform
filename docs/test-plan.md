# TORQ — Risk-Based Test Plan (v1)

Authoritative requirements: [TZ.md](../TZ.md).

## 1. Objective & Scope
Verify that **TORQ** (Precision Tools & Workshop Equipment Commerce Platform) satisfies all functional, financial-integrity, concurrency, caching, security, accessibility, SEO, and performance invariants before release.

**In scope:** Auth (JWT + refresh rotation), public Catalog & Redis cache-aside, Cart, atomic transactional Checkout (`Idempotency-Key`, PDF invoice, Outbox email), Admin CRUD + optimistic concurrency + audit trail, Next.js SSR storefront.

**Out of scope (v1):** Real payment processor webhooks (stubbed via `IPaymentGateway`), multi-warehouse inventory, external CDN purge, multi-currency conversion.

## 2. Risk Register & Mitigation Matrix

| Risk | Impact | Likelihood | Mitigation / Test Levels |
| --- | --- | --- | --- |
| Overselling / negative `stock_quantity` under concurrency | Critical | Medium | Domain invariant + DB `CHECK (stock_quantity >= 0)` + conditional `UPDATE` verified by **L1, L2, L3** |
| Double charge / duplicate order on retry | Critical | Medium | `Idempotency-Key` + payload hash (`422` mismatch / `X-Idempotent-Replay: true`) verified by **L2, L3, L4** |
| IDOR / BOLA on orders or PDF invoices | Critical | Low | Server-side ownership check in Application handler verified by **L6** (`403 FORBIDDEN`) |
| Refresh token theft / replay | High | Low | SHA-256 hashed rotation + family revocation (`401 REFRESH_TOKEN_REUSED`) verified by **L1, L2, L3** |
| Stale Redis catalog after checkout or admin update | High | Medium | O(1) `INCR torq:catalog:version` + `DEL torq:product:slug:{slug}` verified by **L2, L3, L4** |
| Payment/SMTP outage corrupts orders | High | Medium | Rollback preserves cart/stock; Outbox queues email (`201`) verified by **L4** chaos + **L3** Mailpit |
| WCAG 2.2 AA or SSR SEO regression | Medium | Medium | `axe-core` + keyboard flows (**L7**), raw SSR HTML + JSON-LD Zod (**L9**), Docker visual (**L5**) |

## 3. Environment & Test Data
- **Stack:** `docker/docker-compose.qa.yml` (`ASPNETCORE_ENVIRONMENT=Testing`, PG16 `tmpfs`, Redis 7, Mailpit, API `:18080`, Web `:13000`).
- **Reset:** `POST /api/v1/testing/reset` called once in Playwright `globalSetup` (never in parallel tests).
- **Seeded accounts:** `customer@torq.dev`, `customer2@torq.dev`, `admin@torq.dev`; 16 products including `stock=1` and `stock=0`.

## 4. Entry / Exit Criteria
- **Entry:** Clean `docker compose up -d --build --wait` with all 5 containers `healthy`.
- **Exit:** 0 failing tests across L1–L9, 0 `critical`/`serious` axe-core violations, 0 `FAIL-NEW` in OWASP ZAP baseline, k6 `p(95)` within [slo.md](slo.md) budgets, and 0 `waitForTimeout()` calls in `qa/`.
