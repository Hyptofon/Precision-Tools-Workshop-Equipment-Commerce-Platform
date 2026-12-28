import { Card } from "@/components/ui/card";
import { formatPriceUah } from "@/lib/formatters/currency";
import type { Cart } from "../types";

export interface CartSummaryCardProps {
  cart: Pick<Cart, "subtotal" | "taxAmount" | "shippingAmount" | "totalAmount">;
  title?: string;
  children?: React.ReactNode;
}

/** Displays authoritative server-calculated subtotal, VAT, shipping, and order total. */
export function CartSummaryCard({
  cart,
  title = "Підсумок замовлення",
  children,
}: CartSummaryCardProps) {
  return (
    <Card className="p-5">
      <h2 className="text-lg font-semibold text-[var(--color-text)]">{title}</h2>

      <dl className="mt-4 space-y-2.5 text-sm">
        <div className="flex items-center justify-between gap-4">
          <dt className="text-[var(--color-text-secondary)]">Товари</dt>
          <dd className="tabular-nums font-medium text-[var(--color-text)]">
            {formatPriceUah(cart.subtotal)}
          </dd>
        </div>
        <div className="flex items-center justify-between gap-4">
          <dt className="text-[var(--color-text-secondary)]">ПДВ (20%)</dt>
          <dd className="tabular-nums font-medium text-[var(--color-text)]">
            {formatPriceUah(cart.taxAmount)}
          </dd>
        </div>
        <div className="flex items-center justify-between gap-4">
          <dt className="text-[var(--color-text-secondary)]">Доставка</dt>
          <dd className="tabular-nums font-medium text-[var(--color-text)]">
            {cart.shippingAmount === 0 ? "Безкоштовно" : formatPriceUah(cart.shippingAmount)}
          </dd>
        </div>
        <div className="flex items-center justify-between gap-4 border-t border-slate-200 pt-3 text-base font-bold">
          <dt className="text-[var(--color-text)]">До сплати</dt>
          <dd className="tabular-nums text-[var(--color-text)]">
            {formatPriceUah(cart.totalAmount)}
          </dd>
        </div>
      </dl>

      <p className="mt-3 text-xs text-[var(--color-text-secondary)]">
        Усі суми розраховуються на сервері. Безкоштовна доставка від 5 000,00 грн.
      </p>

      {children && <div className="mt-5">{children}</div>}
    </Card>
  );
}
