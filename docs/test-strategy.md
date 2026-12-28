# TORQ — L1–L9 Test Strategy

Authoritative requirements: [TZ.md](../TZ.md) Sections 16–18.

```mermaid
flowchart TB
    L9["L9 SEO (SSR HTML, JSON-LD Zod, robots/sitemap)"]
    L8["L8 Performance (k6 50 VUs + Lighthouse CI)"]
    L7["L7 Accessibility (axe-core WCAG 2.2 AA + Keyboard)"]
    L6["L6 Security (OWASP API Top 10 + ZAP Baseline)"]
    L5["L5 Visual Regression (Linux Docker 1440px / 390px)"]
    L4["L4 Hybrid E2E + Chaos + PDF Parsing"]
    L3["L3 API + Zod + PostgreSQL + Redis + Mailpit"]
    L2["L2 Integration (WebApplicationFactory + Testcontainers)"]
    L1["L1 Unit (xUnit + Vitest/RTL)"]
    L1 --> L2 --> L3 --> L4 --> L5 --> L6 --> L7 --> L8 --> L9
```

## Level Breakdown

| Level | Suite Path | Tools | Count / Evidence |
| --- | --- | --- | --- |
| **L1** | `apps/api/tests/Torq.UnitTests`, `apps/web/tests/unit` | `xUnit`, `FluentAssertions`, `NSubstitute`, `Vitest`, `RTL` | 38 xUnit `[Fact/Theory]` (72 cases) + 17 Vitest |
| **L2** | `apps/api/tests/Torq.IntegrationTests` | `WebApplicationFactory`, `Testcontainers` (PG16, Redis7) | 5 integration tests |
| **L3** | `qa/tests/api/` (`api-parallel`, `api-serial`) | `Playwright API`, `Zod`, `pg`, `ioredis`, `Mailpit` | 17 API/DB/Redis/Email tests |
| **L4** | `qa/tests/e2e/` (`e2e-desktop`, `e2e-mobile`) | `Playwright TS`, `pdf-parse`, `page.route()` chaos | 7 E2E/Chaos/PDF/Mobile tests |
| **L5** | `qa/tests/visual/` (`visual-desktop`, `visual-mobile`) | `mcr.microsoft.com/playwright:v1.62.1-noble` | 8 snapshots (`maxDiffPixelRatio: 0.01`) |
| **L6** | `qa/tests/security/` + `zap` profile | `Playwright Security`, `OWASP ZAP Baseline` | 11 security tests + ZAP (`86 URLs`, `0 FAIL-NEW`) |
| **L7** | `qa/tests/a11y/` | `@axe-core/playwright` (`wcag2a/aa/21aa/22aa`) | 5 scanned routes + 2 keyboard flows |
| **L8** | `qa/perf/k6/`, `qa/perf/lhci/lighthouserc.json` | `grafana/k6:latest`, `Lighthouse CI` | Catalog (`p95 11.71ms` HIT / `20.1ms` MISS), Checkout (`p95 148.08ms`); LHCI CI-ready |
| **L9** | `qa/tests/seo/` | `Playwright SSR`, `Zod` JSON-LD | 6 SEO tests |

## Anti-Flaky & Isolation Rules
- Zero `waitForTimeout()` calls; rely on web-first assertions and bounded polling (Mailpit up to 10s).
- `globalSetup.ts` calls `POST /api/v1/testing/reset` once per run.
- Global catalog/Redis/`stock=1` mutations run in `api-serial` (`workers: 1`).
- Isolated `X-Test-Client-Ip` header prevents rate-limit collisions in `api-parallel` and `security`.
- Visual snapshots execute exclusively in Linux Docker (`qa/scripts/docker-forward.js` preserves exact `localhost` origin).
- Fault Injection flags (`QA_FAULT_*`, `Testing` env only) prove tests fail on real bugs — tracked as 5 bilingual GitHub Issues linked from [README.md](../README.md).
