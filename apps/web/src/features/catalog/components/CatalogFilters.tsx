import Link from "next/link";
import { RotateCcw, SlidersHorizontal } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import type { CatalogFacet, CatalogQueryParams } from "../types";
import { CatalogFacetGroup } from "./CatalogFacetGroup";
import { CatalogPriceRangeFilter } from "./CatalogPriceRangeFilter";
import { CatalogSearchInput } from "./CatalogSearchInput";
import { CatalogSortSelect } from "./CatalogSortSelect";

interface CatalogFiltersProps {
  categories: CatalogFacet[];
  brands: CatalogFacet[];
  current: CatalogQueryParams;
}

export function CatalogFilters({ categories, brands, current }: CatalogFiltersProps) {
  return (
    <aside aria-label="Фільтри каталогу">
      <Card className="p-5">
        <div className="mb-5 flex items-center gap-2 border-b border-slate-100 pb-3 text-sm font-semibold text-[var(--color-text)]">
          <SlidersHorizontal aria-hidden="true" className="h-4 w-4 text-[var(--color-accent)]" />
          <span>Фільтри</span>
        </div>

        <form method="get" action="/catalog" className="space-y-6">
          <CatalogSearchInput defaultValue={current.q} />
          <CatalogSortSelect defaultValue={current.sort} />
          <CatalogFacetGroup
            legend="Категорії"
            fieldName="categorySlug"
            idPrefix="cat"
            facets={categories}
            selectedSlugs={current.categorySlug ?? []}
          />
          <CatalogFacetGroup
            legend="Бренди"
            fieldName="brandSlug"
            idPrefix="brand"
            facets={brands}
            selectedSlugs={current.brandSlug ?? []}
          />
          <CatalogPriceRangeFilter minPrice={current.minPrice} maxPrice={current.maxPrice} />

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
