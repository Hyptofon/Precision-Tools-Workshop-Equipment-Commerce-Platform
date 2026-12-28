import { requestJson } from "@/lib/http/apiClient";
import { cartSchema } from "./schemas";
import type { AddCartItemInput, CartApiService, UpdateCartItemInput } from "./types";

function authHeaders(accessToken: string): Record<string, string> {
  return { Authorization: `Bearer ${accessToken}` };
}

/**
 * Concrete HTTP implementation of {@link CartApiService}.
 * Totals, VAT, and shipping are always computed authoritatively by the server.
 */
export const cartApi: CartApiService = {
  getCart: (accessToken: string) =>
    requestJson("/api/v1/cart", (raw) => cartSchema.parse(raw), {
      method: "GET",
      headers: authHeaders(accessToken),
      credentials: "include",
    }),

  addItem: (accessToken: string, input: AddCartItemInput) =>
    requestJson("/api/v1/cart/items", (raw) => cartSchema.parse(raw), {
      method: "POST",
      headers: authHeaders(accessToken),
      body: input,
      credentials: "include",
    }),

  updateItem: (accessToken: string, input: UpdateCartItemInput) =>
    requestJson(`/api/v1/cart/items/${input.itemId}`, (raw) => cartSchema.parse(raw), {
      method: "PATCH",
      headers: authHeaders(accessToken),
      body: { quantity: input.quantity },
      credentials: "include",
    }),

  removeItem: (accessToken: string, itemId: string) =>
    requestJson(`/api/v1/cart/items/${itemId}`, () => undefined, {
      method: "DELETE",
      headers: authHeaders(accessToken),
      credentials: "include",
    }),

  clearCart: (accessToken: string) =>
    requestJson("/api/v1/cart", () => undefined, {
      method: "DELETE",
      headers: authHeaders(accessToken),
      credentials: "include",
    }),
};
