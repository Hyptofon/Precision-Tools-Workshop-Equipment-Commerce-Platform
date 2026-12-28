import type { z } from "zod";
import type { ApiResult } from "@/lib/http/types";
import type { BlobDownloadResult } from "@/lib/http/requestBlob";
import type { OrderDetail } from "@/features/checkout/types";
import type { orderSummarySchema } from "./schemas";

export type OrderSummary = z.infer<typeof orderSummarySchema>;
export type { OrderDetail };

/** Dependency-inversion contract for authenticated order history and invoice access. */
export interface OrdersApiService {
  listOrders(accessToken: string): Promise<ApiResult<OrderSummary[]>>;
  getOrder(accessToken: string, orderId: string): Promise<ApiResult<OrderDetail>>;
  downloadInvoice(accessToken: string, orderId: string, orderNumber?: string): Promise<BlobDownloadResult>;
}
