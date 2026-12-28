import Link from "next/link";
import { ArrowUpRight } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { formatPriceUah } from "@/lib/formatters/currency";
import type { ProductSummary } from "../types";
import { StockBadge } from "./StockBadge";

interface ProductCardProps {
  product: ProductSummary;
}

export function ProductCard({ product }: ProductCardProps) {
  const href = `/products/${encodeURIComponent(product.slug)}`;

  return (
    <Card className="group flex flex-col overflow-hidden transition-shadow hover:shadow-md">
      <Link href={href} className="block overflow-hidden bg-[var(--color-surface-muted)]">
        <img
          src={product.imageUrl}
          alt={product.imageAlt}
          width={640}
          height={480}
          loading="lazy"
          className="aspect-[4/3] w-full object-cover outline -outline-offset-1 outline-black/10 transition-transform duration-200 group-hover:scale-[1.02]"
        />
      </Link>

      <div className="flex flex-1 flex-col p-4">
        <div className="flex items-center justify-between gap-2 text-xs text-[var(--color-text-secondary)]">
          <span className="font-semibold uppercase tracking-wide text-slate-700">
            {product.brandName}
          </span>
          <span className="tabular-nums font-medium">{product.sku}</span>
        </div>

        <h2 className="mt-2 text-base font-semibold leading-snug text-[var(--color-text)]">
          <Link href={href} className="transition-colors hover:text-[var(--color-accent)]">
            {product.name}
          </Link>
        </h2>

        <p className="mt-2 line-clamp-2 text-sm text-[var(--color-text-secondary)]">
          {product.shortDescription}
        </p>

        <div className="mt-auto pt-4">
          <div className="mb-3">
            <StockBadge inStock={product.inStock} quantity={product.stockQuantity} />
          </div>
          <div className="flex items-center justify-between gap-3 border-t border-slate-100 pt-3">
            <p className="tabular-nums text-lg font-bold text-[var(--color-text)]">
              {formatPriceUah(product.price)}
            </p>
            <Button asChild variant="outline" size="sm">
              <Link href={href}>
                Детальніше
                <ArrowUpRight aria-hidden="true" className="h-3.5 w-3.5" />
              </Link>
            </Button>
          </div>
        </div>
      </div>
    </Card>
  );
}
