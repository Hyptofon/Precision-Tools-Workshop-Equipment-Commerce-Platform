interface StockBadgeProps {
  inStock: boolean;
  quantity: number;
}

export function StockBadge({ inStock, quantity }: StockBadgeProps) {
  if (!inStock || quantity <= 0) {
    return (
      <span className="inline-flex items-center gap-1.5 rounded-full bg-[var(--color-danger-bg)] px-2.5 py-1 text-xs font-semibold text-[var(--color-danger)]">
        <span aria-hidden="true" className="h-1.5 w-1.5 rounded-full bg-[var(--color-danger)]" />
        Немає в наявності
      </span>
    );
  }

  if (quantity === 1) {
    return (
      <span className="inline-flex items-center gap-1.5 rounded-full bg-[var(--color-warning-bg)] px-2.5 py-1 text-xs font-semibold text-[var(--color-warning)]">
        <span aria-hidden="true" className="h-1.5 w-1.5 rounded-full bg-[var(--color-warning)]" />
        Залишилась 1 шт.
      </span>
    );
  }

  return (
    <span className="inline-flex items-center gap-1.5 rounded-full bg-[var(--color-success-bg)] px-2.5 py-1 text-xs font-semibold text-[var(--color-success)]">
      <span aria-hidden="true" className="h-1.5 w-1.5 rounded-full bg-[var(--color-success)]" />
      В наявності (<span className="tabular-nums">{quantity}</span>)
    </span>
  );
}
