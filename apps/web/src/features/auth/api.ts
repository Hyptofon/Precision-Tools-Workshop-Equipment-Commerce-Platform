import { requestJson } from "@/lib/http/apiClient";
import { authSessionSchema, userProfileSchema } from "./schemas";
import type { AuthApiService, LoginInput, RegisterInput } from "./types";

/**
 * Concrete HTTP implementation of {@link AuthApiService}.
 * Sends `credentials: "include"` so the HttpOnly refresh cookie travels automatically.
 */
export const authApi: AuthApiService = {
  register: (input: RegisterInput) =>
    requestJson("/api/v1/auth/register", (raw) => authSessionSchema.parse(raw), {
      method: "POST",
      body: input,
      credentials: "include",
    }),

  login: (input: LoginInput) =>
    requestJson("/api/v1/auth/login", (raw) => authSessionSchema.parse(raw), {
      method: "POST",
      body: input,
      credentials: "include",
    }),

  refresh: () =>
    requestJson("/api/v1/auth/refresh", (raw) => authSessionSchema.parse(raw), {
      method: "POST",
      body: {},
      credentials: "include",
    }),

  logout: () =>
    requestJson("/api/v1/auth/logout", () => undefined, {
      method: "POST",
      body: {},
      credentials: "include",
    }),

  me: (accessToken: string) =>
    requestJson("/api/v1/auth/me", (raw) => userProfileSchema.parse(raw), {
      method: "GET",
      headers: { Authorization: `Bearer ${accessToken}` },
      credentials: "include",
    }),
};
