export interface ApiResult<T> {
  data: T | null;
  error: string | null;
  status: number;
  cacheStatus: string | null;
}

export interface ApiRequestOptions {
  cache?: RequestCache;
  notFoundMessage?: string;
  errorMessage?: string;
  networkErrorMessage?: string;
}
