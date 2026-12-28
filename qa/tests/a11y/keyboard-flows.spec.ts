import { qaEnv } from '../../src/config/env';
import { expect, test } from '../../src/fixtures/qaFixtures';

test.describe('L7 — Keyboard-only navigation flows', () => {
  test('skip link is first focusable element on home page and targets #main-content', async ({
    page,
  }) => {
    await page.goto('/');
    await page.keyboard.press('Tab');

    const skipLink = page.getByRole('link', { name: 'Перейти до основного вмісту' });
    await expect(skipLink).toBeFocused();

    await page.keyboard.press('Enter');
    await expect(page).toHaveURL(/#main-content$/);
  });

  test('login form completes authentication purely with Tab and Enter', async ({ page }) => {
    await page.goto('/login');

    const emailInput = page.getByLabel('Email');
    await emailInput.focus();
    await page.keyboard.type(qaEnv.seed.customerEmail);

    await page.keyboard.press('Tab');
    await expect(page.getByLabel('Пароль')).toBeFocused();
    await page.keyboard.type(qaEnv.seed.password);

    await page.keyboard.press('Enter');
    await expect(page).not.toHaveURL(/\/login$/);
  });
});
