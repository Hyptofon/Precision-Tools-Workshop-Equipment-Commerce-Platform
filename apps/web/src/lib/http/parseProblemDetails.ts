export interface ParsedProblemDetails {
  errorCode: string | null;
  detail: string | null;
  fieldErrors: Record<string, string[]> | null;
}

/**
 * Safely extracts RFC 7807 fields (`errorCode`, `detail`, `errors`)
 * from an API error response without leaking raw payloads.
 */
export async function parseProblemDetails(
  response: Response,
): Promise<ParsedProblemDetails> {
  try {
    const raw: unknown = await response.json();
    if (!raw || typeof raw !== "object") {
      return { errorCode: null, detail: null, fieldErrors: null };
    }

    const record = raw as Record<string, unknown>;
    const errorCode =
      typeof record.errorCode === "string" ? record.errorCode : null;
    const detail = typeof record.detail === "string" ? record.detail : null;
    const fieldErrors = extractFieldErrors(record.errors);

    return { errorCode, detail, fieldErrors };
  } catch {
    return { errorCode: null, detail: null, fieldErrors: null };
  }
}

function extractFieldErrors(value: unknown): Record<string, string[]> | null {
  if (!value || typeof value !== "object") {
    return null;
  }

  const result: Record<string, string[]> = {};
  for (const [key, messages] of Object.entries(value as Record<string, unknown>)) {
    if (Array.isArray(messages)) {
      result[key] = messages.filter((item): item is string => typeof item === "string");
    }
  }

  return Object.keys(result).length > 0 ? result : null;
}
