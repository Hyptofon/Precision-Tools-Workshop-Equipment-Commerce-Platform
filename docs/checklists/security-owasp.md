# OWASP API & Web Security Checklist

- [ ] **BOLA / IDOR:** `customer2` cannot read `customer1` order or PDF invoice (`403 FORBIDDEN`)
- [ ] **RBAC:** unauthenticated `/api/v1/admin/*` → `401`; `customer` → `403`
- [ ] **JWT Integrity:** tampered signature, `alg: none`, and malformed bearer tokens → `401`
- [ ] **Mass Assignment:** client-supplied `role`, `price`, `total`, `currency` are ignored server-side
- [ ] **SQLi:** parameterized EF Core queries; `pg` row count unchanged after injection probes
- [ ] **XSS:** `/catalog?search=<script>...` escapes output; JSON-LD escapes `<` as `\u003c`
- [ ] **Brute Force:** 6th failed login within 60s returns `429 RATE_LIMIT_EXCEEDED` + `Retry-After`
- [ ] **Headers:** `Content-Security-Policy`, `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `X-Powered-By` absent
- [ ] **Error Leakage:** RFC 7807 Problem Details include `errorCode` + `traceId`, zero stack traces or SQL strings
- [ ] **Prod Isolation:** `POST /api/v1/testing/reset` and `QA_FAULT_*` disabled outside `ASPNETCORE_ENVIRONMENT=Testing`
