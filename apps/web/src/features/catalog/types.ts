import type { z } from "zod";
import type {
  catalogFacetSchema,
  pagedProductsSchema,
  productDetailSchema,
  productSummarySchema,
} from "./schemas";

export type ProductSummary = z.infer<typeof productSummarySchema>;
export type ProductDetail = z.infer<typeof productDetailSchema>;
export type PagedProducts = z.infer<typeof pagedProductsSchema>;
export type CatalogFacet = z.infer<typeof catalogFacetSchema>;

export type CatalogSort = "newest" | "price_asc" | "price_desc" | "name_asc";

export interface CatalogQueryParams {
  q?: string;
  categorySlug?: string[];
  brandSlug?: string[];
  minPrice?: number;
  maxPrice?: number;
  inStockOnly?: boolean;
  sort?: CatalogSort;
  page?: number;
  pageSize?: number;
}

export interface ApiResult<T> {
  data: T | null;
  error: string | null;
  status: number;
  cacheStatus: string | null;
}
