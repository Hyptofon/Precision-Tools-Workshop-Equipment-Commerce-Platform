/**
 * API URL helper enforcing the Docker SSR / Browser split:
 * - Server Components (inside Docker network) MUST use INTERNAL_API_URL (http://api:8080).
 * - Client Components (user browser) MUST use NEXT_PUBLIC_API_URL (http://localhost:8080).
 */
export function getApiBaseUrl(): string {
  if (typeof window === "undefined") {
    return (
      process.env.INTERNAL_API_URL ??
      process.env.NEXT_PUBLIC_API_URL ??
      "http://localhost:8080"
    ).replace(/\/$/, "");
  }
  return (process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:8080").replace(/\/$/, "");
}

/**
 * Canonical public site URL used for SEO metadata (canonical links, OpenGraph, sitemap, robots).
 */
export function getSiteUrl(): string {
  return (process.env.NEXT_PUBLIC_SITE_URL ?? "http://localhost:13000").replace(/\/$/, "");
}
