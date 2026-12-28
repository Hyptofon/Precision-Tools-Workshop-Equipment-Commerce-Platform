import { readFile } from 'node:fs/promises';
import type { Locator, Page } from '@playwright/test';

/** Page Object for `/account/orders/[orderId]` and PDF invoice download. */
export class OrderDetailPage {
  readonly orderHeading: Locator;
  readonly downloadInvoiceButton: Locator;

  constructor(private readonly page: Page) {
    this.orderHeading = page.getByRole('heading', { level: 1 });
    this.downloadInvoiceButton = page.getByRole('button', { name: 'Завантажити PDF-інвойс' });
  }

  async downloadInvoiceBuffer(): Promise<Buffer> {
    const [download] = await Promise.all([
      this.page.waitForEvent('download'),
      this.downloadInvoiceButton.click(),
    ]);
    const filePath = await download.path();
    if (!filePath) {
      throw new Error(`Invoice download "${download.suggestedFilename()}" has no readable path.`);
    }
    return readFile(filePath);
  }
}
