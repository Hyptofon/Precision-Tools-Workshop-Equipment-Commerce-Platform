import { z } from "zod";

export const productSummarySchema = z.object({
  id: z.string().uuid(),
  sku: z.string(),
  slug: z.string(),
  name: z.string(),
  shortDescription: z.string(),
  price: z.number(),
  stockQuantity: z.number().int(),
  inStock: z.boolean(),
  categoryName: z.string(),
  categorySlug: z.string(),
  brandName: z.string(),
  brandSlug: z.string(),
  imageUrl: z.string(),
  imageAlt: z.string(),
});

export const productDetailSchema = productSummarySchema.extend({
  description: z.string(),
  version: z.number().int(),
  updatedAt: z.string(),
});

export const pagedProductsSchema = z.object({
  items: z.array(productSummarySchema),
  page: z.number().int(),
  pageSize: z.number().int(),
  totalCount: z.number().int(),
  totalPages: z.number().int(),
});

export const catalogFacetSchema = z.object({
  id: z.string().uuid(),
  name: z.string(),
  slug: z.string(),
});

export const catalogFacetListSchema = z.array(catalogFacetSchema);
