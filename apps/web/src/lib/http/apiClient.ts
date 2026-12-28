import { getApiBaseUrl } from "@/lib/env";
import type { ApiRequestOptions, ApiResult } from "./types";

const DEFAULT_NOT_FOUND = "Ресурс не знайдено.";
const DEFAULT_ERROR = "Не вдалося завантажити дані. Спробуйте пізніше.";
const DEFAULT_NETWORK_ERROR = "Сервер тимчасово недоступний.";

/**
 * Shared HTTP client enforcing the Docker SSR / Browser base URL split
 * and structured error mapping without leaking raw stack traces.
 */
export async function requestJson<T>(
  path: string,
  parse: (data: unknown) => T,
  options: ApiRequestOptions = {},
): Promise<ApiResult<T>> {
  const url = `${getApiBaseUrl()}${path}`;
  try {
    const response = await fetch(url, { cache: options.cache ?? "no-store" });
    const cacheStatus = response.headers.get("x-cache");

    if (!response.ok) {
      return {
        data: null,
        error:
          response.status === 404
            ? (options.notFoundMessage ?? DEFAULT_NOT_FOUND)
            : (options.errorMessage ?? DEFAULT_ERROR),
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
      error: options.networkErrorMessage ?? DEFAULT_NETWORK_ERROR,
      status: 503,
      cacheStatus: null,
    };
  }
}
