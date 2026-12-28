"use client";

import Link from "next/link";
import { Minus, Plus, Trash2 } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { formatPriceUah } from "@/lib/formatters/currency";
import type { CartItem } from "../types";

export interface CartItemRowProps {
  item: CartItem;
  disabled: boolean;
  onUpdateQuantity: (itemId: string, quantity: number) => void;
  onRemove: (itemId: string) => void;
}

export function CartItemRow({ item, disabled, onUpdateQuantity, onRemove }: CartItemRowProps) {
  const maxQty = Math.min(99, item.availableStock);

  return (
    <Card className="flex flex-col gap-4 p-4 sm:flex-row sm:items-center">
      <Link href={`/products/${item.slug}`} className="shrink-0">
        <img
          src={item.imageUrl}
          alt={item.imageAlt}
          width={96}
          height={72}
          className="h-18 w-24 rounded-lg object-cover outline -outline-offset-1 outline-black/10"
        />
      </Link>

      <div className="min-w-0 flex-1">
        <Link
          href={`/products/${item.slug}`}
          className="font-semibold text-[var(--color-text)] hover:text-[var(--color-accent)] hover:underline"
        >
          {item.productName}
        </Link>
        <p className="mt-0.5 text-xs text-[var(--color-text-secondary)]">
          Артикул: <span className="tabular-nums font-medium">{item.sku}</span>
          {" · "}
          <span>В наявності: <span className="tabular-nums">{item.availableStock}</span> шт.</span>
        </p>
        <p className="tabular-nums mt-1 text-sm font-medium text-[var(--color-text-secondary)]">
          {formatPriceUah(item.unitPrice)} / шт.
        </p>
      </div>

      <div className="flex items-center justify-between gap-4 sm:justify-end">
        <div className="inline-flex items-center rounded-lg border border-slate-300 bg-white">
          <Button
            type="button"
            variant="ghost"
            size="icon"
            aria-label={`Зменшити кількість ${item.productName}`}
            disabled={disabled || item.quantity <= 1}
            onClick={() => onUpdateQuantity(item.id, item.quantity - 1)}
          >
            <Minus aria-hidden="true" className="h-4 w-4" />
          </Button>
          <span className="tabular-nums min-w-8 text-center text-sm font-semibold">
            {item.quantity}
          </span>
          <Button
            type="button"
            variant="ghost"
            size="icon"
            aria-label={`Збільшити кількість ${item.productName}`}
            disabled={disabled || item.quantity >= maxQty}
            onClick={() => onUpdateQuantity(item.id, item.quantity + 1)}
          >
            <Plus aria-hidden="true" className="h-4 w-4" />
          </Button>
        </div>

        <p className="tabular-nums min-w-28 text-end text-base font-bold text-[var(--color-text)]">
          {formatPriceUah(item.lineTotal)}
        </p>

        <Button
          type="button"
          variant="ghost"
          size="icon"
          aria-label={`Видалити ${item.productName} з кошика`}
          disabled={disabled}
          onClick={() => onRemove(item.id)}
          className="text-slate-500 hover:bg-red-50 hover:text-[var(--color-danger)]"
        >
          <Trash2 aria-hidden="true" className="h-4 w-4" />
        </Button>
      </div>
    </Card>
  );
}
