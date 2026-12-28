import Link from "next/link";
import { ShoppingBag } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";

export function CartEmptyState() {
  return (
    <Card className="mx-auto max-w-lg p-10 text-center">
      <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-slate-100 text-slate-600">
        <ShoppingBag aria-hidden="true" className="h-6 w-6" />
      </div>
      <h2 className="mt-4 text-xl font-semibold text-[var(--color-text)]">Ваш кошик порожній</h2>
      <p className="mt-2 text-sm text-[var(--color-text-secondary)]">
        Додайте професійний інструмент з каталогу, щоб перейти до оформлення замовлення.
      </p>
      <div className="mt-6">
        <Button asChild size="lg">
          <Link href="/catalog">Перейти до каталогу</Link>
        </Button>
      </div>
    </Card>
  );
}
