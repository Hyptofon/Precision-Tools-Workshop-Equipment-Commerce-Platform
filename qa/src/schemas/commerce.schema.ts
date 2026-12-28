import { z } from 'zod';
import { pagedResultSchema } from './catalog.schema';

export const cartItemSchema = z
  .object({
    id: z.string().uuid(),
    productId: z.string().uuid(),
    sku: z.string().min(1),
    slug: z.string().min(1),
    productName: z.string().min(1),
    unitPrice: z.number().positive(),
    quantity: z.number().int().positive(),
    availableStock: z.number().int().nonnegative(),
    lineTotal: z.number().positive(),
    imageUrl: z.string().min(1),
    imageAlt: z.string().min(1),
  })
  .strict();

export const cartSchema = z
  .object({
    items: z.array(cartItemSchema),
    subtotal: z.number().nonnegative(),
    taxAmount: z.number().nonnegative(),
    shippingAmount: z.number().nonnegative(),
    totalAmount: z.number().nonnegative(),
    currency: z.literal('UAH'),
  })
  .strict();

export const shippingAddressSchema = z
  .object({
    recipientName: z.string().min(1),
    phone: z.string().min(1),
    city: z.string().min(1),
    streetAddress: z.string().min(1),
    postalCode: z.string().min(1),
  })
  .strict();

export const orderItemSchema = z
  .object({
    id: z.string().uuid(),
    productId: z.string().uuid(),
    productSku: z.string().min(1),
    productName: z.string().min(1),
    unitPrice: z.number().positive(),
    quantity: z.number().int().positive(),
    lineTotal: z.number().positive(),
  })
  .strict();

export const orderSummarySchema = z
  .object({
    id: z.string().uuid(),
    orderNumber: z.string().min(1),
    status: z.enum(['paid', 'processing', 'shipped', 'delivered', 'cancelled']),
    totalAmount: z.number().positive(),
    currency: z.literal('UAH'),
    itemCount: z.number().int().positive(),
    createdAt: z.string().datetime({ offset: true }),
  })
  .strict();

export const orderDetailSchema = z
  .object({
    id: z.string().uuid(),
    orderNumber: z.string().min(1),
    status: z.enum(['paid', 'processing', 'shipped', 'delivered', 'cancelled']),
    subtotal: z.number().positive(),
    taxAmount: z.number().nonnegative(),
    shippingAmount: z.number().nonnegative(),
    totalAmount: z.number().positive(),
    currency: z.literal('UAH'),
    shippingAddress: shippingAddressSchema,
    paymentReference: z.string().min(1),
    invoiceUrl: z.string().startsWith('/api/v1/orders/'),
    items: z.array(orderItemSchema).min(1),
    createdAt: z.string().datetime({ offset: true }),
  })
  .strict();

export const adminOrderSummarySchema = z
  .object({
    id: z.string().uuid(),
    orderNumber: z.string().min(1),
    userId: z.string().uuid(),
    customerEmail: z.string().email(),
    status: z.enum(['paid', 'processing', 'shipped', 'delivered', 'cancelled']),
    totalAmount: z.number().positive(),
    currency: z.literal('UAH'),
    itemCount: z.number().int().positive(),
    createdAt: z.string().datetime({ offset: true }),
    updatedAt: z.string().datetime({ offset: true }),
  })
  .strict();

export const auditEventSchema = z
  .object({
    id: z.string().uuid(),
    actorUserId: z.string().uuid(),
    action: z.string().min(1),
    entityType: z.string().min(1),
    entityId: z.string().min(1),
    diffJson: z.string().min(1),
    traceId: z.string().min(1),
    createdAt: z.string().datetime({ offset: true }),
  })
  .strict();

export const pagedAdminOrdersSchema = pagedResultSchema(adminOrderSummarySchema);
export const pagedAuditEventsSchema = pagedResultSchema(auditEventSchema);
export type OrderDetailDto = z.infer<typeof orderDetailSchema>;
