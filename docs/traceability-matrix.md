# TORQ — Requirements Traceability Matrix (RTM)

Maps core requirements from [TZ.md](../TZ.md) to implemented automated test suites.

| ID | Requirement | Level(s) | Automated Test File(s) |
| --- | --- | --- | --- |
| **AUTH-01** | Register ignores client roles, hashes password (BCrypt), enforces email/password policy | L1, L3, L6 | `RegisterCommandValidatorTests.cs`, `auth.parallel.spec.ts`, `owasp-api-security.spec.ts` |
| **AUTH-02** | JWT access token + `HttpOnly` refresh rotation; reuse revokes entire family (`401 REFRESH_TOKEN_REUSED`) | L1, L2, L3 | `RefreshTokenTests.cs`, `RefreshTokenCommandHandlerTests.cs`, `AuthRefreshReuseIntegrationTests.cs`, `auth.parallel.spec.ts` |
| **AUTH-03** | Login brute-force protection (`429 RATE_LIMIT_EXCEEDED` + `Retry-After`) | L3, L6 | `auth.parallel.spec.ts`, `owasp-api-security.spec.ts` |
| **CAT-01** | Public catalog filtering, sorting, pagination & `X-Cache: MISS -> HIT` | L1, L2, L3 | `ListProductsQueryValidatorTests.cs`, `CatalogCacheIntegrationTests.cs`, `catalog.serial.spec.ts` |
| **CAT-02** | O(1) Redis namespace versioning (`INCR torq:catalog:version`) on mutation | L2, L3, L4 | `CatalogCacheIntegrationTests.cs`, `catalog.serial.spec.ts`, `purchase-and-pdf.spec.ts` |
| **CART-01** | Authenticated cart add/update/remove, live badge, server-derived pricing | L3, L4 | `orders.parallel.spec.ts`, `purchase-and-pdf.spec.ts` |
| **CHK-01** | Pricing authority (VAT 20%, free shipping `>= 5000 UAH`, `AwayFromZero`) | L1, L3, L6 | `OrderPricingCalculatorTests.cs`, `orders.parallel.spec.ts`, `owasp-api-security.spec.ts` |
| **CHK-02** | `Idempotency-Key` replay (`X-Idempotent-Replay: true`) & mismatch (`422`) | L2, L3 | `CheckoutConcurrencyAndIdempotencyTests.cs`, `orders.parallel.spec.ts` |
| **CHK-03** | Atomic stock deduction prevents overselling (`stock >= 0`) | L1, L2, L3 | `ProductTests.cs`, `CheckoutConcurrencyAndIdempotencyTests.cs`, `inventory-and-admin.serial.spec.ts` |
| **CHK-04** | PDF invoice generation (`QuestPDF`) verified via `pdf-parse` | L4 | `purchase-and-pdf.spec.ts` |
| **OUT-01** | Transactional Outbox email delivered to Mailpit | L3 | `orders.parallel.spec.ts` |
| **ADM-01** | RBAC (`AdminOnly`), optimistic concurrency (`expectedVersion`), soft-deactivate, `audit_events` | L1, L3, L6 | `CreateProductCommandValidatorTests.cs`, `inventory-and-admin.serial.spec.ts`, `owasp-api-security.spec.ts` |
| **ADM-02** | `OrderStateMachine` transitions & cancel atomically restores stock | L1, L2, L3 | `OrderStateMachineTests.cs`, `CheckoutConcurrencyAndIdempotencyTests.cs`, `inventory-and-admin.serial.spec.ts` |
| **SEC-01** | IDOR/BOLA (`403`), JWT tampering (`401`), SQLi, XSS, CSP, zero stack-trace leakage | L6 | `owasp-api-security.spec.ts`, `web-security.spec.ts`, OWASP ZAP baseline |
| **UI-01** | Chaos resilience (`502` keeps cart, `3000ms` submit disabled, empty states), mobile `390×844` | L4, L5 | `chaos-resilience.spec.ts`, `mobile-catalog-flow.mobile.spec.ts`, `storefront.visual.spec.ts` |
| **A11Y-01** | WCAG 2.2 AA (`axe-core`) & keyboard flows (`Skip Link`, `Tab`/`Enter`) | L7 | `wcag-audit.spec.ts`, `keyboard-flows.spec.ts` |
| **SEO-01** | Raw SSR HTML, metadata, canonical, OG, `Product` JSON-LD, `robots.txt`, `sitemap.xml` | L9 | `ssr-seo.spec.ts` |
| **PERF-01** | k6 `p(95)` targets & Lighthouse CI thresholds | L8 | `qa/perf/k6/catalog-load.js`, `qa/perf/k6/checkout-load.js`, `qa/perf/lhci/lighthouserc.json` |
