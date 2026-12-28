import type { Metadata } from "next";
import { fetchBrands, fetchCategories, fetchProducts } from "@/features/catalog/api";
import { CatalogEmptyState } from "@/features/catalog/components/CatalogEmptyState";
import { CatalogErrorBanner } from "@/features/catalog/components/CatalogErrorBanner";
import { CatalogFilters } from "@/features/catalog/components/CatalogFilters";
import { CatalogPagination } from "@/features/catalog/components/CatalogPagination";
import { ProductCard } from "@/features/catalog/components/ProductCard";
import { parseCatalogSearchParams } from "@/features/catalog/queryParams";

export const dynamic = "force-dynamic";

export const metadata: Metadata = {
  title: "Каталог інструменту — Bosch, Makita, DeWalt, Knipex | TORQ",
  description:
    "Професійний каталог електроінструменту, ручного та вимірювального обладнання з фільтрацією за брендами, категоріями, ціною та реальною наявністю.",
  alternates: { canonical: "/catalog" },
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
  const query = parseCatalogSearchParams(await searchParams);
  const [productsResult, categoriesResult, brandsResult] = await Promise.all([
    fetchProducts(query),
    fetchCategories(),
    fetchBrands(),
  ]);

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
          <CatalogFilters
            categories={categoriesResult.data ?? []}
            brands={brandsResult.data ?? []}
            current={query}
          />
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
            <CatalogEmptyState />
          )}
        </div>
      </div>
    </section>
  );
}
