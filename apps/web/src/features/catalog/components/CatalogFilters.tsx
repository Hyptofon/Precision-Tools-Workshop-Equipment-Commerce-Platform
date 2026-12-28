import Link from "next/link";
import type { CatalogFacet, CatalogQueryParams } from "../types";

interface CatalogFiltersProps {
  categories: CatalogFacet[];
  brands: CatalogFacet[];
  current: CatalogQueryParams;
}

export function CatalogFilters({ categories, brands, current }: CatalogFiltersProps) {
  const selectedCategories = new Set(current.categorySlug ?? []);
  const selectedBrands = new Set(current.brandSlug ?? []);

  return (
    <aside
      aria-label="Фільтри каталогу"
      className="rounded-xl border border-slate-200 bg-[var(--color-surface)] p-5"
    >
      <form method="get" action="/catalog" className="space-y-6">
        <div>
          <label
            htmlFor="catalog-search"
            className="block text-sm font-semibold text-[var(--color-text)]"
          >
            Пошук
          </label>
          <input
            id="catalog-search"
            name="q"
            type="search"
            defaultValue={current.q ?? ""}
            placeholder="Назва, SKU або опис"
            className="mt-2 block w-full rounded-md border border-[var(--color-border)] bg-white px-3 py-2 text-sm text-[var(--color-text)] placeholder:text-slate-500"
          />
        </div>

        <div>
          <label
            htmlFor="catalog-sort"
            className="block text-sm font-semibold text-[var(--color-text)]"
          >
            Сортування
          </label>
          <select
            id="catalog-sort"
            name="sort"
            defaultValue={current.sort ?? "newest"}
            className="mt-2 block w-full rounded-md border border-[var(--color-border)] bg-white px-3 py-2 text-sm text-[var(--color-text)]"
          >
            <option value="newest">Спочатку новіші</option>
            <option value="price_asc">Від дешевших до дорожчих</option>
            <option value="price_desc">Від дорожчих до дешевших</option>
            <option value="name_asc">За назвою (А–Я)</option>
          </select>
        </div>

        {categories.length > 0 && (
          <fieldset>
            <legend className="text-sm font-semibold text-[var(--color-text)]">Категорії</legend>
            <div className="mt-2 space-y-2">
              {categories.map((category) => (
                <label
                  key={category.id}
                  htmlFor={`cat-${category.slug}`}
                  className="flex min-h-6 cursor-pointer items-center gap-2 text-sm text-[var(--color-text)]"
                >
                  <input
                    id={`cat-${category.slug}`}
                    type="checkbox"
                    name="categorySlug"
                    value={category.slug}
                    defaultChecked={selectedCategories.has(category.slug)}
                    className="h-4 w-4 rounded border-slate-400 accent-[var(--color-accent)]"
                  />
                  <span>{category.name}</span>
                </label>
              ))}
            </div>
          </fieldset>
        )}

        {brands.length > 0 && (
          <fieldset>
            <legend className="text-sm font-semibold text-[var(--color-text)]">Бренди</legend>
            <div className="mt-2 space-y-2">
              {brands.map((brand) => (
                <label
                  key={brand.id}
                  htmlFor={`brand-${brand.slug}`}
                  className="flex min-h-6 cursor-pointer items-center gap-2 text-sm text-[var(--color-text)]"
                >
                  <input
                    id={`brand-${brand.slug}`}
                    type="checkbox"
                    name="brandSlug"
                    value={brand.slug}
                    defaultChecked={selectedBrands.has(brand.slug)}
                    className="h-4 w-4 rounded border-slate-400 accent-[var(--color-accent)]"
                  />
                  <span>{brand.name}</span>
                </label>
              ))}
            </div>
          </fieldset>
        )}

        <fieldset>
          <legend className="text-sm font-semibold text-[var(--color-text)]">Ціна, грн</legend>
          <div className="mt-2 grid grid-cols-2 gap-3">
            <div>
              <label htmlFor="min-price" className="block text-xs text-[var(--color-text-secondary)]">
                Від
              </label>
              <input
                id="min-price"
                name="minPrice"
                type="number"
                min={0}
                step="1"
                inputMode="numeric"
                defaultValue={current.minPrice ?? ""}
                placeholder="0"
                className="mt-1 block w-full rounded-md border border-[var(--color-border)] bg-white px-2.5 py-1.5 text-sm tabular-nums text-[var(--color-text)]"
              />
            </div>
            <div>
              <label htmlFor="max-price" className="block text-xs text-[var(--color-text-secondary)]">
                До
              </label>
              <input
                id="max-price"
                name="maxPrice"
                type="number"
                min={0}
                step="1"
                inputMode="numeric"
                defaultValue={current.maxPrice ?? ""}
                placeholder="20000"
                className="mt-1 block w-full rounded-md border border-[var(--color-border)] bg-white px-2.5 py-1.5 text-sm tabular-nums text-[var(--color-text)]"
              />
            </div>
          </div>
        </fieldset>

        <div>
          <label
            htmlFor="in-stock-only"
            className="flex min-h-6 cursor-pointer items-center gap-2 text-sm font-medium text-[var(--color-text)]"
          >
            <input
              id="in-stock-only"
              type="checkbox"
              name="inStockOnly"
              value="true"
              defaultChecked={Boolean(current.inStockOnly)}
              className="h-4 w-4 rounded border-slate-400 accent-[var(--color-accent)]"
            />
            <span>Лише в наявності</span>
          </label>
        </div>

        <div className="flex flex-col gap-2 pt-2">
          <button
            type="submit"
            className="inline-flex min-h-11 w-full cursor-pointer items-center justify-center rounded-md bg-[var(--color-accent)] px-4 py-2 text-sm font-semibold text-white hover:bg-[var(--color-accent-hover)]"
          >
            Застосувати фільтри
          </button>
          <Link
            href="/catalog"
            className="inline-flex min-h-9 w-full items-center justify-center rounded-md border border-slate-300 bg-white px-4 py-1.5 text-sm font-medium text-[var(--color-text)] hover:bg-slate-50"
          >
            Скинути
          </Link>
        </div>
      </form>
    </aside>
  );
}
