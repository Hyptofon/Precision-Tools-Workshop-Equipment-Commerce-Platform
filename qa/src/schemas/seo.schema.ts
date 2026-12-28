import { z } from 'zod';

/** Strict Zod schema for JSON-LD `Product` structured data embedded in SSR product pages. */
export const productJsonLdSchema = z.object({
  '@context': z.literal('https://schema.org'),
  '@type': z.literal('Product'),
  name: z.string().min(1),
  description: z.string().min(1),
  sku: z.string().min(1),
  brand: z.object({
    '@type': z.literal('Brand'),
    name: z.string().min(1),
  }),
  offers: z.object({
    '@type': z.literal('Offer'),
    priceCurrency: z.literal('UAH'),
    price: z.union([z.number().positive(), z.string().regex(/^\d+(\.\d{1,2})?$/)]),
    availability: z.enum([
      'https://schema.org/InStock',
      'https://schema.org/OutOfStock',
    ]),
  }),
});

export type ProductJsonLd = z.infer<typeof productJsonLdSchema>;
