import Link from "next/link";
import { ArrowRight } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";

export function HeroSection() {
  return (
    <div className="max-w-3xl">
      <Badge variant="accent" className="mb-5 uppercase tracking-wider">
        Precision Tools &amp; Workshop Equipment
      </Badge>
      <h1 className="text-4xl font-extrabold leading-[1.1] tracking-tight text-slate-900 sm:text-5xl">
        Професійний інструмент для точних завдань
      </h1>
      <p className="mt-5 max-w-[60ch] text-lg leading-relaxed text-[var(--color-text-secondary)]">
        Bosch, Makita, DeWalt та Knipex із перевіреними залишками на складі, миттєвим
        SSR-каталогом і прозорим оформленням замовлень з PDF-інвойсом.
      </p>
      <div className="mt-8 flex flex-wrap gap-3">
        <Button asChild size="lg">
          <Link href="/catalog">
            Перейти до каталогу
            <ArrowRight aria-hidden="true" className="h-4 w-4" />
          </Link>
        </Button>
        <Button asChild variant="outline" size="lg">
          <Link href="/catalog?inStockOnly=true">Тільки в наявності</Link>
        </Button>
      </div>
    </div>
  );
}
