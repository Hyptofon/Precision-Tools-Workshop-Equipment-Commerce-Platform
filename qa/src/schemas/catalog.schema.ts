import { z } from 'zod';

export const catalogFacetSchema = z
  .object({
    id: z.string().uuid(),
    name: z.string().min(1),
    slug: z.string().min(1),
  })
  .strict();

export const productSummarySchema = z
  .object({
    id: z.string().uuid(),
    sku: z.string().min(1),
    slug: z.string().min(1),
    name: z.string().min(1),
    shortDescription: z.string().min(1),
    price: z.number().positive(),
    stockQuantity: z.number().int().nonnegative(),
    inStock: z.boolean(),
    categoryName: z.string().min(1),
    categorySlug: z.string().min(1),
    brandName: z.string().min(1),
    brandSlug: z.string().min(1),
    imageUrl: z.string().min(1),
    imageAlt: z.string().min(1),
  })
  .strict();

export const productDetailSchema = productSummarySchema
  .extend({
    description: z.string().min(1),
    version: z.number().int().positive(),
    updatedAt: z.string().datetime({ offset: true }),
  })
  .strict();

export const pagedResultSchema = <T extends z.ZodTypeAny>(itemSchema: T) =>
  z
    .object({
      items: z.array(itemSchema),
      page: z.number().int().positive(),
      pageSize: z.number().int().positive(),
      totalCount: z.number().int().nonnegative(),
      totalPages: z.number().int().nonnegative(),
    })
    .strict();

export const pagedProductsSchema = pagedResultSchema(productSummarySchema);
export const catalogFacetListSchema = z.array(catalogFacetSchema);

export type ProductSummaryDto = z.infer<typeof productSummarySchema>;
export type ProductDetailDto = z.infer<typeof productDetailSchema>;
