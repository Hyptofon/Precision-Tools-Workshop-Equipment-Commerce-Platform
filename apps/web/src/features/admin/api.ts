import { productDetailSchema } from "@/features/catalog/schemas";
import { requestJson } from "@/lib/http/apiClient";
import {
  adminOrderSummarySchema,
  pagedAdminOrdersSchema,
  pagedAuditEventsSchema,
} from "./schemas";
import type { AdminApiService } from "./types";

function authHeader(token: string): Record<string, string> {
  return { Authorization: `Bearer ${token}` };
}

/** Authenticated implementation of AdminApiService over the shared HTTP client. */
export const adminApi: AdminApiService = {
  createProduct(token, input) {
    return requestJson("/api/v1/admin/products", (data) => productDetailSchema.parse(data), {
      method: "POST",
      headers: authHeader(token),
      body: input,
      cache: "no-store",
      errorMessage: "Не вдалося створити товар.",
    });
  },

  updateProduct(token, productId, input) {
    return requestJson(
      `/api/v1/admin/products/${encodeURIComponent(productId)}`,
      (data) => productDetailSchema.parse(data),
      {
        method: "PUT",
        headers: authHeader(token),
        body: input,
        cache: "no-store",
        notFoundMessage: "Товар не знайдено.",
        errorMessage: "Не вдалося оновити товар.",
      },
    );
  },

  deactivateProduct(token, productId) {
    return requestJson(
      `/api/v1/admin/products/${encodeURIComponent(productId)}`,
      () => undefined,
      {
        method: "DELETE",
        headers: authHeader(token),
        cache: "no-store",
        notFoundMessage: "Товар не знайдено.",
        errorMessage: "Не вдалося деактивувати товар.",
      },
    );
  },

  fetchOrders(token, { status, page = 1, pageSize = 20 }) {
    const query = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (status) query.set("status", status);
    return requestJson(
      `/api/v1/admin/orders?${query.toString()}`,
      (data) => pagedAdminOrdersSchema.parse(data),
      {
        headers: authHeader(token),
        cache: "no-store",
        errorMessage: "Не вдалося завантажити замовлення.",
      },
    );
  },

  updateOrderStatus(token, orderId, status) {
    return requestJson(
      `/api/v1/admin/orders/${encodeURIComponent(orderId)}/status`,
      (data) => adminOrderSummarySchema.parse(data),
      {
        method: "PATCH",
        headers: authHeader(token),
        body: { status },
        cache: "no-store",
        notFoundMessage: "Замовлення не знайдено.",
        errorMessage: "Не вдалося змінити статус замовлення.",
      },
    );
  },

  fetchAuditLogs(token, { page = 1, pageSize = 20 }) {
    const query = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    return requestJson(
      `/api/v1/admin/audit-logs?${query.toString()}`,
      (data) => pagedAuditEventsSchema.parse(data),
      {
        headers: authHeader(token),
        cache: "no-store",
        errorMessage: "Не вдалося завантажити аудит-лог.",
      },
    );
  },
};
