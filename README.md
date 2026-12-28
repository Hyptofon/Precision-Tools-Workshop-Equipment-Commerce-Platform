# TORQ — Precision Tools & Workshop Equipment Commerce Platform

> **🇺🇦 [Українська версія (README.uk.md)](README.uk.md)**

[![TORQ CI](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/actions/workflows/ci.yml/badge.svg)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/actions/workflows/ci.yml)
[![Allure Report](https://img.shields.io/badge/Allure_Report-GitHub_Pages-FF5722)](https://hyptofon.github.io/Precision-Tools-Workshop-Equipment-Commerce-Platform/)
[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4)](apps/api)
[![Next.js 15](https://img.shields.io/badge/Next.js-15.5-000000)](apps/web)
[![Playwright](https://img.shields.io/badge/Playwright-1.62.1-2EAD33)](qa)

Full-stack **Clean Architecture** e-commerce platform and **9-level (L1–L9) Quality Engineering** portfolio project built with **.NET 9**, **Next.js 15 App Router SSR**, **PostgreSQL 16**, **Redis 7**, **Mailpit**, and **Playwright**. Authoritative specification: [TZ.md](TZ.md) (Ukrainian).

## Quickstart (2 Commands)

```bash
cp .env.example .env
API_PORT=18080 WEB_PORT=13000 NEXT_PUBLIC_API_URL=http://localhost:18080 \
  docker compose -f docker/docker-compose.qa.yml up -d --build --wait
```

| Service | URL |
| --- | --- |
| Storefront (Next.js SSR) | `http://localhost:13000` |
| API / Swagger / Scalar | `http://localhost:18080` · `/swagger` · `/scalar/v1` |
| Health (live / ready) | `http://localhost:18080/health/live` · `/health/ready` |
| Mailpit (SMTP `:1025` / UI) | `http://localhost:8025` |

**Seeded QA accounts** (password: `TorqPassword123!`): `customer@torq.dev`, `customer2@torq.dev`, `admin@torq.dev`.

## Architecture

```mermaid
flowchart LR
    Client["Browser / Playwright / k6 / ZAP"] --> Web["Next.js 15 SSR (apps/web)"]
    Client --> Api[".NET 9 WebApi (apps/api)"]
    Web -->|"INTERNAL_API_URL"| Api
    Api --> App["Torq.Application (CQRS / MediatR)"]
    App --> Domain["Torq.Domain (0 external deps)"]
    Infra["Torq.Infrastructure"] -.-> App
    Infra --> PG[("PostgreSQL 16 (SoT)")]
    Infra --> Redis[("Redis 7 (Versioned Cache)")]
    Infra --> Mailpit["Mailpit (SMTP)"]
```

- **Transactional integrity:** Atomic conditional stock deduction (`CHECK (stock_quantity >= 0)`), `Idempotency-Key` replay/mismatch (`422` / `X-Idempotent-Replay: true`), QuestPDF invoices, and Transactional Outbox emails.
- **O(1) cache invalidation:** `INCR torq:catalog:version` + `DEL torq:product:slug:{slug}` (never `KEYS *`).
- **Security by design:** Short-lived in-memory JWT + rotating `HttpOnly` refresh cookie with family reuse revocation (`401 REFRESH_TOKEN_REUSED`), RBAC (`AdminOnly`), server-side ownership checks, CSP + no `X-Powered-By`, RFC 7807 Problem Details.

## Verified Quality Engineering Highlights (L1–L9)

| Level | Suite | Verified Evidence |
| --- | --- | --- |
| **L1 Unit** | `Torq.UnitTests` + `apps/web` Vitest | 38 xUnit `[Fact/Theory]` (72 cases) + 17 Vitest tests |
| **L2 Integration** | `Torq.IntegrationTests` (Testcontainers PG16/Redis7) | 5 integration tests (concurrency, idempotency, cache, token reuse) |
| **L3 API / DB / Redis / Email** | `qa/tests/api/` (`Playwright`, `Zod`, `pg`, `ioredis`, Mailpit) | 17 tests (`api-parallel` + `api-serial`) |
| **L4 Hybrid E2E & Chaos** | `qa/tests/e2e/` (`pdf-parse`, `page.route()` `502`/`3000ms`) | 7 desktop & mobile (`390×844`) tests |
| **L5 Visual Regression** | `qa/tests/visual/` (Linux Docker `v1.62.1-noble`) | 8 full-page baselines (`maxDiffPixelRatio: 0.01`) |
| **L6 Security + DAST** | `qa/tests/security/` + OWASP ZAP Baseline | 11 tests + ZAP (`86 URLs`, `PASS: 63`, `FAIL-NEW: 0`) |
| **L7 Accessibility** | `qa/tests/a11y/` (`@axe-core/playwright` WCAG 2.2 AA) | 5 routes + 2 keyboard flows (`0` critical/serious) |
| **L8 Performance** | `qa/perf/k6/` + `qa/perf/lhci/lighthouserc.json` | Catalog HIT `p(95)=11.71ms`, MISS `20.1ms`, Checkout `148.08ms` (`0.00%` err) |
| **L9 SEO** | `qa/tests/seo/` (raw SSR HTML + JSON-LD Zod) | 6 tests (`robots.txt`, `sitemap.xml`, metadata, links) |

> **Note:** Enable GitHub Pages (`Settings → Pages → Source: GitHub Actions`) in the repository so the Allure Report badge URL publishes automatically on pushes to `main`.

## Running Tests Locally

```bash
# Backend L1 + L2 (requires Docker for Testcontainers)
dotnet test apps/api/Torq.slnx

# Frontend lint, typecheck & L1 Vitest
cd apps/web && npm ci && npm run lint && npm run typecheck && npm test

# QA framework typecheck & L3–L9 (against running Docker QA stack)
cd qa && npm ci && npm run typecheck
npm run test:api && npm run test:e2e && npm run test:security && npm run test:a11y && npm run test:seo
```

For pixel-consistent **L5 visual snapshots**, run inside `mcr.microsoft.com/playwright:v1.62.1-noble` using `qa/scripts/docker-forward.js` (see `.github/workflows/ci.yml`).

## Documentation & QA Artifacts (`/docs`)

- **Architecture:** [docs/architecture.md](docs/architecture.md) · [ADR 0001](docs/adr/0001-versioned-redis-cache-and-outbox.md)
- **QA Artifacts:** [Test Plan](docs/test-plan.md) · [Test Strategy (L1–L9)](docs/test-strategy.md) · [Traceability Matrix (RTM)](docs/traceability-matrix.md)
- **Checklists:** [Smoke](docs/checklists/smoke.md) · [Regression](docs/checklists/regression.md) · [OWASP Security](docs/checklists/security-owasp.md) · [WCAG 2.2 AA](docs/checklists/accessibility-wcag.md) · [SEO Audit](docs/checklists/seo-audit.md)
- **Postman:** [Collection](docs/postman/torq.postman_collection.json) · [QA Environment](docs/postman/torq-qa.postman_environment.json)
- **Ops & Reliability:** [Runbook](docs/runbook.md) · [Rollback](docs/rollback.md) · [SLOs](docs/slo.md) · [Security (STRIDE)](docs/security.md)

## Fault Injection Bug Reports (Bilingual EN/UA)

Controlled `QA_FAULT_*` verification scenarios (`ASPNETCORE_ENVIRONMENT=Testing` only) proving the suites detect real defects:

- [#33 — Stale Redis catalog cache after mutation (`QA_FAULT_SKIP_REDIS_INVALIDATION`)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/issues/33)
- [#34 — IDOR/BOLA order & PDF invoice exposure (`QA_FAULT_DISABLE_ORDER_OWNERSHIP`)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/issues/34)
- [#35 — Concurrent checkout overselling / negative stock (`QA_FAULT_ALLOW_NEGATIVE_STOCK`)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/issues/35)
- [#36 — Missing product `alt` text & contrast violation (`QA_FAULT_BREAK_PRODUCT_ALT_AND_CONTRAST`)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/issues/36)
- [#37 — Payment gateway 500 rollback & cart preservation (`QA_FAULT_PAYMENT_GATEWAY_500`)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/issues/37)

## Known Limitations (Honest Tech Debt)
- Rate limiting is currently enforced on `/api/v1/auth/login` (`5 req / 60s`); limits for `/api/v1/orders` and public catalog from TZ Section 12 remain backlog items.
- Lighthouse CI (`qa/perf/lhci/lighthouserc.json`) is configured in `.github/workflows/perf-security.yml` and not run on the local host.
- `qa/` keeps `zod@3.24.2` for parity with `apps/web` (`npm audit` notes an advisory fixed in `zod@4`).
