import Link from "next/link";
import { LogIn } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";

export interface OrdersAuthPromptProps {
  nextPath?: string;
}

export function OrdersAuthPrompt({ nextPath = "/account/orders" }: OrdersAuthPromptProps) {
  return (
    <Card className="mx-auto max-w-lg p-10 text-center">
      <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-orange-100 text-[var(--color-accent)]">
        <LogIn aria-hidden="true" className="h-6 w-6" />
      </div>
      <h2 className="mt-4 text-xl font-semibold text-[var(--color-text)]">
        Увійдіть для перегляду замовлень
      </h2>
      <p className="mt-2 text-sm text-[var(--color-text-secondary)]">
        Історія покупок і PDF-інвойси доступні лише авторизованим користувачам.
      </p>
      <div className="mt-6 flex flex-wrap justify-center gap-3">
        <Button asChild size="lg">
          <Link href={`/login?next=${encodeURIComponent(nextPath)}`}>Увійти</Link>
        </Button>
        <Button asChild variant="outline" size="lg">
          <Link href="/register">Реєстрація</Link>
        </Button>
      </div>
    </Card>
  );
}
