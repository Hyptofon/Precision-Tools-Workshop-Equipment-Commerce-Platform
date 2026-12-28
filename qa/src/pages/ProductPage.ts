import type { Locator, Page } from '@playwright/test';

/** Page Object for `/products/[slug]`. */
export class ProductPage {
  readonly heading: Locator;
  readonly addToCartButton: Locator;
  readonly cartSuccessStatus: Locator;
  readonly goToCartLink: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1 });
    this.addToCartButton = page.getByRole('button', { name: 'Додати в кошик' });
    this.cartSuccessStatus = page.getByRole('status');
    this.goToCartLink = page.getByRole('link', { name: 'Перейти до кошика' });
  }

  async goto(slug: string): Promise<void> {
    await this.page.goto(`/products/${encodeURIComponent(slug)}`);
  }

  async addToCart(): Promise<void> {
    await this.addToCartButton.click();
  }
}
