"use client";

import Link from "next/link";
import { PackageOpen } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { useOrders } from "../hooks/useOrders";
import { OrderCard } from "./OrderCard";
import { OrdersAuthPrompt } from "./OrdersAuthPrompt";

export function OrdersListView() {
  const { user, isHydrating } = useAuth();
  const { orders, isLoading, error, reload } = useOrders();

  if (isHydrating) {
    return (
      <div className="py-16 text-center text-sm text-[var(--color-text-secondary)]">
        Перевіряємо сесію...
      </div>
    );
  }

  if (!user) {
    return <OrdersAuthPrompt nextPath="/account/orders" />;
  }

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-3xl font-extrabold tracking-tight text-[var(--color-text)]">
          Мої замовлення
        </h1>
        <p className="mt-1 text-sm text-[var(--color-text-secondary)]">
          Історія ваших покупок та швидке завантаження PDF-інвойсів.
        </p>
      </div>

      {error ? (
        <div
          role="alert"
          className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-900"
        >
          <span>{error}</span>
          <Button type="button" variant="outline" size="sm" onClick={() => void reload()}>
            Спробувати ще раз
          </Button>
        </div>
      ) : null}

      {isLoading ? (
        <div className="py-12 text-center text-sm text-[var(--color-text-secondary)]">
          Завантажуємо замовлення...
        </div>
      ) : orders.length === 0 && !error ? (
        <Card className="mx-auto max-w-lg p-10 text-center">
          <PackageOpen aria-hidden="true" className="mx-auto h-10 w-10 text-[var(--color-text-secondary)]" />
          <h2 className="mt-4 text-lg font-semibold text-[var(--color-text)]">
            Замовлень поки немає
          </h2>
          <p className="mt-2 text-sm text-[var(--color-text-secondary)]">
            Оберіть професійні інструменти у каталозі та оформіть перше замовлення.
          </p>
          <Button asChild size="lg" className="mt-6">
            <Link href="/catalog">Перейти до каталогу</Link>
          </Button>
        </Card>
      ) : (
        <ul className="space-y-3">
          {orders.map((order) => (
            <li key={order.id}>
              <OrderCard order={order} />
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
