import Link from "next/link";

export default function ProductNotFoundPage() {
  return (
    <section className="mx-auto max-w-2xl px-4 py-20 text-center">
      <h1 className="text-3xl font-bold tracking-tight text-[var(--color-text)]">
        Товар не знайдено
      </h1>
      <p className="mt-3 text-base text-[var(--color-text-secondary)]">
        Можливо, товар було архівовано або посилання містить помилку.
      </p>
      <Link
        href="/catalog"
        className="mt-6 inline-flex min-h-11 items-center justify-center rounded-md bg-[var(--color-accent)] px-6 py-3 text-sm font-semibold text-white hover:bg-[var(--color-accent-hover)]"
      >
        Повернутися до каталогу
      </Link>
    </section>
  );
}
