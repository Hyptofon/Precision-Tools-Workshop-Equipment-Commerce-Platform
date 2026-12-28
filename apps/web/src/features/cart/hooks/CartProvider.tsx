"use client";

import { createContext, useCallback, useEffect, useMemo, useState } from "react";
import { useAuth } from "@/features/auth/hooks/useAuth";
import type { ApiResult } from "@/lib/http/types";
import { cartApi } from "../api";
import { createUnauthorizedCartResult, resolveCartErrorMessage } from "../errorMessage";
import type { Cart, CartApiService } from "../types";

export interface CartContextValue {
  cart: Cart | null;
  itemCount: number;
  isLoading: boolean;
  isMutating: boolean;
  error: string | null;
  refreshCart: () => Promise<void>;
  addItem: (productId: string, quantity: number) => Promise<ApiResult<Cart>>;
  updateQuantity: (itemId: string, quantity: number) => Promise<ApiResult<Cart>>;
  removeItem: (itemId: string) => Promise<boolean>;
  clearCart: () => Promise<boolean>;
  clearLocalCart: () => void;
}

export const CartContext = createContext<CartContextValue | null>(null);

export interface CartProviderProps {
  children: React.ReactNode;
  service?: CartApiService;
}

/** Keeps the authenticated server-side cart synchronized with the in-memory JWT session. */
export function CartProvider({ children, service = cartApi }: CartProviderProps) {
  const { accessToken, isHydrating } = useAuth();
  const [cart, setCart] = useState<Cart | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [isMutating, setIsMutating] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const refreshCart = useCallback(async () => {
    if (!accessToken) {
      setCart(null);
      setError(null);
      return;
    }
    setIsLoading(true);
    const result = await service.getCart(accessToken);
    if (result.data) {
      setCart(result.data);
      setError(null);
    } else {
      setError(resolveCartErrorMessage(result));
    }
    setIsLoading(false);
  }, [accessToken, service]);

  useEffect(() => {
    if (!isHydrating) void refreshCart();
  }, [isHydrating, refreshCart]);

  const applyMutation = useCallback(async (op: (token: string) => Promise<ApiResult<Cart>>) => {
    if (!accessToken) return createUnauthorizedCartResult<Cart>();
    setIsMutating(true);
    const result = await op(accessToken);
    if (result.data) {
      setCart(result.data);
      setError(null);
    } else {
      setError(resolveCartErrorMessage(result));
    }
    setIsMutating(false);
    return result;
  }, [accessToken]);

  const runVoid = useCallback(async (op: (token: string) => Promise<ApiResult<void>>) => {
    if (!accessToken) return false;
    setIsMutating(true);
    const result = await op(accessToken);
    setIsMutating(false);
    if (result.error) {
      setError(resolveCartErrorMessage(result));
      return false;
    }
    await refreshCart();
    return true;
  }, [accessToken, refreshCart]);

  const addItem = useCallback((id: string, qty: number) => applyMutation((t) => service.addItem(t, { productId: id, quantity: qty })), [applyMutation, service]);
  const updateQuantity = useCallback((id: string, qty: number) => applyMutation((t) => service.updateItem(t, { itemId: id, quantity: qty })), [applyMutation, service]);
  const removeItem = useCallback((id: string) => runVoid((t) => service.removeItem(t, id)), [runVoid, service]);
  const clearCart = useCallback(() => runVoid((t) => service.clearCart(t)), [runVoid, service]);
  const clearLocalCart = useCallback(() => {
    setCart(null);
    setError(null);
  }, []);

  const itemCount = useMemo(() => cart?.items.reduce((sum, item) => sum + item.quantity, 0) ?? 0, [cart]);
  const value = useMemo<CartContextValue>(
    () => ({ cart, itemCount, isLoading, isMutating, error, refreshCart, addItem, updateQuantity, removeItem, clearCart, clearLocalCart }),
    [cart, itemCount, isLoading, isMutating, error, refreshCart, addItem, updateQuantity, removeItem, clearCart, clearLocalCart],
  );

  return <CartContext.Provider value={value}>{children}</CartContext.Provider>;
}
