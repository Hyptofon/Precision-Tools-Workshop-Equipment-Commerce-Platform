import Link from "next/link";
import { ChevronRight } from "lucide-react";
import { Card } from "@/components/ui/card";
import { formatPriceUah } from "@/lib/formatters/currency";
import { formatDateTimeUk } from "@/lib/formatters/date";
import type { OrderSummary } from "../types";
import { OrderStatusBadge } from "./OrderStatusBadge";

export interface OrderCardProps {
  order: OrderSummary;
}

export function OrderCard({ order }: OrderCardProps) {
  return (
    <Card className="transition-shadow hover:shadow-md">
      <Link
        href={`/account/orders/${order.id}`}
        className="flex flex-col gap-4 p-5 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[var(--color-accent)] sm:flex-row sm:items-center sm:justify-between"
      >
        <div className="space-y-1">
          <div className="flex flex-wrap items-center gap-2.5">
            <span className="tabular-nums text-base font-bold text-[var(--color-text)]">
              {order.orderNumber}
            </span>
            <OrderStatusBadge status={order.status} />
          </div>
          <p className="text-sm text-[var(--color-text-secondary)]">
            <span className="tabular-nums">{formatDateTimeUk(order.createdAt)}</span>
            {" · "}
            <span className="tabular-nums">{order.itemCount}</span> шт.
          </p>
        </div>

        <div className="flex items-center justify-between gap-4 sm:justify-end">
          <span className="tabular-nums text-lg font-extrabold text-[var(--color-text)]">
            {formatPriceUah(order.totalAmount)}
          </span>
          <ChevronRight
            aria-hidden="true"
            className="h-5 w-5 shrink-0 text-[var(--color-text-secondary)]"
          />
        </div>
      </Link>
    </Card>
  );
}
