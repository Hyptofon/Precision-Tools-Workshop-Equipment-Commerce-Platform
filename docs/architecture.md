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

- **`Torq.Domain`** — pure entities (`Entities/{Identity,Catalog,Commerce,Platform}/`), enums, `TorqCacheKeys`, `TorqErrorCodes`, `OrderPricingCalculator`, `OrderStateMachine`, and pure domain exceptions (no HTTP codes, no EF Core, no Redis).
- **`Torq.Application`** — vertical slices (`Features/<Feature>/<UseCase>/` with separate Command/Query, Validator, Handler files), grouped exceptions (`Common/Exceptions/{Auth,Resources,External}/`), and focused ports (`Common/Interfaces/`).
- **`Torq.Infrastructure`** — EF Core PostgreSQL mappings (`Persistence/Configurations/`, one file per entity), Redis cache & rate limiter with graceful fallback, BCrypt/JWT services, deterministic seeder, and testing resetter.
- **`Torq.WebApi`** — ultra-thin controllers, modular startup extensions (`Modules/`), `Auth/` cookie/claim helpers, `Filters/`, `Middleware/` (RFC 7807 Problem Details + security headers + `X-Trace-Id`), Swagger (`/swagger`), and Scalar UI (`/scalar/v1`).

## 2. Redis Cache-Aside & Versioned Namespace

Rather than blocking Redis with `KEYS *` scans during invalidation, catalog list and facet keys embed `torq:catalog:version`:

```text
torq:catalog:version                      -> persisted integer counter
torq:catalog:v{ver}:list:{sha256(query)}  -> TTL 5 min
torq:catalog:facets:v{ver}:categories     -> TTL 15 min
torq:catalog:facets:v{ver}:brands         -> TTL 15 min
torq:product:slug:{slug}                  -> TTL 10 min
```

- Reads return `X-Cache: MISS` (loaded from PG), `HIT` (served from Redis), or `BYPASS` (Redis unavailable / timeout > `150 ms` — graceful degradation).
- Mutations (admin product update or successful checkout) execute `INCR torq:catalog:version` (O(1)) and `DEL torq:product:slug:{slug}`; old versioned list keys expire automatically via TTL.

## 3. Refresh Token Rotation & Reuse Detection

- Access tokens are short-lived `HS256` JWTs (`15 min`).
- Refresh tokens are opaque random secrets (`7 days`), stored in PostgreSQL as SHA-256 hashes inside `refresh_tokens` with a shared `token_family_id`, delivered via `HttpOnly; SameSite=Lax` cookie (`Secure` outside Dev/Testing).
- Every refresh revokes the spent token and issues a replacement in the same family. Presenting a previously revoked token triggers **reuse detection** and revokes the entire token family immediately.

## 4. Environment Isolation (`Testing` vs `Production`)

- `POST /api/v1/testing/reset`, Redis `AllowAdmin`, `X-Test-Client-Ip` rate-limit key overrides, and `QA_FAULT_INJECTION_*` flags are **enabled exclusively when `ASPNETCORE_ENVIRONMENT=Testing`** and stay unregistered/disabled in `Production`.
