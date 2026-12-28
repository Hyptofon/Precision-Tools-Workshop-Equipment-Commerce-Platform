import type { MetadataRoute } from "next";
import { fetchCategories, fetchProducts } from "@/features/catalog/api";
import { getSiteUrl } from "@/lib/env";

export const dynamic = "force-dynamic";

export default async function sitemap(): Promise<MetadataRoute.Sitemap> {
  const siteUrl = getSiteUrl();
  const now = new Date();

  const [productsResult, categoriesResult] = await Promise.all([
    fetchProducts({ page: 1, pageSize: 48 }),
    fetchCategories(),
  ]);

  const staticEntries: MetadataRoute.Sitemap = [
    {
      url: `${siteUrl}/`,
      lastModified: now,
      changeFrequency: "weekly",
      priority: 1,
    },
    {
      url: `${siteUrl}/catalog`,
      lastModified: now,
      changeFrequency: "daily",
      priority: 0.9,
    },
  ];

  const categoryEntries: MetadataRoute.Sitemap = (categoriesResult.data ?? []).map((category) => ({
    url: `${siteUrl}/catalog?categorySlug=${encodeURIComponent(category.slug)}`,
    lastModified: now,
    changeFrequency: "daily",
    priority: 0.8,
  }));

  const productEntries: MetadataRoute.Sitemap = (productsResult.data?.items ?? []).map(
    (product) => ({
      url: `${siteUrl}/products/${encodeURIComponent(product.slug)}`,
      lastModified: now,
      changeFrequency: "daily",
      priority: 0.8,
    }),
  );

  return [...staticEntries, ...categoryEntries, ...productEntries];
}
