import type { Locator, Page } from '@playwright/test';

export interface ShippingFormInput {
  recipientName: string;
  phone: string;
  city: string;
  streetAddress: string;
  postalCode: string;
}

/** Page Object for `/checkout` and its post-submit confirmation view. */
export class CheckoutPage {
  readonly recipientNameInput: Locator;
  readonly phoneInput: Locator;
  readonly postalCodeInput: Locator;
  readonly cityInput: Locator;
  readonly streetAddressInput: Locator;
  readonly submitButton: Locator;
  readonly submittingButton: Locator;
  readonly errorAlert: Locator;
  readonly confirmationHeading: Locator;
  readonly myOrdersLink: Locator;

  constructor(private readonly page: Page) {
    this.recipientNameInput = page.getByLabel('Ім’я та прізвище отримувача');
    this.phoneInput = page.getByLabel('Телефон');
    this.postalCodeInput = page.getByLabel('Поштовий індекс');
    this.cityInput = page.getByLabel('Місто');
    this.streetAddressInput = page.getByLabel('Вулиця, будинок, квартира або відділення');
    this.submitButton = page.getByRole('button', { name: 'Підтвердити та оплатити' });
    this.submittingButton = page.getByRole('button', { name: 'Оформлюємо…' });
    this.errorAlert = page.locator('form').getByRole('alert');
    this.confirmationHeading = page.getByRole('heading', { name: 'Замовлення оформлено' });
    this.myOrdersLink = page.getByRole('link', { name: 'Мої замовлення' });
  }

  async goto(): Promise<void> {
    await this.page.goto('/checkout');
  }

  async fillShippingAddress(input: ShippingFormInput): Promise<void> {
    await this.recipientNameInput.fill(input.recipientName);
    await this.phoneInput.fill(input.phone);
    await this.postalCodeInput.fill(input.postalCode);
    await this.cityInput.fill(input.city);
    await this.streetAddressInput.fill(input.streetAddress);
  }

  async submit(): Promise<void> {
    await this.submitButton.click();
  }
}
