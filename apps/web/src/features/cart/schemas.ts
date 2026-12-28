import { z } from "zod";

export const cartItemSchema = z.object({
  id: z.string().uuid(),
  productId: z.string().uuid(),
  sku: z.string(),
  slug: z.string(),
  productName: z.string(),
  unitPrice: z.number(),
  quantity: z.number().int().positive(),
  availableStock: z.number().int().nonnegative(),
  lineTotal: z.number(),
  imageUrl: z.string(),
  imageAlt: z.string(),
});

export const cartSchema = z.object({
  items: z.array(cartItemSchema),
  subtotal: z.number(),
  taxAmount: z.number(),
  shippingAmount: z.number(),
  totalAmount: z.number(),
  currency: z.string(),
});
