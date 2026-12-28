import Link from "next/link";
import { formatPriceUah } from "../formatters";
import type { ProductSummary } from "../types";
import { StockBadge } from "./StockBadge";

interface ProductCardProps {
  product: ProductSummary;
}

export function ProductCard({ product }: ProductCardProps) {
  const href = `/products/${encodeURIComponent(product.slug)}`;

  return (
    <article className="flex flex-col overflow-hidden rounded-xl border border-slate-200 bg-[var(--color-surface)] transition-shadow hover:shadow-md">
      <Link href={href} className="block overflow-hidden bg-[var(--color-surface-muted)]">
        <img
          src={product.imageUrl}
          alt={product.imageAlt}
          width={640}
          height={480}
          loading="lazy"
          className="aspect-[4/3] w-full object-cover outline -outline-offset-1 outline-black/10"
        />
      </Link>

      <div className="flex flex-1 flex-col p-4">
        <div className="flex items-center justify-between gap-2 text-xs text-[var(--color-text-secondary)]">
          <span>{product.brandName}</span>
          <span className="tabular-nums font-medium">{product.sku}</span>
        </div>

        <h2 className="mt-2 text-base font-semibold leading-snug text-[var(--color-text)]">
          <Link href={href} className="hover:text-[var(--color-accent)]">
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
          <div className="flex items-center justify-between gap-3">
            <p className="tabular-nums text-lg font-bold text-[var(--color-text)]">
              {formatPriceUah(product.price)}
            </p>
            <Link
              href={href}
              className="inline-flex min-h-9 items-center justify-center rounded-md border border-slate-300 bg-white px-3 py-1.5 text-sm font-medium text-[var(--color-text)] hover:border-slate-400 hover:bg-slate-50"
            >
              Детальніше
            </Link>
          </div>
        </div>
      </div>
    </article>
  );
}
