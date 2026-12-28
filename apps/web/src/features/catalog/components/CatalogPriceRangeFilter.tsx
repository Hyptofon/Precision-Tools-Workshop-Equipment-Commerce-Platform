import { Input } from "@/components/ui/input";

interface CatalogPriceRangeFilterProps {
  minPrice?: number;
  maxPrice?: number;
}

export function CatalogPriceRangeFilter({ minPrice, maxPrice }: CatalogPriceRangeFilterProps) {
  return (
    <fieldset>
      <legend className="text-sm font-semibold text-[var(--color-text)]">Ціна, грн</legend>
      <div className="mt-2 grid grid-cols-2 gap-3">
        <div>
          <label htmlFor="min-price" className="block text-xs text-[var(--color-text-secondary)]">
            Від
          </label>
          <Input
            id="min-price"
            name="minPrice"
            type="number"
            min={0}
            step="1"
            inputMode="numeric"
            defaultValue={minPrice ?? ""}
            placeholder="0"
            className="mt-1 tabular-nums"
          />
        </div>
        <div>
          <label htmlFor="max-price" className="block text-xs text-[var(--color-text-secondary)]">
            До
          </label>
          <Input
            id="max-price"
            name="maxPrice"
            type="number"
            min={0}
            step="1"
            inputMode="numeric"
            defaultValue={maxPrice ?? ""}
            placeholder="20000"
            className="mt-1 tabular-nums"
          />
        </div>
      </div>
    </fieldset>
  );
}
