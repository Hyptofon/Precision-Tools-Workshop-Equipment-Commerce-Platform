import { requestJson } from "@/lib/http/apiClient";
import { requestBlob } from "@/lib/http/requestBlob";
import { orderDetailSchema } from "@/features/checkout/schemas";
import { orderSummaryListSchema } from "./schemas";
import type { OrdersApiService } from "./types";

function authHeaders(accessToken: string): Record<string, string> {
  return { Authorization: `Bearer ${accessToken}` };
}

/**
 * Concrete HTTP implementation of {@link OrdersApiService}.
 * Ownership and admin authorization are enforced strictly on the server.
 */
export const ordersApi: OrdersApiService = {
  listOrders: (accessToken: string) =>
    requestJson("/api/v1/orders", (raw) => orderSummaryListSchema.parse(raw), {
      method: "GET",
      headers: authHeaders(accessToken),
      credentials: "include",
    }),

  getOrder: (accessToken: string, orderId: string) =>
    requestJson(
      `/api/v1/orders/${encodeURIComponent(orderId)}`,
      (raw) => orderDetailSchema.parse(raw),
      {
        method: "GET",
        headers: authHeaders(accessToken),
        credentials: "include",
        notFoundMessage: "Замовлення не знайдено.",
      },
    ),

  downloadInvoice: (accessToken: string, orderId: string, orderNumber?: string) =>
    requestBlob(`/api/v1/orders/${encodeURIComponent(orderId)}/invoice`, {
      headers: authHeaders(accessToken),
      credentials: "include",
      fallbackFileName: orderNumber ? `invoice-${orderNumber}.pdf` : `invoice-${orderId}.pdf`,
      forbiddenMessage: "У вас немає доступу до цього інвойсу.",
      notFoundMessage: "Інвойс для цього замовлення не знайдено.",
    }),
};
