# Smoke Checklist

Run after every deployment or fresh `docker compose up -d --build --wait`.

- [ ] `GET /health/live` returns `200 OK`
- [ ] `GET /health/ready` returns `200 OK` (PostgreSQL & Redis reachable)
- [ ] `GET /` and `GET /catalog` render SSR HTML with products (`HTTP 200`, zero console errors)
- [ ] Second call to `GET /api/v1/products` returns `X-Cache: HIT`
- [ ] `POST /api/v1/auth/login` with seeded `customer@torq.dev` issues JWT + `HttpOnly` refresh cookie
- [ ] Add product to cart → complete checkout with `Idempotency-Key` → order confirmation appears (`201 Created`)
- [ ] Download PDF invoice from `/account/orders/{id}` → valid `%PDF-` file opens
- [ ] `POST /api/v1/auth/logout` clears refresh session
