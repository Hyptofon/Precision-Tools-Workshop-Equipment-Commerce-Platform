import { z } from "zod";
import { EMAIL_DOMAIN_REGEX } from "./constants";

export const userProfileSchema = z.object({
  id: z.string().uuid(),
  email: z.string().email(),
  fullName: z.string().min(1),
  role: z.string().min(1),
  createdAt: z.string().min(1),
});

export const authSessionSchema = z.object({
  accessToken: z.string().min(1),
  accessTokenExpiresAt: z.string().min(1),
  user: userProfileSchema,
});

export const loginFormSchema = z.object({
  email: z
    .string()
    .trim()
    .min(1, "Введіть email.")
    .max(255, "Email занадто довгий.")
    .regex(EMAIL_DOMAIN_REGEX, "Вкажіть коректний email із доменом (наприклад, user@example.com)."),
  password: z.string().min(1, "Введіть пароль."),
});

export const registerFormSchema = z.object({
  fullName: z
    .string()
    .trim()
    .min(2, "Ім’я має містити щонайменше 2 символи.")
    .max(150, "Ім’я занадто довге."),
  email: z
    .string()
    .trim()
    .min(1, "Введіть email.")
    .max(255, "Email занадто довгий.")
    .regex(EMAIL_DOMAIN_REGEX, "Вкажіть коректний email із доменом (наприклад, user@example.com)."),
  password: z
    .string()
    .min(8, "Пароль має містити щонайменше 8 символів.")
    .max(128, "Пароль занадто довгий.")
    .regex(/[A-Z]/, "Додайте хоча б одну велику літеру (A–Z).")
    .regex(/[a-z]/, "Додайте хоча б одну малу літеру (a–z).")
    .regex(/[0-9]/, "Додайте хоча б одну цифру (0–9).")
    .regex(/[^a-zA-Z0-9]/, "Додайте хоча б один спеціальний символ."),
});

export type LoginFormValues = z.infer<typeof loginFormSchema>;
export type RegisterFormValues = z.infer<typeof registerFormSchema>;
