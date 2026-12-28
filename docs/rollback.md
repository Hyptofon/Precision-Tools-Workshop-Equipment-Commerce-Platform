# TORQ — Rollback Procedure

## 1. Application Container Rollback
Identify the last known good Git commit or image tag, then rebuild/redeploy:
```bash
git checkout <previous-stable-tag-or-sha>
API_PORT=18080 WEB_PORT=13000 NEXT_PUBLIC_API_URL=http://localhost:18080 \
  docker compose -f docker/docker-compose.qa.yml up -d --build --wait
```
Verify readiness:
```bash
curl -fsS http://localhost:18080/health/ready
curl -fsS http://localhost:13000/api/health
```

## 2. Git Rollback (Shared History)
Never force-push or `reset --hard` on `main`. Use `git revert`:
```bash
git revert --no-edit <bad-commit-sha>
git push origin HEAD
```

## 3. Database Migration Rollback
Apply a targeted EF Core rollback **only** after verifying no irreversible column drops:
```bash
dotnet ef database update <PreviousMigrationName> \
  --project apps/api/src/Torq.Infrastructure \
  --startup-project apps/api/src/Torq.WebApi
```
Always prefer expand-and-contract forward migrations in production over destructive rollbacks.

## 4. Post-Rollback Cache Reset
After rolling back catalog schema or pricing logic, invalidate the Redis catalog namespace (never use `KEYS *`):
```bash
redis-cli INCR torq:catalog:version
```
Old versioned list keys expire naturally via TTL.
