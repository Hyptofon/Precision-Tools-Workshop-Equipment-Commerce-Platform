import { z } from "zod";

export const adminOrderSummarySchema = z.object({
  id: z.string().uuid(),
  orderNumber: z.string(),
  userId: z.string().uuid(),
  customerEmail: z.string().email(),
  status: z.string(),
  totalAmount: z.number(),
  currency: z.string(),
  itemCount: z.number().int(),
  createdAt: z.string(),
  updatedAt: z.string(),
});

export const pagedAdminOrdersSchema = z.object({
  items: z.array(adminOrderSummarySchema),
  page: z.number().int(),
  pageSize: z.number().int(),
  totalCount: z.number().int(),
  totalPages: z.number().int(),
});

export const auditEventSchema = z.object({
  id: z.string().uuid(),
  actorUserId: z.string().uuid(),
  action: z.string(),
  entityType: z.string(),
  entityId: z.string(),
  diffJson: z.string(),
  traceId: z.string(),
  createdAt: z.string(),
});

export const pagedAuditEventsSchema = z.object({
  items: z.array(auditEventSchema),
  page: z.number().int(),
  pageSize: z.number().int(),
  totalCount: z.number().int(),
  totalPages: z.number().int(),
});

const slugRegex = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

const baseProductFields = {
  name: z.string().trim().min(2, "Мінімум 2 символи.").max(200, "Максимум 200 символів."),
  shortDescription: z.string().trim().min(5, "Мінімум 5 символів.").max(500, "Максимум 500 символів."),
  description: z.string().trim().min(10, "Мінімум 10 символів."),
  price: z.coerce.number().positive("Ціна має бути більшою за 0."),
  stockQuantity: z.coerce.number().int("Має бути цілим числом.").min(0, "Залишок не може бути від'ємним."),
  categoryId: z.string().uuid("Оберіть категорію."),
  brandId: z.string().uuid("Оберіть бренд."),
  imageUrl: z.string().trim().min(1, "Вкажіть URL зображення.").max(500, "Максимум 500 символів."),
  imageAlt: z.string().trim().min(2, "Вкажіть alt-текст.").max(255, "Максимум 255 символів."),
};

export const createProductFormSchema = z.object({
  sku: z.string().trim().min(2, "Мінімум 2 символи.").max(64, "Максимум 64 символи."),
  slug: z
    .string()
    .trim()
    .regex(slugRegex, "Тільки малі латинські літери, цифри та дефіс.")
    .max(120),
  ...baseProductFields,
});

export const updateProductFormSchema = z.object({
  expectedVersion: z.coerce.number().int().positive(),
  ...baseProductFields,
  isActive: z.boolean(),
});
