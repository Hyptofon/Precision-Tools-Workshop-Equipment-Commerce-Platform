# TORQ — Service Level Objectives (SLOs)

Aligned with [TZ.md](../TZ.md) Section 14 and verified via `qa/perf/k6/` & `qa/perf/lhci/lighthouserc.json`.

| Service / Journey | SLI | Target | Error Budget (30d) | Last Measured Evidence (k6) |
| --- | --- | --- | --- | --- |
| Catalog Read (Redis `HIT`) | `p(95)` latency | `< 100 ms` | `< 1%` failed reqs | **`11.71 ms`** (`50 VUs`, `0.00%` err) |
| Catalog Read (PG `MISS`) | `p(95)` latency | `< 250 ms` | `< 1%` failed reqs | **`20.10 ms`** (`10 VUs`, `0.00%` err) |
| Checkout (`POST /orders`) | `p(95)` latency | `< 450 ms` | `< 1%` failed reqs | **`148.08 ms`** (`10 VUs × 2`, `0.00%` err) |
| Core Web Vitals (`LCP`) | Largest Contentful Paint | `< 2.5 s` | — | LHCI configured (CI) |
| Core Web Vitals (`CLS`) | Cumulative Layout Shift | `< 0.10` | — | LHCI configured (CI) |
| Core Web Vitals (`TBT`) | Total Blocking Time | `< 200 ms` | — | LHCI configured (CI) |
| API Availability | `/health/ready` `200` ratio | `99.9%` | `43.8 min` | Healthcheck verified in Docker |

> Note: k6 runs execute against the local Docker QA stack (`grafana/k6:latest`). Production cloud latency targets should be re-baselined under TLS and managed database RTT.
