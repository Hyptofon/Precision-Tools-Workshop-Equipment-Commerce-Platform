import { AUTH_ERROR_MESSAGES } from "./constants";

/** Resolves a user-facing Ukrainian error message from an API error response. */
export function resolveAuthErrorMessage(
  errorCode: string | null,
  fallback: string | null,
  retryAfter: number | null,
): string {
  if (errorCode === "RATE_LIMIT_EXCEEDED" && retryAfter) {
    return `Забагато спроб входу. Повторіть спробу через ${retryAfter} с.`;
  }
  if (errorCode && AUTH_ERROR_MESSAGES[errorCode]) {
    return AUTH_ERROR_MESSAGES[errorCode];
  }
  return fallback ?? "Сталася помилка. Спробуйте ще раз.";
}
