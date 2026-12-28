import type { z } from "zod";
import type { ApiResult } from "@/lib/http/types";
import type { cartItemSchema, cartSchema } from "./schemas";

export type CartItem = z.infer<typeof cartItemSchema>;
export type Cart = z.infer<typeof cartSchema>;

export interface AddCartItemInput {
  productId: string;
  quantity: number;
}

export interface UpdateCartItemInput {
  itemId: string;
  quantity: number;
}

/** Dependency-inversion contract for authenticated shopping cart API access. */
export interface CartApiService {
  getCart(accessToken: string): Promise<ApiResult<Cart>>;
  addItem(accessToken: string, input: AddCartItemInput): Promise<ApiResult<Cart>>;
  updateItem(accessToken: string, input: UpdateCartItemInput): Promise<ApiResult<Cart>>;
  removeItem(accessToken: string, itemId: string): Promise<ApiResult<void>>;
  clearCart(accessToken: string): Promise<ApiResult<void>>;
}
