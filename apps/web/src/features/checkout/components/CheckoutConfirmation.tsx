import Link from "next/link";
import { CheckCircle2 } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { formatPriceUah } from "@/lib/formatters/currency";
import type { OrderDetail } from "../types";

export interface CheckoutConfirmationProps {
  order: OrderDetail;
}

export function CheckoutConfirmation({ order }: CheckoutConfirmationProps) {
  return (
    <Card className="mx-auto max-w-2xl p-8">
      <div className="flex items-start gap-3">
        <CheckCircle2 aria-hidden="true" className="mt-0.5 h-7 w-7 shrink-0 text-[var(--color-success)]" />
        <div>
          <h1 className="text-2xl font-extrabold tracking-tight text-[var(--color-text)]">
            Замовлення оформлено
          </h1>
          <p className="mt-1 text-sm text-[var(--color-text-secondary)]">
            Номер: <span className="tabular-nums font-semibold text-[var(--color-text)]">{order.orderNumber}</span>
            {" · "}
            <Badge variant="success">{order.status}</Badge>
          </p>
        </div>
      </div>

      <dl className="mt-6 grid gap-3 rounded-xl bg-slate-50 p-4 text-sm sm:grid-cols-2">
        <div>
          <dt className="text-[var(--color-text-secondary)]">Отримувач</dt>
          <dd className="font-medium text-[var(--color-text)]">{order.shippingAddress.recipientName}</dd>
        </div>
        <div>
          <dt className="text-[var(--color-text-secondary)]">Адреса</dt>
          <dd className="font-medium text-[var(--color-text)]">
            {order.shippingAddress.city}, {order.shippingAddress.streetAddress}
          </dd>
        </div>
        <div>
          <dt className="text-[var(--color-text-secondary)]">Платіжна довідка</dt>
          <dd className="tabular-nums font-medium text-[var(--color-text)]">{order.paymentReference}</dd>
        </div>
        <div>
          <dt className="text-[var(--color-text-secondary)]">Разом до сплати</dt>
          <dd className="tabular-nums text-base font-bold text-[var(--color-text)]">
            {formatPriceUah(order.totalAmount)}
          </dd>
        </div>
      </dl>

      <ul className="mt-5 divide-y divide-slate-200 text-sm">
        {order.items.map((item) => (
          <li key={item.id} className="flex items-center justify-between gap-4 py-2.5">
            <span>
              {item.productName}{" "}
              <span className="tabular-nums text-[var(--color-text-secondary)]">× {item.quantity}</span>
            </span>
            <span className="tabular-nums font-medium">{formatPriceUah(item.lineTotal)}</span>
          </li>
        ))}
      </ul>

      <p className="mt-4 text-xs text-[var(--color-text-secondary)]">
        Підтвердження надіслано через Transactional Outbox (SMTP / Mailpit).
      </p>

      <div className="mt-6 flex flex-wrap gap-3">
        <Button asChild size="lg">
          <Link href="/catalog">Продовжити покупки</Link>
        </Button>
        <Button asChild variant="outline" size="lg">
          <Link href="/account/orders">Мої замовлення</Link>
        </Button>
      </div>
    </Card>
  );
}
