# Regression Checklist

Run on release candidates before merging/tagging.

- [ ] Auth: register ignores client `role`, password checklist guides user before submit
- [ ] Auth: refresh rotation succeeds; reusing a spent token returns `401 REFRESH_TOKEN_REUSED`
- [ ] Catalog: search, category/brand facets, price range, sort, and pagination update URL and results
- [ ] Redis: admin product price update increments `torq:catalog:version` and is visible live on `/catalog`
- [ ] Cart & Checkout: server recalculates VAT (20%) and free shipping (`>= 5000 UAH`)
- [ ] Checkout: repeating same `Idempotency-Key` + payload replays saved order (`X-Idempotent-Replay: true`); altered payload returns `422`
- [ ] Concurrency: parallel orders on `stock=1` allow exactly one `201`, rest `409 INSUFFICIENT_STOCK`, final stock `0`
- [ ] Admin: stale `expectedVersion` returns `409 CONCURRENCY_CONFLICT`; cancel order restores stock atomically; `audit_events` logs mutation
- [ ] Email: confirmation email arrives in Mailpit (`:8025`) via Outbox worker
- [ ] Chaos: simulated `502 PAYMENT_FAILED` preserves cart items and stock
- [ ] Visual: 8 Linux Docker snapshots match baseline (`maxDiffPixelRatio <= 0.01`)
