import { z } from 'zod';

export const userSchema = z
  .object({
    id: z.string().uuid(),
    email: z.string().email(),
    fullName: z.string().min(1),
    role: z.enum(['customer', 'admin']),
    createdAt: z.string().datetime({ offset: true }),
  })
  .strict();

export const authResponseSchema = z
  .object({
    accessToken: z.string().min(20),
    accessTokenExpiresAt: z.string().datetime({ offset: true }),
    user: userSchema,
  })
  .strict();

export type UserDto = z.infer<typeof userSchema>;
export type AuthResponseDto = z.infer<typeof authResponseSchema>;
