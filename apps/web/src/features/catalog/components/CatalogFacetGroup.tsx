import type { CatalogFacet } from "../types";

interface CatalogFacetGroupProps {
  legend: string;
  fieldName: "categorySlug" | "brandSlug";
  idPrefix: string;
  facets: CatalogFacet[];
  selectedSlugs: string[];
}

export function CatalogFacetGroup({
  legend,
  fieldName,
  idPrefix,
  facets,
  selectedSlugs,
}: CatalogFacetGroupProps) {
  if (facets.length === 0) {
    return null;
  }

  const selected = new Set(selectedSlugs);

  return (
    <fieldset>
      <legend className="text-sm font-semibold text-[var(--color-text)]">{legend}</legend>
      <div className="mt-2.5 space-y-2">
        {facets.map((facet) => {
          const inputId = `${idPrefix}-${facet.slug}`;
          return (
            <label
              key={facet.id}
              htmlFor={inputId}
              className="flex min-h-6 cursor-pointer items-center gap-2.5 text-sm text-[var(--color-text)]"
            >
              <input
                id={inputId}
                type="checkbox"
                name={fieldName}
                value={facet.slug}
                defaultChecked={selected.has(facet.slug)}
                className="h-4 w-4 rounded border-slate-400 accent-[var(--color-accent)]"
              />
              <span>{facet.name}</span>
            </label>
          );
        })}
      </div>
    </fieldset>
  );
}
