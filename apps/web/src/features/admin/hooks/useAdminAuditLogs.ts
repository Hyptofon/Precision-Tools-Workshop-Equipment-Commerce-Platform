"use client";

import { useCallback, useEffect, useState } from "react";
import { adminApi } from "../api";
import type { AdminApiService, PagedAuditEvents } from "../types";

export function useAdminAuditLogs(
  accessToken: string | null,
  service: AdminApiService = adminApi,
) {
  const [data, setData] = useState<PagedAuditEvents | null>(null);
  const [page, setPage] = useState(1);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    if (!accessToken) return;
    setIsLoading(true);
    setError(null);
    const res = await service.fetchAuditLogs(accessToken, { page, pageSize: 20 });
    if (res.error || !res.data) {
      setError(res.error ?? "Не вдалося завантажити аудит-лог.");
    } else {
      setData(res.data);
    }
    setIsLoading(false);
  }, [accessToken, page, service]);

  useEffect(() => {
    void load();
  }, [load]);

  return { data, page, setPage, isLoading, error, reload: load };
}
