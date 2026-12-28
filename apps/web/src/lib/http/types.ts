export interface ApiResult<T> {
  data: T | null;
  error: string | null;
  errorCode: string | null;
  status: number;
  cacheStatus: string | null;
  retryAfter: number | null;
  fieldErrors: Record<string, string[]> | null;
}

export interface ApiRequestOptions {
  method?: "GET" | "POST" | "PUT" | "PATCH" | "DELETE";
  body?: unknown;
  headers?: Record<string, string>;
  credentials?: RequestCredentials;
  cache?: RequestCache;
  notFoundMessage?: string;
  errorMessage?: string;
  networkErrorMessage?: string;
}
