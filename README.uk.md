# TORQ — Платформа електронної комерції професійних інструментів та обладнання

> **🇬🇧 [English version (README.md)](README.md)**

[![TORQ CI](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/actions/workflows/ci.yml/badge.svg)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/actions/workflows/ci.yml)
[![Allure Report](https://img.shields.io/badge/Allure_Report-GitHub_Pages-FF5722)](https://hyptofon.github.io/Precision-Tools-Workshop-Equipment-Commerce-Platform/)
[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4)](apps/api)
[![Next.js 15](https://img.shields.io/badge/Next.js-15.5-000000)](apps/web)
[![Playwright](https://img.shields.io/badge/Playwright-1.62.1-2EAD33)](qa)

Full-stack платформа на **Clean Architecture** та портфоліо-проєкт **9-рівневого (L1–L9) тестування**: **.NET 9**, **Next.js 15 App Router SSR**, **PostgreSQL 16**, **Redis 7**, **Mailpit** і **Playwright**. Нормативне ТЗ: [TZ.md](TZ.md).

## Швидкий старт (2 команди)

```bash
cp .env.example .env
API_PORT=18080 WEB_PORT=13000 NEXT_PUBLIC_API_URL=http://localhost:18080 \
  docker compose -f docker/docker-compose.qa.yml up -d --build --wait
```

| Сервіс | URL |
| --- | --- |
| Вітрина (Next.js SSR) | `http://localhost:13000` |
| API / Swagger / Scalar | `http://localhost:18080` · `/swagger` · `/scalar/v1` |
| Health (live / ready) | `http://localhost:18080/health/live` · `/health/ready` |
| Mailpit (SMTP `:1025` / UI) | `http://localhost:8025` |

**Тестові акаунти** (пароль: `TorqPassword123!`): `customer@torq.dev`, `customer2@torq.dev`, `admin@torq.dev`.

## Архітектура

```mermaid
flowchart LR
    Client["Браузер / Playwright / k6 / ZAP"] --> Web["Next.js 15 SSR (apps/web)"]
    Client --> Api[".NET 9 WebApi (apps/api)"]
    Web -->|"INTERNAL_API_URL"| Api
    Api --> App["Torq.Application (CQRS / MediatR)"]
    App --> Domain["Torq.Domain (0 зовнішніх залежностей)"]
    Infra["Torq.Infrastructure"] -.-> App
    Infra --> PG[("PostgreSQL 16 (SoT)")]
    Infra --> Redis[("Redis 7 (Версійний кеш)")]
    Infra --> Mailpit["Mailpit (SMTP)"]
```

- **Цілісність транзакцій:** Атомарне списання залишків (`CHECK (stock_quantity >= 0)`), `Idempotency-Key` (`422` при зміні payload / `X-Idempotent-Replay: true`), PDF-інвойси (QuestPDF) та Transactional Outbox для листів.
- **O(1) інвалідація кешу:** `INCR torq:catalog:version` + `DEL torq:product:slug:{slug}` (без `KEYS *`).
- **Безпека:** Короткоживучий JWT у пам'яті + ротація `HttpOnly` refresh-токена з відкликанням сім'ї при повторному використанні (`401 REFRESH_TOKEN_REUSED`), RBAC (`AdminOnly`), перевірка ownership, CSP без `X-Powered-By`, RFC 7807 Problem Details.

## Підтверджені результати тестування (L1–L9)

| Рівень | Набір | Підтвердження |
| --- | --- | --- |
| **L1 Unit** | `Torq.UnitTests` + `apps/web` Vitest | 38 xUnit `[Fact/Theory]` (72 кейси) + 17 Vitest тестів |
| **L2 Integration** | `Torq.IntegrationTests` (Testcontainers PG16/Redis7) | 5 інтеграційних тестів |
| **L3 API / DB / Redis / Email** | `qa/tests/api/` (`Playwright`, `Zod`, `pg`, `ioredis`, Mailpit) | 17 тестів (`api-parallel` + `api-serial`) |
| **L4 Hybrid E2E & Chaos** | `qa/tests/e2e/` (`pdf-parse`, `page.route()` `502`/`3000ms`) | 7 desktop і mobile (`390×844`) тестів |
| **L5 Visual Regression** | `qa/tests/visual/` (Linux Docker `v1.62.1-noble`) | 8 базових знімків (`maxDiffPixelRatio: 0.01`) |
| **L6 Security + DAST** | `qa/tests/security/` + OWASP ZAP Baseline | 11 тестів + ZAP (`86 URLs`, `PASS: 63`, `FAIL-NEW: 0`) |
| **L7 Accessibility** | `qa/tests/a11y/` (`@axe-core/playwright` WCAG 2.2 AA) | 5 сторінок + 2 клавіатурні флоу (`0` critical/serious) |
| **L8 Performance** | `qa/perf/k6/` + `qa/perf/lhci/lighthouserc.json` | Catalog HIT `p(95)=11.71ms`, MISS `20.1ms`, Checkout `148.08ms` (`0.00%` err) |
| **L9 SEO** | `qa/tests/seo/` (чистий SSR HTML + JSON-LD Zod) | 6 тестів (`robots.txt`, `sitemap.xml`, meta, посилання) |

> **Примітка:** Увімкніть GitHub Pages (`Settings → Pages → Source: GitHub Actions`), щоб Allure Report автоматично публікувався після пушу в `main`.

## Документація та артефакти QA (`/docs`)

- **Архітектура:** [docs/architecture.md](docs/architecture.md) · [ADR 0001](docs/adr/0001-versioned-redis-cache-and-outbox.md)
- **QA-артефакти:** [Test Plan](docs/test-plan.md) · [Test Strategy (L1–L9)](docs/test-strategy.md) · [Traceability Matrix (RTM)](docs/traceability-matrix.md)
- **Чеклісти:** [Smoke](docs/checklists/smoke.md) · [Regression](docs/checklists/regression.md) · [OWASP Security](docs/checklists/security-owasp.md) · [WCAG 2.2 AA](docs/checklists/accessibility-wcag.md) · [SEO Audit](docs/checklists/seo-audit.md)
- **Postman:** [Колекція](docs/postman/torq.postman_collection.json) · [Середовище QA](docs/postman/torq-qa.postman_environment.json)
- **Операційна документація:** [Runbook](docs/runbook.md) · [Rollback](docs/rollback.md) · [SLOs](docs/slo.md) · [Security (STRIDE)](docs/security.md)

## Двомовні баг-репорти Fault Injection

Контрольовані сценарії `QA_FAULT_*` (лише `ASPNETCORE_ENVIRONMENT=Testing`):

- [#33 — Застарілий кеш Redis після оновлення товару (`QA_FAULT_SKIP_REDIS_INVALIDATION`)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/issues/33)
- [#34 — IDOR/BOLA доступ до чужого замовлення та PDF (`QA_FAULT_DISABLE_ORDER_OWNERSHIP`)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/issues/34)
- [#35 — Overselling / від'ємний залишок (`QA_FAULT_ALLOW_NEGATIVE_STOCK`)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/issues/35)
- [#36 — Відсутній `alt` і порушення контрасту WCAG (`QA_FAULT_BREAK_PRODUCT_ALT_AND_CONTRAST`)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/issues/36)
- [#37 — Відкат при 500 від платіжного шлюзу (`QA_FAULT_PAYMENT_GATEWAY_500`)](https://github.com/Hyptofon/Precision-Tools-Workshop-Equipment-Commerce-Platform/issues/37)

## Відомі обмеження (чесний техборг)
- Rate limiting реалізовано для `/api/v1/auth/login` (`5 req / 60s`); ліміти для `/api/v1/orders` і публічного каталогу з розділу 12 ТЗ залишаються в беклозі.
- Lighthouse CI налаштовано в `.github/workflows/perf-security.yml` і не запускається локально на хості.
- `qa/` залишається на `zod@3.24.2` для паритету з `apps/web` (`npm audit` показує попередження, виправлене у `zod@4`).
