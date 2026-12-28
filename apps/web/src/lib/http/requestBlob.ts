import { getApiBaseUrl } from "@/lib/env";
import { parseProblemDetails } from "./parseProblemDetails";

export interface BlobDownloadResult {
  blob: Blob | null;
  fileName: string | null;
  error: string | null;
  errorCode: string | null;
  status: number;
}

const DEFAULT_ERROR = "Не вдалося завантажити файл. Спробуйте пізніше.";
const DEFAULT_NETWORK_ERROR = "Сервер тимчасово недоступний.";

function extractFileName(contentDisposition: string | null): string | null {
  if (!contentDisposition) return null;
  const utf8Match = /filename\*=UTF-8''([^;]+)/i.exec(contentDisposition);
  if (utf8Match?.[1]) {
    try {
      return decodeURIComponent(utf8Match[1].trim());
    } catch {
      return utf8Match[1].trim();
    }
  }
  const plainMatch = /filename="?([^";]+)"?/i.exec(contentDisposition);
  return plainMatch?.[1]?.trim() ?? null;
}

/**
 * Downloads an authenticated binary resource (e.g., PDF invoice)
 * enforcing the Docker SSR/browser base URL split and RFC 7807 error parsing.
 */
export async function requestBlob(
  path: string,
  options: {
    headers?: Record<string, string>;
    credentials?: RequestCredentials;
    fallbackFileName?: string;
    notFoundMessage?: string;
    forbiddenMessage?: string;
  } = {},
): Promise<BlobDownloadResult> {
  try {
    const response = await fetch(`${getApiBaseUrl()}${path}`, {
      method: "GET",
      headers: options.headers,
      credentials: options.credentials,
      cache: "no-store",
    });

    if (!response.ok) {
      const problem = await parseProblemDetails(response);
      const fallback =
        response.status === 403
          ? (options.forbiddenMessage ?? "Недостатньо прав для доступу до цього файлу.")
          : response.status === 404
            ? (options.notFoundMessage ?? "Файл не знайдено.")
            : DEFAULT_ERROR;
      return {
        blob: null,
        fileName: null,
        error: problem.detail ?? fallback,
        errorCode: problem.errorCode,
        status: response.status,
      };
    }

    const blob = await response.blob();
    const fileName =
      extractFileName(response.headers.get("content-disposition")) ??
      options.fallbackFileName ??
      "download.bin";

    return { blob, fileName, error: null, errorCode: null, status: response.status };
  } catch {
    return {
      blob: null,
      fileName: null,
      error: DEFAULT_NETWORK_ERROR,
      errorCode: "NETWORK_ERROR",
      status: 503,
    };
  }
}
