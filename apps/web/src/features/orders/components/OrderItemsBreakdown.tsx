import { formatPriceUah } from "@/lib/formatters/currency";
import type { OrderDetail } from "../types";

export interface OrderItemsBreakdownProps {
  order: OrderDetail;
}

/** Renders immutable order line item snapshots and the server-calculated totals breakdown. */
export function OrderItemsBreakdown({ order }: OrderItemsBreakdownProps) {
  return (
    <>
      <ul className="mt-6 divide-y divide-slate-200 text-sm">
        {order.items.map((item) => (
          <li key={item.id} className="flex items-center justify-between gap-4 py-3">
            <div>
              <p className="font-medium text-[var(--color-text)]">{item.productName}</p>
              <p className="tabular-nums text-xs text-[var(--color-text-secondary)]">
                SKU: {item.productSku} · {formatPriceUah(item.unitPrice)} × {item.quantity}
              </p>
            </div>
            <span className="tabular-nums font-semibold text-[var(--color-text)]">
              {formatPriceUah(item.lineTotal)}
            </span>
          </li>
        ))}
      </ul>

      <dl className="mt-6 ms-auto max-w-xs space-y-2 border-t border-slate-200 pt-4 text-sm">
        <div className="flex justify-between gap-4">
          <dt className="text-[var(--color-text-secondary)]">Товари</dt>
          <dd className="tabular-nums font-medium">{formatPriceUah(order.subtotal)}</dd>
        </div>
        <div className="flex justify-between gap-4">
          <dt className="text-[var(--color-text-secondary)]">ПДВ (20%)</dt>
          <dd className="tabular-nums font-medium">{formatPriceUah(order.taxAmount)}</dd>
        </div>
        <div className="flex justify-between gap-4">
          <dt className="text-[var(--color-text-secondary)]">Доставка</dt>
          <dd className="tabular-nums font-medium">
            {order.shippingAmount === 0 ? "Безкоштовно" : formatPriceUah(order.shippingAmount)}
          </dd>
        </div>
        <div className="flex justify-between gap-4 border-t border-slate-200 pt-2 text-base font-extrabold">
          <dt>Разом</dt>
          <dd className="tabular-nums">{formatPriceUah(order.totalAmount)}</dd>
        </div>
      </dl>
    </>
  );
}
