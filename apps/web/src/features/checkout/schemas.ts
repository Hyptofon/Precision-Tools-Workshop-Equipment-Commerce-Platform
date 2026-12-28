import { z } from "zod";

export const shippingAddressSchema = z.object({
  recipientName: z
    .string()
    .trim()
    .min(2, "Вкажіть ім’я та прізвище отримувача.")
    .max(150, "Максимум 150 символів."),
  phone: z
    .string()
    .trim()
    .min(7, "Вкажіть контактний номер телефону.")
    .max(32, "Максимум 32 символи."),
  city: z
    .string()
    .trim()
    .min(2, "Вкажіть місто доставки.")
    .max(100, "Максимум 100 символів."),
  streetAddress: z
    .string()
    .trim()
    .min(5, "Вкажіть вулицю, будинок або номер відділення.")
    .max(250, "Максимум 250 символів."),
  postalCode: z
    .string()
    .trim()
    .min(4, "Вкажіть поштовий індекс.")
    .max(20, "Максимум 20 символів."),
});

export const checkoutFormSchema = z.object({
  shippingAddress: shippingAddressSchema,
  paymentMethod: z.enum(["card", "bank_transfer", "cod"]),
});

export const orderItemSchema = z.object({
  id: z.string().uuid(),
  productId: z.string().uuid(),
  productSku: z.string(),
  productName: z.string(),
  unitPrice: z.number(),
  quantity: z.number().int().positive(),
  lineTotal: z.number(),
});

export const orderDetailSchema = z.object({
  id: z.string().uuid(),
  orderNumber: z.string(),
  status: z.string(),
  subtotal: z.number(),
  taxAmount: z.number(),
  shippingAmount: z.number(),
  totalAmount: z.number(),
  currency: z.string(),
  shippingAddress: shippingAddressSchema,
  paymentReference: z.string(),
  invoiceUrl: z.string(),
  items: z.array(orderItemSchema),
  createdAt: z.string(),
});
