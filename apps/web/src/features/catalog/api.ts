import { getApiBaseUrl } from "@/lib/env";
import {
  catalogFacetListSchema,
  pagedProductsSchema,
  productDetailSchema,
} from "./schemas";
import type { ApiResult, CatalogFacet, CatalogQueryParams, PagedProducts, ProductDetail } from "./types";

function buildApiProductsQuery(params: CatalogQueryParams): string {
  const sp = new URLSearchParams();
  if (params.q) sp.set("q", params.q);
  for (const slug of params.categorySlug ?? []) sp.append("categorySlug", slug);
  for (const slug of params.brandSlug ?? []) sp.append("brandSlug", slug);
  if (params.minPrice !== undefined) sp.set("minPrice", String(params.minPrice));
  if (params.maxPrice !== undefined) sp.set("maxPrice", String(params.maxPrice));
  if (params.inStockOnly) sp.set("inStockOnly", "true");
  if (params.sort) sp.set("sort", params.sort);
  sp.set("page", String(params.page ?? 1));
  sp.set("pageSize", String(params.pageSize ?? 12));
  return sp.toString();
}

async function fetchJson<T>(
  path: string,
  parse: (data: unknown) => T,
): Promise<ApiResult<T>> {
  const url = `${getApiBaseUrl()}${path}`;
  try {
    const response = await fetch(url, { cache: "no-store" });
    const cacheStatus = response.headers.get("x-cache");

    if (!response.ok) {
      return {
        data: null,
        error:
          response.status === 404
            ? "Ресурс не знайдено."
            : "Не вдалося завантажити дані каталогу. Спробуйте пізніше.",
        status: response.status,
        cacheStatus,
      };
    }

    const raw: unknown = await response.json();
    return {
      data: parse(raw),
      error: null,
      status: response.status,
      cacheStatus,
    };
  } catch {
    return {
      data: null,
      error: "Сервер каталогу тимчасово недоступний.",
      status: 503,
      cacheStatus: null,
    };
  }
}

/** Fetches a paginated, filtered list of active products for SSR and browser callers. */
export async function fetchProducts(
  params: CatalogQueryParams,
): Promise<ApiResult<PagedProducts>> {
  const qs = buildApiProductsQuery(params);
  return fetchJson(`/api/v1/products?${qs}`, (raw) => pagedProductsSchema.parse(raw));
}

/** Fetches full details for a single active product by its URL slug. */
export async function fetchProductBySlug(
  slug: string,
): Promise<ApiResult<ProductDetail>> {
  return fetchJson(
    `/api/v1/products/${encodeURIComponent(slug)}`,
    (raw) => productDetailSchema.parse(raw),
  );
}

/** Fetches category facets for catalog filtering and sitemap generation. */
export async function fetchCategories(): Promise<ApiResult<CatalogFacet[]>> {
  return fetchJson("/api/v1/categories", (raw) => catalogFacetListSchema.parse(raw));
}

/** Fetches brand facets for catalog filtering. */
export async function fetchBrands(): Promise<ApiResult<CatalogFacet[]>> {
  return fetchJson("/api/v1/brands", (raw) => catalogFacetListSchema.parse(raw));
}
