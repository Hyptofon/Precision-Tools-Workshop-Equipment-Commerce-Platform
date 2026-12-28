import type { CatalogQueryParams, CatalogSort } from "./types";

const uahFormatter = new Intl.NumberFormat("uk-UA", {
  style: "currency",
  currency: "UAH",
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

const allowedSorts = new Set<CatalogSort>(["newest", "price_asc", "price_desc", "name_asc"]);

/** Formats a numeric price in Ukrainian hryvnia with fixed 2-decimal precision. */
export function formatPriceUah(amount: number): string {
  return uahFormatter.format(amount);
}

/** Normalizes raw Next.js `searchParams` into typed catalog query parameters. */
export function parseCatalogSearchParams(
  raw: Record<string, string | string[] | undefined>,
): CatalogQueryParams {
  const toArray = (value: string | string[] | undefined): string[] => {
    if (!value) return [];
    const list = Array.isArray(value) ? value : [value];
    return list.map((item) => item.trim()).filter(Boolean);
  };

  const toNumber = (value: string | string[] | undefined): number | undefined => {
    const str = Array.isArray(value) ? value[0] : value;
    if (!str || str.trim() === "") return undefined;
    const parsed = Number(str);
    return Number.isFinite(parsed) && parsed >= 0 ? parsed : undefined;
  };

  const qRaw = Array.isArray(raw.q) ? raw.q[0] : raw.q;
  const sortRaw = Array.isArray(raw.sort) ? raw.sort[0] : raw.sort;
  const inStockRaw = Array.isArray(raw.inStockOnly) ? raw.inStockOnly[0] : raw.inStockOnly;
  const pageRaw = toNumber(raw.page);

  return {
    q: qRaw?.trim() || undefined,
    categorySlug: toArray(raw.categorySlug),
    brandSlug: toArray(raw.brandSlug),
    minPrice: toNumber(raw.minPrice),
    maxPrice: toNumber(raw.maxPrice),
    inStockOnly: inStockRaw === "true" || inStockRaw === "1" || inStockRaw === "on",
    sort: sortRaw && allowedSorts.has(sortRaw as CatalogSort) ? (sortRaw as CatalogSort) : undefined,
    page: pageRaw && pageRaw >= 1 ? Math.floor(pageRaw) : 1,
    pageSize: 12,
  };
}

/** Builds a clean URL query string for catalog links and pagination. */
export function buildCatalogQueryString(params: CatalogQueryParams): string {
  const sp = new URLSearchParams();
  if (params.q) sp.set("q", params.q);
  for (const slug of params.categorySlug ?? []) sp.append("categorySlug", slug);
  for (const slug of params.brandSlug ?? []) sp.append("brandSlug", slug);
  if (params.minPrice !== undefined) sp.set("minPrice", String(params.minPrice));
  if (params.maxPrice !== undefined) sp.set("maxPrice", String(params.maxPrice));
  if (params.inStockOnly) sp.set("inStockOnly", "true");
  if (params.sort) sp.set("sort", params.sort);
  if (params.page && params.page > 1) sp.set("page", String(params.page));
  return sp.toString();
}
