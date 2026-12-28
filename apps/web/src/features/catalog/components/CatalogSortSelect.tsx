import { CATALOG_SORT_OPTIONS } from "../constants";
import type { CatalogSort } from "../types";

interface CatalogSortSelectProps {
  defaultValue?: CatalogSort;
}

export function CatalogSortSelect({ defaultValue }: CatalogSortSelectProps) {
  return (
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
        defaultValue={defaultValue ?? "newest"}
        className="mt-2 block min-h-10 w-full rounded-lg border border-[var(--color-border)] bg-white px-3 py-2 text-sm text-[var(--color-text)] transition-colors hover:border-slate-400"
      >
        {CATALOG_SORT_OPTIONS.map((option) => (
          <option key={option.value} value={option.value}>
            {option.label}
          </option>
        ))}
      </select>
    </div>
  );
}
