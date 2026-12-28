import Link from "next/link";
import { ArrowLeft, ShoppingCart } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { formatPriceUah } from "@/lib/formatters/currency";
import { StockBadge } from "./StockBadge";

interface ProductPurchasePanelProps {
  price: number;
  inStock: boolean;
  stockQuantity: number;
}

export function ProductPurchasePanel({
  price,
  inStock,
  stockQuantity,
}: ProductPurchasePanelProps) {
  return (
    <Card className="mt-6 p-5">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <p className="tabular-nums text-3xl font-extrabold text-[var(--color-text)]">
          {formatPriceUah(price)}
        </p>
        <StockBadge inStock={inStock} quantity={stockQuantity} />
      </div>

      <div className="mt-5 flex flex-wrap gap-3">
        {inStock ? (
          <Button asChild size="lg" className="flex-1">
            <Link href="/cart">
              <ShoppingCart aria-hidden="true" className="h-4 w-4" />
              Перейти до кошика
            </Link>
          </Button>
        ) : (
          <Button type="button" size="lg" disabled className="flex-1 bg-slate-200 text-slate-500">
            Немає в наявності
          </Button>
        )}
        <Button asChild variant="outline" size="lg">
          <Link href="/catalog">
            <ArrowLeft aria-hidden="true" className="h-4 w-4" />
            До каталогу
          </Link>
        </Button>
      </div>
      <p className="mt-3 text-xs text-[var(--color-text-secondary)]">
        Додавання в кошик та оформлення замовлення з Idempotency-Key працюють через API; UI кошика та чекауту буде додано наступним PR.
      </p>
    </Card>
  );
}
