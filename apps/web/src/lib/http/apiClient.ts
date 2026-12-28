import { getApiBaseUrl } from "@/lib/env";
import { parseProblemDetails } from "./parseProblemDetails";
import type { ApiRequestOptions, ApiResult } from "./types";

const DEFAULT_NOT_FOUND = "Ресурс не знайдено.";
const DEFAULT_ERROR = "Не вдалося виконати запит. Спробуйте пізніше.";
const DEFAULT_NETWORK_ERROR = "Сервер тимчасово недоступний.";

function parseRetryAfter(headerValue: string | null): number | null {
  if (!headerValue) return null;
  const parsed = Number.parseInt(headerValue, 10);
  return Number.isFinite(parsed) && parsed > 0 ? parsed : null;
}

/**
 * Shared HTTP client enforcing the Docker SSR / Browser base URL split
 * and structured RFC 7807 error mapping without leaking raw stack traces.
 */
export async function requestJson<T>(
  path: string,
  parse: (data: unknown) => T,
  options: ApiRequestOptions = {},
): Promise<ApiResult<T>> {
  const url = `${getApiBaseUrl()}${path}`;
  const headers: Record<string, string> = { ...options.headers };
  const hasBody = options.body !== undefined;
  if (hasBody && !headers["Content-Type"]) {
    headers["Content-Type"] = "application/json";
  }

  try {
    const response = await fetch(url, {
      method: options.method ?? "GET",
      headers,
      body: hasBody ? JSON.stringify(options.body) : undefined,
      credentials: options.credentials,
      cache: options.cache ?? "no-store",
    });
    const cacheStatus = response.headers.get("x-cache");

    if (!response.ok) {
      const problem = await parseProblemDetails(response);
      return {
        data: null,
        error:
          response.status === 404
            ? (options.notFoundMessage ?? problem.detail ?? DEFAULT_NOT_FOUND)
            : (options.errorMessage ?? problem.detail ?? DEFAULT_ERROR),
        errorCode: problem.errorCode,
        status: response.status,
        cacheStatus,
        retryAfter: parseRetryAfter(response.headers.get("retry-after")),
        fieldErrors: problem.fieldErrors,
      };
    }

    if (response.status === 204) {
      return {
        data: parse(undefined),
        error: null,
        errorCode: null,
        status: 204,
        cacheStatus,
        retryAfter: null,
        fieldErrors: null,
      };
    }

    const raw: unknown = await response.json();
    return {
      data: parse(raw),
      error: null,
      errorCode: null,
      status: response.status,
      cacheStatus,
      retryAfter: null,
      fieldErrors: null,
    };
  } catch {
    return {
      data: null,
      error: options.networkErrorMessage ?? DEFAULT_NETWORK_ERROR,
      errorCode: "NETWORK_ERROR",
      status: 503,
      cacheStatus: null,
      retryAfter: null,
      fieldErrors: null,
    };
  }
}
