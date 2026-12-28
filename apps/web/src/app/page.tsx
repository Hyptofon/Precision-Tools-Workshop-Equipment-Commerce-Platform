import Link from "next/link";

export default function HomePage() {
  return (
    <section className="mx-auto max-w-6xl px-4 py-16">
      <div className="max-w-2xl">
        <p className="mb-3 text-xs font-semibold uppercase tracking-widest text-[var(--color-accent)]">
          Precision Tools &amp; Workshop Equipment
        </p>
        <h1 className="text-4xl font-bold tracking-tight text-slate-900 sm:text-5xl">
          Професійний інструмент для точних завдань
        </h1>
        <p className="mt-4 text-lg text-slate-600">
          Bosch, Makita, DeWalt та Knipex із перевіреними залишками на складі, миттєвим каталогом і
          прозорим оформленням замовлень з PDF-інвойсом.
        </p>
        <div className="mt-8 flex flex-wrap gap-4">
          <Link
            href="/catalog"
            className="inline-flex min-h-11 items-center justify-center rounded-md bg-[var(--color-accent)] px-6 py-3 text-sm font-semibold text-white hover:bg-[var(--color-accent-hover)]"
          >
            Перейти до каталогу
          </Link>
        </div>
      </div>

      <div className="mt-16 grid gap-6 sm:grid-cols-3">
        <div className="rounded-lg border border-slate-200 bg-white p-6">
          <h2 className="text-base font-semibold text-slate-900">Точні залишки</h2>
          <p className="mt-2 text-sm text-slate-600">
            Списання товарів виконується атомарно в PostgreSQL — без overselling навіть під навантаженням.
          </p>
        </div>
        <div className="rounded-lg border border-slate-200 bg-white p-6">
          <h2 className="text-base font-semibold text-slate-900">Швидкий каталог</h2>
          <p className="mt-2 text-sm text-slate-600">
            Серверний рендеринг Next.js у парі з Redis Cache-Aside забезпечує миттєве завантаження.
          </p>
        </div>
        <div className="rounded-lg border border-slate-200 bg-white p-6">
          <h2 className="text-base font-semibold text-slate-900">Надійний чекаут</h2>
          <p className="mt-2 text-sm text-slate-600">
            Захист від повторних замовлень через Idempotency-Key та миттєвий PDF-інвойс після оплати.
          </p>
        </div>
      </div>
    </section>
  );
}
