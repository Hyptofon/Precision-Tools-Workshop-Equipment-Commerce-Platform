"use client";

import { useCallback, useEffect, useState } from "react";
import { adminApi } from "../api";
import type { AdminApiService, PagedAdminOrders } from "../types";

export function useAdminOrders(
  accessToken: string | null,
  service: AdminApiService = adminApi,
) {
  const [data, setData] = useState<PagedAdminOrders | null>(null);
  const [statusFilter, setStatusFilter] = useState("");
  const [page, setPage] = useState(1);
  const [isLoading, setIsLoading] = useState(true);
  const [updatingId, setUpdatingId] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  const load = useCallback(async () => {
    if (!accessToken) return;
    setIsLoading(true);
    setError(null);
    const res = await service.fetchOrders(accessToken, {
      status: statusFilter || undefined,
      page,
      pageSize: 20,
    });
    if (res.error || !res.data) {
      setError(res.error ?? "Не вдалося завантажити замовлення.");
    } else {
      setData(res.data);
    }
    setIsLoading(false);
  }, [accessToken, page, service, statusFilter]);

  useEffect(() => {
    void load();
  }, [load]);

  const changeFilter = useCallback((nextStatus: string) => {
    setStatusFilter(nextStatus);
    setPage(1);
  }, []);

  const transitionStatus = useCallback(
    async (orderId: string, nextStatus: string) => {
      if (!accessToken) return;
      setUpdatingId(orderId);
      setError(null);
      setNotice(null);
      const res = await service.updateOrderStatus(accessToken, orderId, nextStatus);
      setUpdatingId(null);
      if (res.error || !res.data) {
        setError(res.error ?? "Не вдалося змінити статус.");
        return;
      }
      setNotice(`Статус замовлення ${res.data.orderNumber} змінено на «${res.data.status}».`);
      await load();
    },
    [accessToken, load, service],
  );

  return {
    data,
    statusFilter,
    changeFilter,
    page,
    setPage,
    isLoading,
    updatingId,
    error,
    notice,
    reload: load,
    transitionStatus,
  };
}
