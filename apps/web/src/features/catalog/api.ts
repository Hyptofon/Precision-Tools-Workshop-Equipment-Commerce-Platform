import { requestJson } from "@/lib/http/apiClient";
import { buildCatalogQueryString } from "./queryParams";
import {
  catalogFacetListSchema,
  pagedProductsSchema,
  productDetailSchema,
} from "./schemas";
import type { CatalogApiService } from "./types";

const catalogErrorMessages = {
  notFoundMessage: "Ресурс не знайдено.",
  errorMessage: "Не вдалося завантажити дані каталогу. Спробуйте пізніше.",
  networkErrorMessage: "Сервер каталогу тимчасово недоступний.",
};

/** Default HTTP implementation of {@link CatalogApiService}. */
export const catalogApiService: CatalogApiService = {
  fetchProducts(params) {
    const qs = buildCatalogQueryString(params, { includePaginationDefaults: true });
    return requestJson(
      `/api/v1/products?${qs}`,
      (raw) => pagedProductsSchema.parse(raw),
      catalogErrorMessages,
    );
  },

  fetchProductBySlug(slug) {
    return requestJson(
      `/api/v1/products/${encodeURIComponent(slug)}`,
      (raw) => productDetailSchema.parse(raw),
      catalogErrorMessages,
    );
  },

  fetchCategories() {
    return requestJson(
      "/api/v1/categories",
      (raw) => catalogFacetListSchema.parse(raw),
      catalogErrorMessages,
    );
  },

  fetchBrands() {
    return requestJson(
      "/api/v1/brands",
      (raw) => catalogFacetListSchema.parse(raw),
      catalogErrorMessages,
    );
  },
};

export const { fetchProducts, fetchProductBySlug, fetchCategories, fetchBrands } =
  catalogApiService;
