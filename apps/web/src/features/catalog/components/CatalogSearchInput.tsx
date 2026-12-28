import { Search } from "lucide-react";
import { Input } from "@/components/ui/input";

interface CatalogSearchInputProps {
  defaultValue?: string;
}

export function CatalogSearchInput({ defaultValue }: CatalogSearchInputProps) {
  return (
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
          defaultValue={defaultValue ?? ""}
          placeholder="Назва, SKU або опис"
          className="ps-9"
        />
      </div>
    </div>
  );
}
