import type { CatalogSort, CatalogSortOption } from "./types";

export const DEFAULT_PAGE_SIZE = 12;

export const CATALOG_SORT_OPTIONS: CatalogSortOption[] = [
  { value: "newest", label: "Спочатку новіші" },
  { value: "price_asc", label: "Від дешевших до дорожчих" },
  { value: "price_desc", label: "Від дорожчих до дешевших" },
  { value: "name_asc", label: "За назвою (А–Я)" },
];

export const ALLOWED_CATALOG_SORTS = new Set<CatalogSort>(
  CATALOG_SORT_OPTIONS.map((option) => option.value),
);
