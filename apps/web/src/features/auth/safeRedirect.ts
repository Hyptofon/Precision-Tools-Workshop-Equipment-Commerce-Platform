import { AUTH_ROUTES } from "./constants";

/**
 * Restricts post-auth redirects to internal relative paths to prevent open-redirect vulnerabilities.
 */
export function getSafeRedirectPath(rawNext: string | null | undefined): string {
  if (!rawNext || !rawNext.startsWith("/") || rawNext.startsWith("//")) {
    return AUTH_ROUTES.home;
  }
  return rawNext;
}
