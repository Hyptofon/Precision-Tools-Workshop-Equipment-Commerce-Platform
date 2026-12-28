"use client";

import { useCallback, useEffect, useState } from "react";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { ordersApi } from "../api";
import type { OrderDetail } from "../types";

export interface UseOrderDetailResult {
  order: OrderDetail | null;
  isLoading: boolean;
  error: string | null;
  errorStatus: number | null;
  isDownloadingInvoice: boolean;
  invoiceError: string | null;
  downloadInvoice: () => Promise<void>;
}

/** Loads a single order detail and handles ownership-guarded PDF invoice downloads. */
export function useOrderDetail(orderId: string): UseOrderDetailResult {
  const { accessToken, isHydrating } = useAuth();
  const [order, setOrder] = useState<OrderDetail | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [errorStatus, setErrorStatus] = useState<number | null>(null);
  const [isDownloadingInvoice, setIsDownloadingInvoice] = useState(false);
  const [invoiceError, setInvoiceError] = useState<string | null>(null);

  useEffect(() => {
    if (isHydrating) return;
    if (!accessToken) {
      setOrder(null);
      setError(null);
      setErrorStatus(null);
      return;
    }

    let cancelled = false;
    setIsLoading(true);
    setError(null);
    setErrorStatus(null);

    void ordersApi.getOrder(accessToken, orderId).then((result) => {
      if (cancelled) return;
      if (result.data) {
        setOrder(result.data);
      } else {
        setOrder(null);
        setError(result.error ?? "Не вдалося завантажити замовлення.");
        setErrorStatus(result.status);
      }
      setIsLoading(false);
    });

    return () => {
      cancelled = true;
    };
  }, [accessToken, isHydrating, orderId]);

  const downloadInvoice = useCallback(async () => {
    if (!accessToken || isDownloadingInvoice) return;
    setIsDownloadingInvoice(true);
    setInvoiceError(null);

    const result = await ordersApi.downloadInvoice(accessToken, orderId, order?.orderNumber);
    if (result.blob && result.fileName) {
      const objectUrl = URL.createObjectURL(result.blob);
      const link = document.createElement("a");
      link.href = objectUrl;
      link.download = result.fileName;
      document.body.appendChild(link);
      link.click();
      link.remove();
      setTimeout(() => URL.revokeObjectURL(objectUrl), 1000);
    } else {
      setInvoiceError(result.error ?? "Не вдалося завантажити PDF-інвойс.");
    }

    setIsDownloadingInvoice(false);
  }, [accessToken, isDownloadingInvoice, order?.orderNumber, orderId]);

  return {
    order,
    isLoading,
    error,
    errorStatus,
    isDownloadingInvoice,
    invoiceError,
    downloadInvoice,
  };
}
