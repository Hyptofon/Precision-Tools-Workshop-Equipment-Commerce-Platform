import type { z } from "zod";
import type { ApiResult } from "@/lib/http/types";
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

export interface CatalogSortOption {
  value: CatalogSort;
  label: string;
}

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

/** Dependency-inversion contract for catalog API data access. */
export interface CatalogApiService {
  fetchProducts(params: CatalogQueryParams): Promise<ApiResult<PagedProducts>>;
  fetchProductBySlug(slug: string): Promise<ApiResult<ProductDetail>>;
  fetchCategories(): Promise<ApiResult<CatalogFacet[]>>;
  fetchBrands(): Promise<ApiResult<CatalogFacet[]>>;
}
