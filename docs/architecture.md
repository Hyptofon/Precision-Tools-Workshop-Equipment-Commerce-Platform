# TORQ Architecture Overview

Concise engineering reference for how **TORQ — Precision Tools & Workshop Equipment Commerce Platform** is structured. Authoritative requirements live in [TZ.md](../TZ.md).

## 1. Clean Architecture & Docker Topology

```mermaid
flowchart LR
    Client["Browser / Playwright / k6 / ZAP"] --> Web["Next.js 15 SSR (apps/web)"]
    Client --> Api[".NET 9 WebApi (Torq.WebApi)"]
    Web -->|"INTERNAL_API_URL"| Api
    Api --> App["Torq.Application (CQRS / MediatR)"]
    App --> Domain["Torq.Domain (0 external deps)"]
    Infra["Torq.Infrastructure"] -.->|"implements ports"| App
    Infra --> PG[("PostgreSQL 16 (Source of Truth)")]
    Infra --> Redis[("Redis 7 (Cache & Rate Limits)")]
    Infra --> Mailpit["Mailpit (Dev/QA SMTP)"]
```

- **`Torq.Domain`** — pure entities (`Entities/{Identity,Catalog,Commerce,Platform}/`), enums, `TorqCacheKeys`, `TorqErrorCodes`, `OrderPricingCalculator` (single money-rounding authority), `OrderStateMachine`, and pure domain exceptions (zero HTTP status codes, zero external packages).
- **`Torq.Application`** — vertical slices (`Features/<Feature>/<UseCase>/` with separate Command/Query, Validator, Handler files), grouped exceptions (`Common/Exceptions/{Auth,Resources,External}/`), and focused ports (`Common/Interfaces/`).
- **`Torq.Infrastructure`** — EF Core PostgreSQL mappings (`Persistence/Configurations/`, one file per entity), Redis cache & rate limiter with graceful fallback, BCrypt/JWT services, deterministic seeder, and testing resetter.
- **`Torq.WebApi`** — ultra-thin controllers with full XML docs (feeding `/swagger` and `/scalar/v1`), modular startup extensions (`Modules/`), `Auth/` cookie/claim helpers, `Filters/`, and `Middleware/` (RFC 7807 Problem Details + security headers + `X-Trace-Id`).

## 2. Redis Cache-Aside & Versioned Namespace

Rather than blocking Redis with `KEYS *` scans during invalidation, catalog list and facet keys embed `torq:catalog:version`:

```text
torq:catalog:version                      -> persisted integer counter
torq:catalog:v{ver}:list:{sha256(query)}  -> TTL in ListProductsQueryHandler
torq:catalog:facets:v{ver}:categories     -> TTL in ListCategoriesQueryHandler
torq:catalog:facets:v{ver}:brands         -> TTL in ListBrandsQueryHandler
torq:product:slug:{slug}                  -> TTL in GetProductBySlugQueryHandler
```

- Reads return `X-Cache: MISS` (loaded from PG), `HIT` (served from Redis), or `BYPASS` (Redis unavailable or exceeds `RedisCacheService.OperationTimeout`; connection-level ceiling is `SyncTimeout` configured in `Torq.Infrastructure/DependencyInjection.cs`).
- Mutations (admin product update or successful checkout) execute `INCR torq:catalog:version` (O(1)) and `DEL torq:product:slug:{slug}`; old versioned list keys expire automatically via TTL.

## 3. Refresh Token Rotation & Reuse Detection

- Access tokens are short-lived `HS256` JWTs (lifetime configured via `JwtSettings.AccessTokenMinutes`).
- Refresh tokens are opaque random secrets stored in PostgreSQL as SHA-256 hashes inside `refresh_tokens` with a shared `token_family_id`, delivered via `HttpOnly; SameSite=Lax` cookie (`Secure` outside Dev/Testing).
- Every refresh revokes the spent token and issues a replacement in the same family. Presenting a previously revoked token triggers **reuse detection** in `RefreshTokenCommandHandler`, revokes the entire token family immediately, and returns `401` with `errorCode: REFRESH_TOKEN_REUSED`.

## 4. Transactional Checkout, Idempotency & Outbox Email

```text
POST /api/v1/orders (Header: Idempotency-Key)
  1. Missing key -> 422 IDEMPOTENCY_KEY_MISSING; same key + different payload hash -> 422 IDEMPOTENCY_PAYLOAD_MISMATCH
  2. Identical replay -> returns saved response (X-Idempotent-Replay: true) without double-deducting stock
  3. ReadCommitted DB transaction:
       UPDATE products SET stock_quantity = stock_quantity - @qty, version = version + 1
       WHERE id = @id AND stock_quantity >= @qty AND is_active = true
     (0 rows -> rollback + 409 INSUFFICIENT_STOCK)
  4. Charge IPaymentGateway (failure -> rollback; stock & cart preserved)
  5. Persist Order + OrderItems snapshots + OutboxMessage("OrderConfirmed") + IdempotencyRecord + clear cart -> Commit
  6. Post-commit Redis invalidation: INCR torq:catalog:version + DEL torq:product:slug:{slug}
  7. OutboxEmailWorker polls pending rows and delivers HTML+Text email via MailKit SMTP (Mailpit in Dev/QA)
```

PDF invoices (`GET /api/v1/orders/{orderId}/invoice`) are rendered on demand by `QuestPdfInvoiceGenerator` behind the same ownership guard as `GetOrderByIdAsync`.

## 5. Admin Backoffice, Optimistic Concurrency & Audit Trail

All `/api/v1/admin/*` endpoints require `[Authorize(Policy = "AdminOnly")]` (`401` unauthenticated, `403` for `customer`).

- **Products (`POST /products`, `PUT /products/{id}`, `DELETE /products/{id}`):**
  - Enforces unique `sku` and `slug` (`409 CONCURRENCY_CONFLICT`), validates `categoryId`/`brandId` existence (`404 RESOURCE_NOT_FOUND`).
  - Updates require `expectedVersion`; stale versions return `409 CONCURRENCY_CONFLICT`.
  - Delete performs soft-deactivation (`is_active = false`).
  - Every mutation writes an immutable `audit_events` row (`product.created`, `product.updated`, `product.deactivated`) and invalidates Redis (`INCR torq:catalog:version` + `DEL torq:product:slug:{slug}`) post-commit.
- **Orders (`GET /orders`, `PATCH /orders/{id}/status`):**
  - Lifecycle transitions are validated by `OrderStateMachine` (invalid transitions return `400`).
  - Transitioning to `cancelled` atomically restores `stock_quantity` in PostgreSQL inside the same `ReadCommitted` transaction and invalidates Redis for restored slugs.
  - Transitioning to `shipped` or `cancelled` queues an `OrderStatusUpdated` outbox message picked up by `OutboxEmailWorker`.
- **Audit Logs (`GET /audit-logs`):**
  - Paginated, newest-first view of `audit_events`.

## 6. Next.js 15 SSR Storefront & SEO (`apps/web`)

Public storefront routes (`/`, `/catalog`, `/products/[slug]`) are implemented as **Server Components** under `apps/web/src/app/` with `dynamic = "force-dynamic"` so initial HTML always contains full product data, prices, stock status, and links before client JavaScript executes.

- **Environment Split (`src/lib/env.ts`):**
  - `getApiBaseUrl()` resolves `INTERNAL_API_URL` (`http://api:8080`) on the server inside Docker and `NEXT_PUBLIC_API_URL` (`http://localhost:18080` locally) in the browser.
  - `getSiteUrl()` resolves `NEXT_PUBLIC_SITE_URL` for canonical URLs, OpenGraph, `/robots.txt`, and `/sitemap.xml`.
- **Feature-Sliced Catalog Module (`src/features/catalog/`):**
  - `types.ts` — DTOs and `CatalogApiService` DIP interface; `constants.ts` — sort options.
  - `schemas.ts` — Zod validation of API responses (`productSummarySchema`, `productDetailSchema`, `pagedProductsSchema`, `catalogFacetListSchema`).
  - `api.ts` — `CatalogApiService` implementation over `src/lib/http/apiClient.ts` (`cache: "no-store"`).
  - `queryParams.ts` — `parseCatalogSearchParams` and `buildCatalogQueryString` (currency formatting lives in `src/lib/formatters/currency.ts`).
  - `seo.ts` — `buildProductTitle`, `buildProductDescription`, and `buildProductJsonLd` (`schema.org/Product`).
  - `components/` — single-component-per-file presentation (`StockBadge`, `ProductCard`, `CatalogFilters`, `CatalogSearchInput`, `CatalogSortSelect`, `CatalogFacetGroup`, `CatalogPriceRangeFilter`, `CatalogPagination`, `CatalogEmptyState`, `ProductDetailView`, `ProductBreadcrumbs`, `ProductPurchasePanel`, `ProductSpecifications`, `CatalogErrorBanner`).
- **Feature-Sliced Auth & Session Module (`src/features/auth/`):**
  - Routes: `/login` and `/register` (marked `robots: { index: false, follow: false }`, wrapped in `<Suspense>`).
  - Session storage: short-lived JWT access token is held **strictly in memory** inside `AuthProvider`; session reload uses the `HttpOnly; SameSite=Lax` refresh cookie (`credentials: "include"` via `authApi.refresh()`). `didBootstrap` ref prevents double-refresh under React Strict Mode.
  - Validation & UX: `registerFormSchema` mirrors `RegisterCommandValidator`; `evaluatePasswordRules` feeds `PasswordRulesChecklist` (`aria-live="polite"`, linked via `aria-describedby`).
  - Errors & security: `parseProblemDetails` extracts RFC 7807 `errorCode`, `detail`, and `errors`, plus `Retry-After` on `429 RATE_LIMIT_EXCEEDED`; `getSafeRedirectPath` blocks open redirects (`//`, external URLs).
  - Header chrome: `HeaderAuthActions` renders login link when signed out, role-aware account/admin link + logout button when signed in.
- **Feature-Sliced Cart & Checkout Modules (`src/features/cart/`, `src/features/checkout/`):**
  - Routes: `/cart` and `/checkout` (marked `robots: { index: false, follow: false }`).
  - `CartProvider` synchronizes the authenticated server-side cart with the in-memory JWT session; `HeaderCartLink` displays the live item count badge; `AddToCartControls` wires `/products/[slug]` to `POST /api/v1/cart/items` with stock-capped quantity selection.
  - `useCheckoutForm` mirrors `CheckoutCommandValidator` via Zod, guards against double-click with `isSubmitting`, sends a stable `Idempotency-Key` header per identical payload, and preserves the cart on `409 INSUFFICIENT_STOCK` / `502 PAYMENT_FAILED` / network failures.
  - On `201 Created`, `CheckoutConfirmation` displays the order number, immutable line items, payment reference, and clears local cart state.
- **Feature-Sliced Orders Module (`src/features/orders/`):**
  - Routes: `/account/orders` and `/account/orders/[orderId]` (marked `robots: { index: false, follow: false }`).
  - Uses `ordersApi` (`OrdersApiService` DIP interface) over `requestJson` (`GET /api/v1/orders`, `GET /api/v1/orders/{id}`) and `src/lib/http/requestBlob.ts` (`GET /api/v1/orders/{id}/invoice` authenticated PDF download with RFC 7807 error parsing and `ObjectURL` cleanup).
  - Reuses `orderDetailSchema` from `features/checkout/schemas.ts`; `OrderStatusBadge` pairs semantic color with localized Ukrainian text for every `OrderStatus`.
- **Feature-Sliced Admin Backoffice Module (`src/features/admin/`):**
  - Route: `/admin` (marked `robots: { index: false, follow: false }`). UX guard (`AdminGuard`) hides content for guests/customers; server strictly enforces `[Authorize(Policy = "AdminOnly")]`.
  - Uses `adminApi` (`AdminApiService` DIP interface) over `requestJson` for product CRUD (`POST`, `PUT` with `expectedVersion` optimistic concurrency + `409 CONCURRENCY_CONFLICT` feedback, `DELETE` soft-deactivate), paginated orders with `ORDER_ALLOWED_TRANSITIONS` mirroring `OrderStateMachine`, and paginated immutable `audit_events`.
  - Reuses `OrderStatusBadge`, `FormField`, `formatPriceUah`, `formatDateTimeUk`, and `catalogApiService` for loading active products and category/brand facets.
- **SEO & Accessibility:**
  - `/robots.txt` (`app/robots.ts`) disallows `/admin`, `/checkout`, `/account`, and `/api`.
  - `/sitemap.xml` (`app/sitemap.ts`) dynamically lists `/`, `/catalog`, active categories, and active products.
  - Product detail JSON-LD escapes `<` as `\u003c` to prevent inline script breakout.
  - Local SVG assets in `public/images/products/` back all seeded products with explicit `width`/`height` (`640×480`) and meaningful `alt` text.
  - Filters use a native `<form method="get" action="/catalog">` so search, multi-facet filters, sorting, and pagination work with keyboard navigation and zero client JS.

## 7. Environment Isolation & QA Fault Injection

When `ASPNETCORE_ENVIRONMENT=Testing`, the following QA harness hooks are enabled; outside `Testing`, they are **unregistered or forced `false`** in DI and routing:

- `POST /api/v1/testing/reset` and `ITestStateResetter` DI registration (requires Redis `AllowAdmin = true`).
- `X-Test-Client-Ip` rate-limit key override in `LoginRateLimitFilter`.
- `FaultInjectionOptions` (`QA_FAULT_SKIP_REDIS_INVALIDATION`, `QA_FAULT_DISABLE_ORDER_OWNERSHIP`, `QA_FAULT_ALLOW_NEGATIVE_STOCK`, `QA_FAULT_BREAK_PRODUCT_ALT_AND_CONTRAST`, `QA_FAULT_PAYMENT_GATEWAY_500`) — used solely on dedicated verification runs to confirm automated tests catch real defects.

## 8. Phase 2 Automated Testing Topology (L1–L2)

- **`apps/api/tests/Torq.UnitTests` (L1):** `xUnit` + `FluentAssertions` 7.x + `NSubstitute` covering `Torq.Domain` invariants (`OrderPricingCalculator`, `OrderStateMachine`, `Product`, `Order`, `RefreshToken`) and `Torq.Application` validators/handlers (`RegisterCommandValidator`, `CheckoutCommandValidator`, `ListProductsQueryValidator`, `CreateProductCommandValidator`, `UpdateOrderStatusCommandValidator`, `RefreshTokenCommandHandler`).
- **`apps/web/tests/unit` (L1):** `Vitest` + `jsdom` + `@testing-library/react` covering `formatPriceUah`, `parseProblemDetails`, `getSafeRedirectPath`, `evaluatePasswordRules`, Zod form schemas, `catalog/queryParams`, and `OrderStatusBadge`.
- **`apps/api/tests/Torq.IntegrationTests` (L2, `[Trait("Category", "Integration")]`):** `WebApplicationFactory<Program>` + `Testcontainers` (`postgres:16-alpine`, `redis:7-alpine`) via shared `TorqApiFactory` collection fixture. Verifies versioned Redis cache invalidation on checkout, atomic stock deduction concurrency (`[201, 409]`, stock never negative), `Idempotency-Key` replay/mismatch (`X-Idempotent-Replay: true` / `422`), admin cancellation stock restore, and refresh token reuse family revocation (`401 REFRESH_TOKEN_REUSED`).

## 9. Phase 3 Automated Testing Topology (L3 — `qa/`)

- **Framework & Layout (`qa/`):** Playwright Test + TypeScript (`strict: true`, `noUncheckedIndexedAccess: true`), `Zod` contract validation, `pg` (PostgreSQL 16), `ioredis` (Redis 7), and Mailpit HTTP API client with bounded deterministic polling (zero `waitForTimeout()`).
- **Environment Reset & Project Isolation:**
  - `globalSetup.ts` calls `POST /api/v1/testing/reset` exactly once per run (never inside individual parallel tests).
  - `api-parallel` project runs isolated tests using unique generated users, idempotency keys, and `X-Test-Client-Ip` headers so `429` rate-limit tests never collide.
  - `api-serial` project (`workers: 1`) runs global catalog cache (`X-Cache: MISS -> HIT`), Redis namespace versioning (`torq:catalog:version`), admin product lifecycle (`audit_events` + `expectedVersion` concurrency), and `stock = 1` oversell/cancel-restore invariants.
- **Shared Modules (`qa/src/`):** `config/env.ts`, `schemas/{auth,catalog,commerce,problemDetails}.schema.ts`, `clients/{pg,redis,mailpit}Client.ts`, `api/torqApi.ts`, `utils/testData.ts`, and `fixtures/qaFixtures.ts`.

## 10. Phase 4 Automated Testing Topology (L4, L5, L7, L9 — `qa/`)

- **Playwright Alignment:** `@playwright/test` upgraded to `1.62.1` (resolves `GHSA-7mvr-c777-76hp` and matches `mcr.microsoft.com/playwright:v1.62.1-noble` exactly for pixel-consistent Linux Docker runs). Added `@axe-core/playwright` (`4.14.1`) and pure-JS `pdf-parse` (`1.1.1`).
- **Docker Localhost Forwarder (`qa/scripts/docker-forward.js`):** Lightweight Node TCP forwarder (`127.0.0.1:{13000,18080,5432,6379,8025} -> host.docker.internal:*`) so containerized Chromium runs against the exact same `http://localhost:13000` / `http://localhost:18080` origin, CORS, and cookies as a host browser without widening API CORS or mocking auth.
- **Test Levels & Projects (`qa/playwright.config.ts`):**
  - **L4 (`e2e-desktop` `1440×900`, `e2e-mobile` `390×844`):** Semantic Page Objects (`qa/src/pages/`), hybrid API register/setup + UI checkout + real browser PDF invoice download verified via `pdf-parse`, Admin API live price update reflected via Redis invalidation, `page.route()` chaos (`502 PAYMENT_FAILED` preserving cart, `3000ms` latency verifying disabled submit guard, empty cart state), unauthenticated `/account/orders` & `/admin` guards, and mobile `390×844` horizontal overflow / touch target checks.
  - **L5 (`visual-desktop` `1440×900`, `visual-mobile` `390×844`):** 8 full-page baselines (`/`, `/catalog?sort=name_asc`, `/products/knipex-cobra-250` with dynamic stock masked, `/login`) stored under `qa/tests/__snapshots__/{visual-desktop,visual-mobile}/`, `maxDiffPixelRatio: 0.01`, `animations: 'disabled'`, waiting for header session hydration and `document.fonts.ready`.
  - **L7 (`a11y`):** `@axe-core/playwright` WCAG 2.2 AA scans (`wcag2a`, `wcag2aa`, `wcag21aa`, `wcag22aa`) on 5 pages (`/`, `/catalog`, `/products/knipex-cobra-250`, `/login`, `/register`) attaching full violation JSON and failing on `critical`/`serious`, plus Skip Link and Login `Tab`/`Enter` keyboard flows.
  - **L9 (`seo`):** Raw SSR HTML checks without JS (`<title>`, meta description, canonical, OG tags, single `<h1>`, non-empty image `alt`), Zod validation of `Product` JSON-LD (`qa/src/schemas/seo.schema.ts`), `robots.txt` / `sitemap.xml` verification, and zero broken internal links (`HTTP < 400`).
- **Known Seed Variance:** Default `/catalog` sort (`CreatedAt DESC`) can swap seeded cards after `POST /api/v1/testing/reset` because rows are inserted with per-row `UtcNow`; L5 visual baseline uses deterministic `/catalog?sort=name_asc` until deterministic seed timestamps are added.

## 11. Phase 5 Automated Testing Topology (L6 Security, ZAP & L8 Performance)

- **L6 OWASP Security Suite (`qa/tests/security/`, project `security`):**
  - `owasp-api-security.spec.ts` (9 tests): IDOR/BOLA cross-user access to orders & PDF invoices (`403 FORBIDDEN`, zero data leak), RBAC on `/api/v1/admin/*` (`401`/`403`), JWT tampering / unsigned `alg: none` / malformed tokens (`401`), mass assignment & client-supplied price/total/currency ignored on register/checkout, SQLi safety verified against real PostgreSQL row counts, API4 pagination & price-range limits (`400 VALIDATION_ERROR`), brute-force login `429 RATE_LIMIT_EXCEEDED` + `Retry-After` (isolated `X-Test-Client-Ip`), baseline security headers on both API and Web, and RFC 7807 Problem Details with zero stack-trace/SQL leakage.
  - `web-security.spec.ts` (2 tests): reflected XSS payload safely escaped on `/catalog` with zero script execution, and raw `Product` JSON-LD escapes `<` (`</script` absent).
- **Web Security Hardening (`apps/web/next.config.ts`):** Aligned `Content-Security-Policy` (`default-src 'self'`, `base-uri 'self'`, `form-action 'self'`, `img-src 'self' data: https:`, `script-src/style-src 'self' 'unsafe-inline'`, `connect-src 'self' <NEXT_PUBLIC_API_URL origin>`, `frame-ancestors 'none'`) and disabled `X-Powered-By` (`poweredByHeader: false`) following OWASP ZAP findings.
- **OWASP ZAP Baseline (`docker/docker-compose.qa.yml --profile security`):** Scanned `86 URLs` on `http://web:3000` → **`PASS: 63`**, **`FAIL-NEW: 0`**, **`WARN-NEW: 5`** (addressed `10037` `X-Powered-By` and `10055` CSP fallback directives; remaining baseline warnings are static asset caching `10049`, query reflection heuristic `10031`, and optional `COEP` `90004`).
- **L8 Performance (`qa/perf/`):**
  - `k6/catalog-load.js` (`50 VUs` Redis HIT + `10 VUs` PG MISS, `20s`, `511 req/s`, `0.00%` error rate): Redis HIT **`p(95) = 11.71 ms`** (`< 100 ms`), PG MISS **`p(95) = 20.1 ms`** (`< 250 ms`).
  - `k6/checkout-load.js` (`10 VUs × 2`, `20` real transactional orders, `0.00%` error rate): **`p(95) = 148.08 ms`** (`< 450 ms`).
  - `lhci/lighthouserc.json`: Lighthouse CI config for `/`, `/catalog`, `/products/knipex-cobra-250` (`perf >= 0.85`, `a11y >= 0.95`, `best-practices >= 0.90`, `seo >= 0.95`, `LCP < 2500ms`, `CLS < 0.1`, `TBT < 200ms`). Not executed locally because `lhci` is not installed on host (wired for CI / Phase 6).
- **Known Scope Gap (Honest Tech Debt):** Rate limiting in v1 is enforced on `/api/v1/auth/login` (`LoginRateLimitFilter`, `5 req / 60s`); TZ Section 12 limits for `/api/v1/orders` (`10 req / 60s`) and public catalog (`120 req / 60s`) are not yet implemented.

## 12. Phase 6 CI/CD, Allure Reporting & Ops Documentation

- **GitHub Actions CI (`.github/workflows/ci.yml`):**
  - `api`: .NET 9 restore, Release build, `Torq.UnitTests`, and `Torq.IntegrationTests` (Testcontainers PG16/Redis7).
  - `web`: `npm ci`, ESLint, `tsc --noEmit`, Vitest unit suite, and production Next.js build.
  - `qa-e2e`: boots `docker/docker-compose.qa.yml`, runs full Playwright L3–L9 suite inside `mcr.microsoft.com/playwright:v1.62.1-noble` (using `qa/scripts/docker-forward.js`), uploads `playwright-report` and `allure-results` artifacts.
  - `allure-pages`: on pushes to `main`, generates Allure HTML via `allure-commandline` and deploys to GitHub Pages.
- **Manual Security & Performance Workflow (`.github/workflows/perf-security.yml`):** On-demand `workflow_dispatch` job running OWASP ZAP Baseline, `k6` (`catalog-load.js`, `checkout-load.js`), and Lighthouse CI (`qa/perf/lhci/lighthouserc.json`).
- **Allure Integration (`qa/playwright.config.ts`):** Added `allure-playwright@3.17.0` alongside HTML/list reporters, outputting to git-ignored `qa/allure-results/`.
- **Manual QA & Ops Artifacts (`/docs`):** `test-plan.md`, `test-strategy.md`, `traceability-matrix.md`, `checklists/*`, `postman/*`, `runbook.md`, `rollback.md`, `slo.md`, `security.md`, and `adr/0001-versioned-redis-cache-and-outbox.md`.
