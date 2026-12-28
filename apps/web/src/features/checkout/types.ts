import type { z } from "zod";
import type { ApiResult } from "@/lib/http/types";
import type {
  checkoutFormSchema,
  orderDetailSchema,
  orderItemSchema,
  shippingAddressSchema,
} from "./schemas";

export type PaymentMethod = "card" | "bank_transfer" | "cod";

export interface PaymentMethodOption {
  value: PaymentMethod;
  label: string;
  description: string;
}

export type ShippingAddress = z.infer<typeof shippingAddressSchema>;
export type CheckoutFormValues = z.infer<typeof checkoutFormSchema>;
export type OrderItem = z.infer<typeof orderItemSchema>;
export type OrderDetail = z.infer<typeof orderDetailSchema>;

/** Dependency-inversion contract for idempotent order checkout API access. */
export interface CheckoutApiService {
  placeOrder(
    accessToken: string,
    idempotencyKey: string,
    input: CheckoutFormValues,
  ): Promise<ApiResult<OrderDetail>>;
}
