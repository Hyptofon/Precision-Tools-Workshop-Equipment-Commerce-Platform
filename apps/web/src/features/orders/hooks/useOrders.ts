"use client";

import { useCallback, useEffect, useState } from "react";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { ordersApi } from "../api";
import type { OrderSummary } from "../types";

export interface UseOrdersResult {
  orders: OrderSummary[];
  isLoading: boolean;
  error: string | null;
  reload: () => Promise<void>;
}

/** Loads the authenticated user's order history from `/api/v1/orders`. */
export function useOrders(): UseOrdersResult {
  const { accessToken, isHydrating } = useAuth();
  const [orders, setOrders] = useState<OrderSummary[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const reload = useCallback(async () => {
    if (!accessToken) {
      setOrders([]);
      setError(null);
      return;
    }

    setIsLoading(true);
    setError(null);
    const result = await ordersApi.listOrders(accessToken);
    if (result.data) {
      setOrders(result.data);
    } else {
      setOrders([]);
      setError(result.error ?? "Не вдалося завантажити історію замовлень.");
    }
    setIsLoading(false);
  }, [accessToken]);

  useEffect(() => {
    if (isHydrating) return;
    if (!accessToken) {
      setOrders([]);
      setError(null);
      return;
    }
    void reload();
  }, [isHydrating, accessToken, reload]);

  return { orders, isLoading, error, reload };
}
