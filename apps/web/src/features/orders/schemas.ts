import { z } from "zod";

export const orderSummarySchema = z.object({
  id: z.string().uuid(),
  orderNumber: z.string(),
  status: z.string(),
  totalAmount: z.number(),
  currency: z.string(),
  itemCount: z.number().int().nonnegative(),
  createdAt: z.string(),
});

export const orderSummaryListSchema = z.array(orderSummarySchema);
