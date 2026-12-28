"use client";

import Link from "next/link";
import { ShoppingCart } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { useCart } from "../hooks/useCart";

export function HeaderCartLink() {
  const { itemCount } = useCart();

  return (
    <Link
      href="/cart"
      aria-label={itemCount > 0 ? `Кошик, товарів: ${itemCount}` : "Кошик"}
      className="inline-flex min-h-9 min-w-9 items-center justify-center gap-1.5 rounded-lg px-2 py-1.5 text-sm font-medium text-slate-700 transition-colors hover:bg-slate-100 hover:text-slate-900 sm:px-3"
    >
      <ShoppingCart aria-hidden="true" className="h-4 w-4" />
      <span className="hidden sm:inline">Кошик</span>
      {itemCount > 0 && (
        <Badge variant="accent" className="tabular-nums px-2 py-0.5 text-[11px]">
          {itemCount}
        </Badge>
      )}
    </Link>
  );
}
