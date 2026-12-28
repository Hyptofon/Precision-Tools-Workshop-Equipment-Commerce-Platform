import type { Locator, Page } from '@playwright/test';

/** Page Object for `/login` using semantic role and label locators. */
export class LoginPage {
  readonly emailInput: Locator;
  readonly passwordInput: Locator;
  readonly submitButton: Locator;
  readonly errorAlert: Locator;

  constructor(private readonly page: Page) {
    this.emailInput = page.getByLabel('Email');
    this.passwordInput = page.getByLabel('Пароль');
    this.submitButton = page.getByRole('button', { name: 'Увійти' });
    this.errorAlert = page.getByRole('alert');
  }

  async goto(nextPath?: string): Promise<void> {
    const query = nextPath ? `?next=${encodeURIComponent(nextPath)}` : '';
    await this.page.goto(`/login${query}`);
  }

  async login(email: string, password: string): Promise<void> {
    await this.emailInput.fill(email);
    await this.passwordInput.fill(password);
    await this.submitButton.click();
  }
}
