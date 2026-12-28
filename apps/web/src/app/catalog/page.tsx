import type { Metadata } from "next";
import Link from "next/link";
import { fetchBrands, fetchCategories, fetchProducts } from "@/features/catalog/api";
import { CatalogErrorBanner } from "@/features/catalog/components/CatalogErrorBanner";
import { CatalogFilters } from "@/features/catalog/components/CatalogFilters";
import { CatalogPagination } from "@/features/catalog/components/CatalogPagination";
import { ProductCard } from "@/features/catalog/components/ProductCard";
import { parseCatalogSearchParams } from "@/features/catalog/formatters";

export const dynamic = "force-dynamic";

export const metadata: Metadata = {
  title: "Каталог інструменту — Bosch, Makita, DeWalt, Knipex | TORQ",
  description:
    "Професійний каталог електроінструменту, ручного та вимірювального обладнання з фільтрацією за брендами, категоріями, ціною та реальною наявністю.",
  alternates: {
    canonical: "/catalog",
  },
  openGraph: {
    type: "website",
    title: "Каталог інструменту — Bosch, Makita, DeWalt, Knipex | TORQ",
    description:
      "Оберіть надійний інструмент із перевіреними залишками на складі та миттєвим пошуком.",
    url: "/catalog",
  },
};

interface CatalogPageProps {
  searchParams: Promise<Record<string, string | string[] | undefined>>;
}

export default async function CatalogPage({ searchParams }: CatalogPageProps) {
  const rawParams = await searchParams;
  const query = parseCatalogSearchParams(rawParams);

  const [productsResult, categoriesResult, brandsResult] = await Promise.all([
    fetchProducts(query),
    fetchCategories(),
    fetchBrands(),
  ]);

  const categories = categoriesResult.data ?? [];
  const brands = brandsResult.data ?? [];
  const paged = productsResult.data;

  return (
    <section className="mx-auto max-w-6xl px-4 py-8">
      <div className="mb-8 flex flex-col gap-2 sm:flex-row sm:items-end sm:justify-between">
        <div>
          <h1 className="text-3xl font-bold tracking-tight text-[var(--color-text)]">
            Каталог інструменту
          </h1>
          <p className="mt-1 text-sm text-[var(--color-text-secondary)]">
            Актуальна наявність зі складу PostgreSQL та швидке кешування Redis.
          </p>
        </div>
        {paged && (
          <p className="text-sm font-medium text-[var(--color-text-secondary)]">
            Знайдено: <span className="tabular-nums text-[var(--color-text)]">{paged.totalCount}</span>{" "}
            поз.
          </p>
        )}
      </div>

      <div className="grid gap-8 lg:grid-cols-12">
        <div className="lg:col-span-3">
          <CatalogFilters categories={categories} brands={brands} current={query} />
        </div>

        <div className="lg:col-span-9">
          {productsResult.error ? (
            <CatalogErrorBanner message={productsResult.error} />
          ) : paged && paged.items.length > 0 ? (
            <>
              <div className="grid gap-6 sm:grid-cols-2 xl:grid-cols-3">
                {paged.items.map((product) => (
                  <ProductCard key={product.id} product={product} />
                ))}
              </div>
              <CatalogPagination
                currentPage={paged.page}
                totalPages={paged.totalPages}
                params={query}
              />
            </>
          ) : (
            <div className="rounded-xl border border-slate-200 bg-[var(--color-surface)] p-10 text-center">
              <h2 className="text-lg font-semibold text-[var(--color-text)]">
                Товари за вашим запитом не знайдено
              </h2>
              <p className="mt-2 text-sm text-[var(--color-text-secondary)]">
                Спробуйте змінити пошуковий рядок або скинути частину фільтрів.
              </p>
              <Link
                href="/catalog"
                className="mt-5 inline-flex min-h-10 items-center justify-center rounded-md bg-[var(--color-accent)] px-5 py-2 text-sm font-semibold text-white hover:bg-[var(--color-accent-hover)]"
              >
                Показати всі товари
              </Link>
            </div>
          )}
        </div>
      </div>
    </section>
  );
}
