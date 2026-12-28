import type { z } from "zod";
import type { ApiResult } from "@/lib/http/types";
import type { ProductDetail } from "@/features/catalog/types";
import type {
  adminOrderSummarySchema,
  auditEventSchema,
  createProductFormSchema,
  pagedAdminOrdersSchema,
  pagedAuditEventsSchema,
  updateProductFormSchema,
} from "./schemas";

export type AdminOrderSummary = z.infer<typeof adminOrderSummarySchema>;
export type PagedAdminOrders = z.infer<typeof pagedAdminOrdersSchema>;
export type AuditEvent = z.infer<typeof auditEventSchema>;
export type PagedAuditEvents = z.infer<typeof pagedAuditEventsSchema>;
export type CreateProductInput = z.infer<typeof createProductFormSchema>;
export type UpdateProductInput = z.infer<typeof updateProductFormSchema>;

/** Dependency-inversion contract for authenticated backoffice API operations. */
export interface AdminApiService {
  createProduct(token: string, input: CreateProductInput): Promise<ApiResult<ProductDetail>>;
  updateProduct(
    token: string,
    productId: string,
    input: UpdateProductInput,
  ): Promise<ApiResult<ProductDetail>>;
  deactivateProduct(token: string, productId: string): Promise<ApiResult<void>>;
  fetchOrders(
    token: string,
    params: { status?: string; page?: number; pageSize?: number },
  ): Promise<ApiResult<PagedAdminOrders>>;
  updateOrderStatus(
    token: string,
    orderId: string,
    status: string,
  ): Promise<ApiResult<AdminOrderSummary>>;
  fetchAuditLogs(
    token: string,
    params: { page?: number; pageSize?: number },
  ): Promise<ApiResult<PagedAuditEvents>>;
}
