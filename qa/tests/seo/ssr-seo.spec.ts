import { qaEnv } from '../../src/config/env';
import { expect, test } from '../../src/fixtures/qaFixtures';
import { productJsonLdSchema } from '../../src/schemas/seo.schema';

function extractMetaContent(html: string, attrName: string, attrValue: string): string | null {
  const escaped = attrValue.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
  const pattern = new RegExp(
    `<meta[^>]*${attrName}=["']${escaped}["'][^>]*content=["']([^"']+)["'][^>]*>`,
    'i',
  );
  const reverse = new RegExp(
    `<meta[^>]*content=["']([^"']+)["'][^>]*${attrName}=["']${escaped}["'][^>]*>`,
    'i',
  );
  return html.match(pattern)?.[1] ?? html.match(reverse)?.[1] ?? null;
}

function assertSingleH1AndImageAlts(html: string, route: string): void {
  const h1Matches = html.match(/<h1\b[^>]*>/gi) ?? [];
  expect(h1Matches.length, `${route} must render exactly one <h1>`).toBe(1);

  const imgTags = html.match(/<img\b[^>]*>/gi) ?? [];
  for (const tag of imgTags) {
    const altMatch = tag.match(/\balt=["']([^"']*)["']/i);
    expect(altMatch, `${route} contains <img> without alt attribute: ${tag}`).not.toBeNull();
    expect(
      (altMatch?.[1] ?? '').trim().length,
      `${route} contains <img> with empty alt: ${tag}`,
    ).toBeGreaterThan(0);
  }
}

test.describe('L9 — Raw SSR SEO verification (no JavaScript)', () => {
  const ssrRoutes = ['/', '/catalog', `/products/${qaEnv.seed.bulkSlug}`] as const;

  for (const route of ssrRoutes) {
    test(`${route} serves complete SSR metadata, canonical, OG, single h1, and image alts`, async ({
      request,
    }) => {
      const response = await request.get(route);
      expect(response.status()).toBe(200);
      const html = await response.text();

      const title = html.match(/<title[^>]*>([^<]+)<\/title>/i)?.[1]?.trim() ?? '';
      expect(title.length, `${route} missing <title>`).toBeGreaterThan(0);

      expect(extractMetaContent(html, 'name', 'description')).toBeTruthy();
      expect(extractMetaContent(html, 'property', 'og:title')).toBeTruthy();
      expect(extractMetaContent(html, 'property', 'og:type')).toBeTruthy();
      expect(html).toMatch(/<link[^>]*rel=["']canonical["'][^>]*href=["'][^"']+["']/i);

      assertSingleH1AndImageAlts(html, route);
    });
  }

  test('product detail page embeds valid JSON-LD Product schema in raw HTML', async ({
    request,
  }) => {
    const response = await request.get(`/products/${qaEnv.seed.bulkSlug}`);
    expect(response.status()).toBe(200);
    const html = await response.text();

    const jsonLdMatch = html.match(
      /<script[^>]*type=["']application\/ld\+json["'][^>]*>([\s\S]*?)<\/script>/i,
    );
    expect(jsonLdMatch, 'Missing JSON-LD script block on product page').not.toBeNull();
    const rawJson = jsonLdMatch?.[1] ?? '';
    expect(rawJson).not.toContain('</script>');

    const parsed: unknown = JSON.parse(rawJson);
    const result = productJsonLdSchema.safeParse(parsed);
    expect(result.success, result.success ? '' : JSON.stringify(result.error.issues)).toBe(true);
  });

  test('robots.txt and sitemap.xml expose valid crawl directives', async ({ request }) => {
    const robotsRes = await request.get('/robots.txt');
    expect(robotsRes.status()).toBe(200);
    const robots = await robotsRes.text();
    for (const disallowed of ['/admin', '/checkout', '/account', '/api']) {
      expect(robots).toContain(`Disallow: ${disallowed}`);
    }
    expect(robots).toContain('sitemap.xml');

    const sitemapRes = await request.get('/sitemap.xml');
    expect(sitemapRes.status()).toBe(200);
    const sitemap = await sitemapRes.text();
    expect(sitemap).toContain('<urlset');
    expect(sitemap).toContain('/catalog');
    expect(sitemap).toContain(`/products/${qaEnv.seed.bulkSlug}`);
  });

  test('internal links crawled from home and catalog return HTTP < 400', async ({ request }) => {
    const pathsToCheck = new Set<string>(['/', '/catalog']);
    for (const seedPath of ['/', '/catalog']) {
      const html = await (await request.get(seedPath)).text();
      const hrefMatches = html.matchAll(/href=["'](\/[^"'#?]*)["']/gi);
      for (const match of hrefMatches) {
        const href = match[1];
        if (href && !href.startsWith('/_next') && !href.startsWith('/api')) {
          pathsToCheck.add(href);
        }
      }
    }

    const broken: string[] = [];
    for (const path of pathsToCheck) {
      const res = await request.get(path);
      if (res.status() >= 400) {
        broken.push(`${res.status()} ${path}`);
      }
    }
    expect(broken).toEqual([]);
  });
});
