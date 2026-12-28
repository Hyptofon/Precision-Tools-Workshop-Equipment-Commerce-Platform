import Link from "next/link";
import { RotateCcw, Search, SlidersHorizontal } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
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
    <aside aria-label="Фільтри каталогу">
      <Card className="p-5">
        <div className="mb-5 flex items-center gap-2 border-b border-slate-100 pb-3 text-sm font-semibold text-[var(--color-text)]">
          <SlidersHorizontal aria-hidden="true" className="h-4 w-4 text-[var(--color-accent)]" />
          <span>Фільтри</span>
        </div>

        <form method="get" action="/catalog" className="space-y-6">
          <div>
            <label
              htmlFor="catalog-search"
              className="block text-sm font-semibold text-[var(--color-text)]"
            >
              Пошук
            </label>
            <div className="relative mt-2">
              <Search
                aria-hidden="true"
                className="pointer-events-none absolute start-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400"
              />
              <Input
                id="catalog-search"
                name="q"
                type="search"
                defaultValue={current.q ?? ""}
                placeholder="Назва, SKU або опис"
                className="ps-9"
              />
            </div>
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
              className="mt-2 block min-h-10 w-full rounded-lg border border-[var(--color-border)] bg-white px-3 py-2 text-sm text-[var(--color-text)] transition-colors hover:border-slate-400"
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
              <div className="mt-2.5 space-y-2">
                {categories.map((category) => (
                  <label
                    key={category.id}
                    htmlFor={`cat-${category.slug}`}
                    className="flex min-h-6 cursor-pointer items-center gap-2.5 text-sm text-[var(--color-text)]"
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
              <div className="mt-2.5 space-y-2">
                {brands.map((brand) => (
                  <label
                    key={brand.id}
                    htmlFor={`brand-${brand.slug}`}
                    className="flex min-h-6 cursor-pointer items-center gap-2.5 text-sm text-[var(--color-text)]"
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
                <label
                  htmlFor="min-price"
                  className="block text-xs text-[var(--color-text-secondary)]"
                >
                  Від
                </label>
                <Input
                  id="min-price"
                  name="minPrice"
                  type="number"
                  min={0}
                  step="1"
                  inputMode="numeric"
                  defaultValue={current.minPrice ?? ""}
                  placeholder="0"
                  className="mt-1 tabular-nums"
                />
              </div>
              <div>
                <label
                  htmlFor="max-price"
                  className="block text-xs text-[var(--color-text-secondary)]"
                >
                  До
                </label>
                <Input
                  id="max-price"
                  name="maxPrice"
                  type="number"
                  min={0}
                  step="1"
                  inputMode="numeric"
                  defaultValue={current.maxPrice ?? ""}
                  placeholder="20000"
                  className="mt-1 tabular-nums"
                />
              </div>
            </div>
          </fieldset>

          <div>
            <label
              htmlFor="in-stock-only"
              className="flex min-h-6 cursor-pointer items-center gap-2.5 text-sm font-medium text-[var(--color-text)]"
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
            <Button type="submit" size="lg" className="w-full">
              Застосувати фільтри
            </Button>
            <Button asChild variant="outline" size="sm" className="w-full">
              <Link href="/catalog">
                <RotateCcw aria-hidden="true" className="h-3.5 w-3.5" />
                Скинути
              </Link>
            </Button>
          </div>
        </form>
      </Card>
    </aside>
  );
}
