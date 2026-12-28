import { ALLOWED_CATALOG_SORTS, DEFAULT_PAGE_SIZE } from "./constants";
import type { CatalogQueryParams, CatalogSort } from "./types";

function toStringArray(value: string | string[] | undefined): string[] {
  if (!value) return [];
  const list = Array.isArray(value) ? value : [value];
  return list.map((item) => item.trim()).filter(Boolean);
}

function toNonNegativeNumber(value: string | string[] | undefined): number | undefined {
  const str = Array.isArray(value) ? value[0] : value;
  if (!str || str.trim() === "") return undefined;
  const parsed = Number(str);
  return Number.isFinite(parsed) && parsed >= 0 ? parsed : undefined;
}

/** Normalizes raw Next.js `searchParams` into typed catalog query parameters. */
export function parseCatalogSearchParams(
  raw: Record<string, string | string[] | undefined>,
): CatalogQueryParams {
  const qRaw = Array.isArray(raw.q) ? raw.q[0] : raw.q;
  const sortRaw = Array.isArray(raw.sort) ? raw.sort[0] : raw.sort;
  const inStockRaw = Array.isArray(raw.inStockOnly) ? raw.inStockOnly[0] : raw.inStockOnly;
  const pageRaw = toNonNegativeNumber(raw.page);

  return {
    q: qRaw?.trim() || undefined,
    categorySlug: toStringArray(raw.categorySlug),
    brandSlug: toStringArray(raw.brandSlug),
    minPrice: toNonNegativeNumber(raw.minPrice),
    maxPrice: toNonNegativeNumber(raw.maxPrice),
    inStockOnly: inStockRaw === "true" || inStockRaw === "1" || inStockRaw === "on",
    sort: sortRaw && ALLOWED_CATALOG_SORTS.has(sortRaw as CatalogSort)
      ? (sortRaw as CatalogSort)
      : undefined,
    page: pageRaw && pageRaw >= 1 ? Math.floor(pageRaw) : 1,
    pageSize: DEFAULT_PAGE_SIZE,
  };
}

/** Builds a URL query string for catalog navigation, pagination, and API requests. */
export function buildCatalogQueryString(
  params: CatalogQueryParams,
  options: { includePaginationDefaults?: boolean } = {},
): string {
  const sp = new URLSearchParams();
  if (params.q) sp.set("q", params.q);
  for (const slug of params.categorySlug ?? []) sp.append("categorySlug", slug);
  for (const slug of params.brandSlug ?? []) sp.append("brandSlug", slug);
  if (params.minPrice !== undefined) sp.set("minPrice", String(params.minPrice));
  if (params.maxPrice !== undefined) sp.set("maxPrice", String(params.maxPrice));
  if (params.inStockOnly) sp.set("inStockOnly", "true");
  if (params.sort) sp.set("sort", params.sort);

  if (options.includePaginationDefaults) {
    sp.set("page", String(params.page ?? 1));
    sp.set("pageSize", String(params.pageSize ?? DEFAULT_PAGE_SIZE));
  } else if (params.page && params.page > 1) {
    sp.set("page", String(params.page));
  }

  return sp.toString();
}
