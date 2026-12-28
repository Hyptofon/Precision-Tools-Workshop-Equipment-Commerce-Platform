# TORQ — Operations Runbook

## 1. Health Checks & Logs
- **Liveness:** `GET http://localhost:18080/health/live` → `200 OK` when API process responds.
- **Readiness:** `GET http://localhost:18080/health/ready` → `200 OK` when PostgreSQL 16 and Redis 7 are reachable (`503` otherwise).
- **Web health:** `GET http://localhost:13000/api/health`.
- **Structured JSON logs (Serilog):** `docker compose -f docker/docker-compose.qa.yml logs -f api` (fields: `timestamp`, `level`, `traceId`, `requestPath`, `statusCode`, `elapsedMs`, `cacheStatus`). Secrets, passwords, `Authorization`, and `Cookie` are redacted.

## 2. Common Failure Playbooks

| Symptom | Diagnosis | Mitigation |
| --- | --- | --- |
| `X-Cache: BYPASS` on catalog | Redis unreachable or exceeds `RedisCacheService.OperationTimeout` | Check `docker ps` / `redis-cli ping`. Catalog stays available from PostgreSQL; restart `redis-test`. |
| `503` on `/health/ready` | PostgreSQL down or migration mismatch | Inspect `logs postgres-test` and `logs api`. Verify connection string env vars. |
| Confirmation emails missing | Mailpit/SMTP down or backlog in `outbox_messages` | Check Mailpit UI (`:8025`). Orders still succeed (`201 Created`); `OutboxEmailWorker` retries pending rows with exponential backoff. |
| `409 CONCURRENCY_CONFLICT` on Admin update | Stale `expectedVersion` | Reload product from `GET /api/v1/products/{slug}` and re-submit with current `version`. |
| `502 PAYMENT_FAILED` spike | Payment gateway timeout or `QA_FAULT_PAYMENT_GATEWAY_500=true` | DB transaction rolled back; stock & cart preserved. Verify fault flag is `false` outside fault-injection runs. |
| Rate-limit `429` in QA | Repeated failed logins from same IP | Use unique `X-Test-Client-Ip` (`Testing` env only) or wait for `Retry-After` window. |

## 3. Reset QA Environment
```powershell
curl.exe -X POST http://localhost:18080/api/v1/testing/reset
```
> Available **exclusively** when `ASPNETCORE_ENVIRONMENT=Testing` (unregistered in `Production`).
