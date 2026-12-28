# SEO Audit Checklist

- [ ] Raw SSR HTML (JS disabled) for `/`, `/catalog`, `/products/[slug]` contains full content, price, and links
- [ ] Every public page has unique `<title>`, `<meta name="description">`, `<link rel="canonical">`, and OpenGraph tags
- [ ] Auth/cart/checkout/account/admin pages emit `robots: noindex, nofollow`
- [ ] Exactly one `<h1>` per page with logical heading hierarchy
- [ ] Product detail page emits valid `schema.org/Product` JSON-LD (Zod-validated; `<` escaped as `\u003c`)
- [ ] `/robots.txt` disallows `/admin`, `/checkout`, `/account`, `/api` and points to `/sitemap.xml`
- [ ] `/sitemap.xml` returns `200` and includes `/`, `/catalog`, categories, and active products
- [ ] Zero broken internal links (`HTTP < 400`) on sampled pages
- [ ] All product images include explicit `width`/`height` attributes and non-empty `alt` text
