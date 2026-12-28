"use client";

import Link from "next/link";
import { ArrowLeft, Download } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { formatDateTimeUk } from "@/lib/formatters/date";
import { useOrderDetail } from "../hooks/useOrderDetail";
import { OrderItemsBreakdown } from "./OrderItemsBreakdown";
import { OrderStatusBadge } from "./OrderStatusBadge";
import { OrdersAuthPrompt } from "./OrdersAuthPrompt";

export interface OrderDetailViewProps {
  orderId: string;
}

export function OrderDetailView({ orderId }: OrderDetailViewProps) {
  const { user, isHydrating } = useAuth();
  const { order, isLoading, error, isDownloadingInvoice, invoiceError, downloadInvoice } =
    useOrderDetail(orderId);

  if (isHydrating) {
    return (
      <div className="py-16 text-center text-sm text-[var(--color-text-secondary)]">
        Перевіряємо сесію...
      </div>
    );
  }

  if (!user) {
    return <OrdersAuthPrompt nextPath={`/account/orders/${orderId}`} />;
  }

  return (
    <div className="space-y-6">
      <Link
        href="/account/orders"
        className="inline-flex items-center gap-1.5 text-sm font-medium text-[var(--color-text-secondary)] hover:text-[var(--color-text)] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[var(--color-accent)]"
      >
        <ArrowLeft aria-hidden="true" className="h-4 w-4" />
        Назад до замовлень
      </Link>

      {isLoading ? (
        <div className="py-12 text-center text-sm text-[var(--color-text-secondary)]">
          Завантажуємо деталі замовлення...
        </div>
      ) : error || !order ? (
        <div role="alert" className="rounded-xl border border-red-200 bg-red-50 p-5 text-sm text-red-900">
          {error ?? "Замовлення не знайдено."}
        </div>
      ) : (
        <Card className="p-6 sm:p-8">
          <div className="flex flex-wrap items-start justify-between gap-4">
            <div>
              <div className="flex flex-wrap items-center gap-3">
                <h1 className="tabular-nums text-2xl font-extrabold tracking-tight text-[var(--color-text)]">
                  {order.orderNumber}
                </h1>
                <OrderStatusBadge status={order.status} />
              </div>
              <p className="mt-1 text-sm text-[var(--color-text-secondary)]">
                Оформлено: <span className="tabular-nums">{formatDateTimeUk(order.createdAt)}</span>
              </p>
            </div>

            <Button type="button" onClick={() => void downloadInvoice()} disabled={isDownloadingInvoice}>
              <Download aria-hidden="true" className="h-4 w-4" />
              {isDownloadingInvoice ? "Завантаження..." : "Завантажити PDF-інвойс"}
            </Button>
          </div>

          {invoiceError ? (
            <div role="alert" className="mt-4 rounded-lg border border-red-200 bg-red-50 p-3 text-sm text-red-900">
              {invoiceError}
            </div>
          ) : null}

          <dl className="mt-6 grid gap-4 rounded-xl bg-slate-50 p-4 text-sm sm:grid-cols-3">
            <div>
              <dt className="text-[var(--color-text-secondary)]">Отримувач</dt>
              <dd className="font-medium text-[var(--color-text)]">{order.shippingAddress.recipientName}</dd>
              <dd className="tabular-nums text-[var(--color-text-secondary)]">{order.shippingAddress.phone}</dd>
            </div>
            <div>
              <dt className="text-[var(--color-text-secondary)]">Адреса доставки</dt>
              <dd className="font-medium text-[var(--color-text)]">
                {order.shippingAddress.city}, {order.shippingAddress.streetAddress}
              </dd>
              <dd className="tabular-nums text-[var(--color-text-secondary)]">{order.shippingAddress.postalCode}</dd>
            </div>
            <div>
              <dt className="text-[var(--color-text-secondary)]">Платіжна довідка</dt>
              <dd className="tabular-nums font-medium text-[var(--color-text)]">{order.paymentReference}</dd>
            </div>
          </dl>

          <OrderItemsBreakdown order={order} />
        </Card>
      )}
    </div>
  );
}
