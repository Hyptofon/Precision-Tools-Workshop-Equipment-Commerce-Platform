"use client";

import { useState } from "react";
import Link from "next/link";
import { Check, Minus, Plus, ShoppingCart } from "lucide-react";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { Button } from "@/components/ui/button";
import { resolveCartErrorMessage } from "../errorMessage";
import { useCart } from "../hooks/useCart";

export interface AddToCartControlsProps {
  productId: string;
  slug: string;
  inStock: boolean;
  stockQuantity: number;
}

export function AddToCartControls({
  productId,
  slug,
  inStock,
  stockQuantity,
}: AddToCartControlsProps) {
  const { user } = useAuth();
  const { addItem, isMutating } = useCart();
  const [quantity, setQuantity] = useState(1);
  const [feedback, setFeedback] = useState<{ kind: "ok" | "error"; text: string } | null>(null);
  const maxQty = Math.min(99, Math.max(1, stockQuantity));

  if (!inStock) {
    return (
      <Button type="button" size="lg" disabled className="flex-1 bg-slate-200 text-slate-500">
        Немає в наявності
      </Button>
    );
  }

  if (!user) {
    return (
      <Button asChild size="lg" className="flex-1">
        <Link href={`/login?next=${encodeURIComponent(`/products/${slug}`)}`}>
          <ShoppingCart aria-hidden="true" className="h-4 w-4" />
          Увійдіть, щоб купити
        </Link>
      </Button>
    );
  }

  async function handleAdd() {
    setFeedback(null);
    const result = await addItem(productId, quantity);
    if (result.data) {
      setFeedback({ kind: "ok", text: `Додано до кошика (${quantity} шт.).` });
    } else {
      setFeedback({ kind: "error", text: resolveCartErrorMessage(result) });
    }
  }

  return (
    <div className="flex flex-1 flex-col gap-3">
      <div className="flex flex-wrap items-center gap-3">
        <div className="inline-flex items-center rounded-lg border border-slate-300 bg-white">
          <Button
            type="button"
            variant="ghost"
            size="icon"
            aria-label="Зменшити кількість"
            disabled={isMutating || quantity <= 1}
            onClick={() => setQuantity((q) => Math.max(1, q - 1))}
          >
            <Minus aria-hidden="true" className="h-4 w-4" />
          </Button>
          <span
            aria-live="polite"
            className="tabular-nums min-w-10 text-center text-sm font-semibold text-[var(--color-text)]"
          >
            {quantity}
          </span>
          <Button
            type="button"
            variant="ghost"
            size="icon"
            aria-label="Збільшити кількість"
            disabled={isMutating || quantity >= maxQty}
            onClick={() => setQuantity((q) => Math.min(maxQty, q + 1))}
          >
            <Plus aria-hidden="true" className="h-4 w-4" />
          </Button>
        </div>
        <Button type="button" size="lg" className="flex-1" disabled={isMutating} onClick={handleAdd}>
          <ShoppingCart aria-hidden="true" className="h-4 w-4" />
          {isMutating ? "Додаємо..." : "Додати в кошик"}
        </Button>
      </div>
      {feedback?.kind === "ok" && (
        <p role="status" className="flex items-center gap-2 text-sm font-medium text-[var(--color-success)]">
          <Check aria-hidden="true" className="h-4 w-4" />
          <span>{feedback.text}</span>
          <Link href="/cart" className="underline hover:no-underline">
            Перейти до кошика
          </Link>
        </p>
      )}
      {feedback?.kind === "error" && (
        <p role="alert" className="text-sm font-medium text-[var(--color-danger)]">
          {feedback.text}
        </p>
      )}
    </div>
  );
}
