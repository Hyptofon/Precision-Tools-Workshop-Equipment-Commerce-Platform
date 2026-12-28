"use client";

import Link from "next/link";
import { ArrowRight, Trash2 } from "lucide-react";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { Button } from "@/components/ui/button";
import { useCart } from "../hooks/useCart";
import { CartAuthPrompt } from "./CartAuthPrompt";
import { CartEmptyState } from "./CartEmptyState";
import { CartItemRow } from "./CartItemRow";
import { CartSummaryCard } from "./CartSummaryCard";

export function CartPageView() {
  const { user, isHydrating } = useAuth();
  const { cart, isLoading, isMutating, error, updateQuantity, removeItem, clearCart } = useCart();

  if (isHydrating || (user && isLoading && !cart)) {
    return (
      <div className="mx-auto max-w-6xl px-4 py-10">
        <h1 className="text-3xl font-extrabold tracking-tight text-[var(--color-text)]">Кошик</h1>
        <p className="mt-4 text-sm text-[var(--color-text-secondary)]">Завантажуємо кошик…</p>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-6xl px-4 py-10">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <h1 className="text-3xl font-extrabold tracking-tight text-[var(--color-text)]">Кошик</h1>
        {user && cart && cart.items.length > 0 && (
          <Button type="button" variant="ghost" size="sm" disabled={isMutating} onClick={() => void clearCart()}>
            <Trash2 aria-hidden="true" className="h-4 w-4" />
            Очистити кошик
          </Button>
        )}
      </div>

      {error && (
        <p role="alert" className="mt-4 rounded-lg border border-red-200 bg-[var(--color-danger-bg)] px-4 py-3 text-sm font-medium text-[var(--color-danger)]">
          {error}
        </p>
      )}

      <div className="mt-6">
        {!user ? (
          <CartAuthPrompt nextPath="/cart" />
        ) : !cart || cart.items.length === 0 ? (
          <CartEmptyState />
        ) : (
          <div className="grid gap-8 lg:grid-cols-12">
            <section aria-label="Товари в кошику" className="space-y-4 lg:col-span-8">
              {cart.items.map((item) => (
                <CartItemRow
                  key={item.id}
                  item={item}
                  disabled={isMutating}
                  onUpdateQuantity={(id, qty) => void updateQuantity(id, qty)}
                  onRemove={(id) => void removeItem(id)}
                />
              ))}
            </section>
            <aside className="lg:col-span-4">
              <CartSummaryCard cart={cart}>
                <Button asChild size="lg" className="w-full">
                  <Link href="/checkout">
                    Оформити замовлення
                    <ArrowRight aria-hidden="true" className="h-4 w-4" />
                  </Link>
                </Button>
              </CartSummaryCard>
            </aside>
          </div>
        )}
      </div>
    </div>
  );
}
