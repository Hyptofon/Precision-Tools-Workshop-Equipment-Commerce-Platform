# TORQ — Security Summary (STRIDE Threat Model)

| Threat | Surface | Mitigation | Verification |
| --- | --- | --- | --- |
| **Spoofing** | Auth / JWT / Refresh cookie | `HS256` JWT (in-memory only), SHA-256 hashed `HttpOnly` refresh token with rotation & family reuse revocation (`401 REFRESH_TOKEN_REUSED`) | L1, L2, L3, L6 (`owasp-api-security.spec.ts`) |
| **Tampering** | Checkout pricing, stock, admin updates | Server-side `OrderPricingCalculator`, DB `CHECK (stock_quantity >= 0)`, atomic conditional `UPDATE`, `expectedVersion` optimistic concurrency | L1, L2, L3, L6 |
| **Repudiation** | Admin catalog & order changes | Immutable `audit_events` rows + structured Serilog logs with `traceId` & redacted secrets | L3 (`inventory-and-admin.serial.spec.ts`) |
| **Information Disclosure** | Orders, PDF invoices, error responses | Application-layer ownership checks (`403 FORBIDDEN`), RFC 7807 Problem Details without stack traces/SQL, `X-Powered-By` disabled | L6 + OWASP ZAP baseline (`0 FAIL-NEW`) |
| **Denial of Service** | Login endpoint, pagination abuse | `LoginRateLimitFilter` (`429` + `Retry-After`), max pagination/price range bounds (`400`) | L3, L6 |
| **Elevation of Privilege** | Register, `/api/v1/admin/*`, QA reset | Client `role` ignored on register, `[Authorize(Policy = "AdminOnly")]`, `/api/v1/testing/reset` & `QA_FAULT_*` disabled outside `Testing` | L6 |

## Residual Known Gaps (Honest Tech Debt)
- Rate limiters from TZ Section 12 for `/api/v1/orders` (`10/60s`) and public catalog (`120/60s`) are not yet implemented (only `/api/v1/auth/login` is enforced in v1).
- Web CSP keeps `'unsafe-inline'` for Next.js inline hydration without per-request nonces.
- OWASP ZAP baseline reports 3 residual low/informational warnings (`10049`, `10031`, `90004`).
