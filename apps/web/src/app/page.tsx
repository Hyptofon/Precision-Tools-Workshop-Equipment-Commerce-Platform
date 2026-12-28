import Link from "next/link";
import { ArrowRight, Database, FileCheck2, Gauge } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";

const highlights = [
  {
    icon: Database,
    title: "Точні залишки",
    description:
      "Списання товарів виконується атомарно в PostgreSQL — без overselling навіть під паралельним навантаженням.",
  },
  {
    icon: Gauge,
    title: "Швидкий каталог",
    description:
      "Серверний рендеринг Next.js у парі з Redis Cache-Aside та версіонованим простором імен.",
  },
  {
    icon: FileCheck2,
    title: "Надійний чекаут",
    description:
      "Захист від повторних списань через Idempotency-Key та миттєвий PDF-інвойс після оплати.",
  },
];

export default function HomePage() {
  return (
    <div className="torq-grid-bg border-b border-slate-200/70">
      <section className="mx-auto max-w-6xl px-4 py-16 sm:py-24">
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

        <div className="mt-16 grid gap-6 sm:grid-cols-3">
          {highlights.map(({ icon: Icon, title, description }) => (
            <Card key={title} className="p-6">
              <div className="mb-4 inline-flex h-10 w-10 items-center justify-center rounded-lg bg-orange-50 text-[var(--color-accent)]">
                <Icon aria-hidden="true" className="h-5 w-5" />
              </div>
              <h2 className="text-base font-semibold text-slate-900">{title}</h2>
              <p className="mt-2 text-sm leading-relaxed text-[var(--color-text-secondary)]">
                {description}
              </p>
            </Card>
          ))}
        </div>
      </section>
    </div>
  );
}
