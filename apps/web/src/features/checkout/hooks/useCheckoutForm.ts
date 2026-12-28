"use client";

import { useRef, useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { useCart } from "@/features/cart/hooks/useCart";
import { checkoutApi } from "../api";
import { resolveCheckoutErrorMessage } from "../errorMessage";
import { checkoutFormSchema } from "../schemas";
import type { CheckoutApiService, CheckoutFormValues, OrderDetail } from "../types";

function generateIdempotencyKey(): string {
  return typeof crypto !== "undefined" && typeof crypto.randomUUID === "function"
    ? crypto.randomUUID()
    : `torq-${Date.now()}-${Math.random().toString(16).slice(2)}`;
}

/**
 * Manages checkout validation, double-click prevention, and a stable `Idempotency-Key`
 * per identical payload (preserving the cart on 409/502/network failures).
 */
export function useCheckoutForm(service: CheckoutApiService = checkoutApi) {
  const { user, accessToken } = useAuth();
  const { clearLocalCart, refreshCart } = useCart();
  const [serverError, setServerError] = useState<string | null>(null);
  const [placedOrder, setPlacedOrder] = useState<OrderDetail | null>(null);
  const lastAttemptRef = useRef<{ payload: string; key: string } | null>(null);

  const form = useForm<CheckoutFormValues>({
    resolver: zodResolver(checkoutFormSchema),
    defaultValues: {
      shippingAddress: {
        recipientName: user?.fullName ?? "",
        phone: "",
        city: "",
        streetAddress: "",
        postalCode: "",
      },
      paymentMethod: "card",
    },
  });

  const onSubmit = form.handleSubmit(async (values) => {
    if (!accessToken) {
      setServerError("Сесія завершилася. Увійдіть повторно.");
      return;
    }

    setServerError(null);
    const payload = JSON.stringify(values);
    const idempotencyKey =
      lastAttemptRef.current?.payload === payload
        ? lastAttemptRef.current.key
        : generateIdempotencyKey();
    lastAttemptRef.current = { payload, key: idempotencyKey };

    const result = await service.placeOrder(accessToken, idempotencyKey, values);
    if (result.data) {
      setPlacedOrder(result.data);
      lastAttemptRef.current = null;
      clearLocalCart();
      return;
    }

    setServerError(resolveCheckoutErrorMessage(result));
    if (result.errorCode === "INSUFFICIENT_STOCK") {
      await refreshCart();
    }
  });

  return { form, onSubmit, serverError, placedOrder };
}
