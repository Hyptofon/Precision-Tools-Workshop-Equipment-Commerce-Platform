import AxeBuilder from '@axe-core/playwright';
import { qaEnv } from '../../src/config/env';
import { expect, test } from '../../src/fixtures/qaFixtures';

const PAGES_TO_SCAN = [
  { name: 'home', path: '/' },
  { name: 'catalog', path: '/catalog' },
  { name: 'product-detail', path: `/products/${qaEnv.seed.bulkSlug}` },
  { name: 'login', path: '/login' },
  { name: 'register', path: '/register' },
] as const;

test.describe('L7 — Automated WCAG 2.2 AA accessibility audit (@axe-core/playwright)', () => {
  for (const target of PAGES_TO_SCAN) {
    test(`${target.name} (${target.path}) has zero critical or serious WCAG 2.2 AA violations`, async ({
      page,
    }, testInfo) => {
      await page.goto(target.path);
      await expect(page.locator('main')).toBeVisible();

      const results = await new AxeBuilder({ page })
        .withTags(['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa'])
        .analyze();

      await testInfo.attach(`axe-${target.name}.json`, {
        body: JSON.stringify(results.violations, null, 2),
        contentType: 'application/json',
      });

      const blocking = results.violations.filter(
        (v) => v.impact === 'critical' || v.impact === 'serious',
      );
      expect(
        blocking.map((v) => `${v.impact}: ${v.id} (${v.nodes.length} nodes)`),
      ).toEqual([]);
    });
  }
});
