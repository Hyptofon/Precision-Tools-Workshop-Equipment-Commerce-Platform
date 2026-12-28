import { getSiteUrl } from "@/lib/env";
import type { ProductDetail } from "./types";

function clampText(input: string, maxLength: number): string {
  const trimmed = input.trim();
  if (trimmed.length <= maxLength) return trimmed;
  return `${trimmed.slice(0, maxLength - 1).trimEnd()}…`;
}

/** Builds a unique 30–65 character HTML title for a product detail page. */
export function buildProductTitle(product: ProductDetail): string {
  const withBrand = `${product.name} | TORQ`;
  if (withBrand.length <= 65 && withBrand.length >= 30) {
    return withBrand;
  }
  if (withBrand.length > 65) {
    return clampText(product.name, 58) + " | TORQ";
  }
  return clampText(`${product.name} — ${product.categoryName} | TORQ`, 65);
}

/** Builds a unique 70–160 character meta description for a product detail page. */
export function buildProductDescription(product: ProductDetail): string {
  const base = `${product.shortDescription} Бренд: ${product.brandName}. Категорія: ${product.categoryName}. Купити в магазині TORQ із гарантією наявності.`;
  return clampText(base, 160);
}

/** Builds a valid schema.org/Product JSON-LD object for search engines. */
export function buildProductJsonLd(product: ProductDetail) {
  const siteUrl = getSiteUrl();
  const absoluteImageUrl = product.imageUrl.startsWith("http")
    ? product.imageUrl
    : `${siteUrl}${product.imageUrl}`;

  return {
    "@context": "https://schema.org",
    "@type": "Product",
    name: product.name,
    sku: product.sku,
    description: product.description,
    image: absoluteImageUrl,
    brand: {
      "@type": "Brand",
      name: product.brandName,
    },
    category: product.categoryName,
    offers: {
      "@type": "Offer",
      url: `${siteUrl}/products/${encodeURIComponent(product.slug)}`,
      priceCurrency: "UAH",
      price: product.price.toFixed(2),
      availability: product.inStock
        ? "https://schema.org/InStock"
        : "https://schema.org/OutOfStock",
    },
  };
}
