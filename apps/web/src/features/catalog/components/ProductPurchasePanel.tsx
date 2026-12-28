import Link from "next/link";
import { ArrowLeft } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { AddToCartControls } from "@/features/cart/components/AddToCartControls";
import { formatPriceUah } from "@/lib/formatters/currency";
import { StockBadge } from "./StockBadge";

interface ProductPurchasePanelProps {
  productId: string;
  slug: string;
  price: number;
  inStock: boolean;
  stockQuantity: number;
}

export function ProductPurchasePanel({
  productId,
  slug,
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

      <div className="mt-5 flex flex-wrap items-start gap-3">
        <AddToCartControls
          productId={productId}
          slug={slug}
          inStock={inStock}
          stockQuantity={stockQuantity}
        />
        <Button asChild variant="outline" size="lg">
          <Link href="/catalog">
            <ArrowLeft aria-hidden="true" className="h-4 w-4" />
            До каталогу
          </Link>
        </Button>
      </div>
      <p className="mt-3 text-xs text-[var(--color-text-secondary)]">
        Підсумкові суми, ПДВ та доставка розраховуються сервером. Оформлення захищене Idempotency-Key.
      </p>
    </Card>
  );
}
