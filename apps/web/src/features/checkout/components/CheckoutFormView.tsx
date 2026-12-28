"use client";

import Link from "next/link";
import { Lock } from "lucide-react";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { CartAuthPrompt } from "@/features/cart/components/CartAuthPrompt";
import { CartEmptyState } from "@/features/cart/components/CartEmptyState";
import { CartSummaryCard } from "@/features/cart/components/CartSummaryCard";
import { useCart } from "@/features/cart/hooks/useCart";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { useCheckoutForm } from "../hooks/useCheckoutForm";
import { CheckoutConfirmation } from "./CheckoutConfirmation";
import { PaymentMethodSelector } from "./PaymentMethodSelector";
import { ShippingAddressFields } from "./ShippingAddressFields";

export function CheckoutFormView() {
  const { user, isHydrating } = useAuth();
  const { cart, isLoading } = useCart();
  const { form, onSubmit, serverError, placedOrder } = useCheckoutForm();
  const {
    register,
    formState: { errors, isSubmitting },
  } = form;

  if (placedOrder) {
    return (
      <div className="mx-auto max-w-6xl px-4 py-10">
        <CheckoutConfirmation order={placedOrder} />
      </div>
    );
  }

  if (isHydrating || (user && isLoading && !cart)) {
    return (
      <div className="mx-auto max-w-6xl px-4 py-10">
        <h1 className="text-3xl font-extrabold tracking-tight text-[var(--color-text)]">
          Оформлення замовлення
        </h1>
        <p className="mt-4 text-sm text-[var(--color-text-secondary)]">Завантажуємо дані…</p>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-6xl px-4 py-10">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <h1 className="text-3xl font-extrabold tracking-tight text-[var(--color-text)]">
          Оформлення замовлення
        </h1>
        <Link href="/cart" className="text-sm font-medium text-[var(--color-accent)] hover:underline">
          Повернутися до кошика
        </Link>
      </div>

      <div className="mt-6">
        {!user ? (
          <CartAuthPrompt nextPath="/checkout" />
        ) : !cart || cart.items.length === 0 ? (
          <CartEmptyState />
        ) : (
          <form onSubmit={onSubmit} noValidate className="grid gap-8 lg:grid-cols-12">
            <Card className="space-y-8 p-6 lg:col-span-8">
              {serverError && (
                <p
                  role="alert"
                  className="rounded-lg border border-red-200 bg-[var(--color-danger-bg)] px-4 py-3 text-sm font-medium text-[var(--color-danger)]"
                >
                  {serverError}
                </p>
              )}
              <ShippingAddressFields register={register} errors={errors.shippingAddress} />
              <PaymentMethodSelector register={register} error={errors.paymentMethod?.message} />
            </Card>

            <aside className="lg:col-span-4">
              <CartSummaryCard cart={cart}>
                <Button type="submit" size="lg" className="w-full" disabled={isSubmitting}>
                  <Lock aria-hidden="true" className="h-4 w-4" />
                  {isSubmitting ? "Оформлюємо…" : "Підтвердити та оплатити"}
                </Button>
                <p className="mt-2.5 text-center text-[11px] text-[var(--color-text-secondary)]">
                  Захищено <span className="font-medium">Idempotency-Key</span> від повторного списання.
                </p>
              </CartSummaryCard>
            </aside>
          </form>
        )}
      </div>
    </div>
  );
}
