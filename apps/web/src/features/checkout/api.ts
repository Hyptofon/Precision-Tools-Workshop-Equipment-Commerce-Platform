import { requestJson } from "@/lib/http/apiClient";
import { orderDetailSchema } from "./schemas";
import type { CheckoutApiService, CheckoutFormValues } from "./types";

/**
 * Concrete HTTP implementation of {@link CheckoutApiService}.
 * Sends an explicit `Idempotency-Key` header to prevent duplicate orders on retries.
 */
export const checkoutApi: CheckoutApiService = {
  placeOrder: (accessToken: string, idempotencyKey: string, input: CheckoutFormValues) =>
    requestJson("/api/v1/orders", (raw) => orderDetailSchema.parse(raw), {
      method: "POST",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        "Idempotency-Key": idempotencyKey,
      },
      body: input,
      credentials: "include",
    }),
};
