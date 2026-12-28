import Link from "next/link";
import { LogIn } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";

export interface CartAuthPromptProps {
  nextPath?: string;
}

export function CartAuthPrompt({ nextPath = "/cart" }: CartAuthPromptProps) {
  return (
    <Card className="mx-auto max-w-lg p-10 text-center">
      <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-orange-100 text-[var(--color-accent)]">
        <LogIn aria-hidden="true" className="h-6 w-6" />
      </div>
      <h2 className="mt-4 text-xl font-semibold text-[var(--color-text)]">
        Увійдіть для доступу до кошика
      </h2>
      <p className="mt-2 text-sm text-[var(--color-text-secondary)]">
        Кошик зберігається на сервері та прив’язаний до вашого облікового запису.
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
