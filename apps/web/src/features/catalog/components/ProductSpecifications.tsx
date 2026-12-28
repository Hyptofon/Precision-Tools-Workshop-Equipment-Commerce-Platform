import { Card } from "@/components/ui/card";

interface ProductSpecificationsProps {
  brandName: string;
  categoryName: string;
  sku: string;
  stockQuantity: number;
}

export function ProductSpecifications({
  brandName,
  categoryName,
  sku,
  stockQuantity,
}: ProductSpecificationsProps) {
  const rows = [
    { label: "Бренд", value: brandName },
    { label: "Категорія", value: categoryName },
    { label: "SKU", value: sku, tabular: true },
    { label: "Залишок на складі", value: `${stockQuantity} шт.`, tabular: true },
  ];

  return (
    <section aria-labelledby="product-specs-heading" className="mt-8">
      <h2 id="product-specs-heading" className="text-lg font-semibold text-[var(--color-text)]">
        Основні характеристики
      </h2>
      <Card className="mt-3 overflow-hidden">
        <dl className="divide-y divide-slate-200 text-sm">
          {rows.map((row) => (
            <div key={row.label} className="flex justify-between gap-4 px-4 py-3">
              <dt className="text-[var(--color-text-secondary)]">{row.label}</dt>
              <dd
                className={
                  row.tabular
                    ? "tabular-nums font-medium text-[var(--color-text)]"
                    : "font-medium text-[var(--color-text)]"
                }
              >
                {row.value}
              </dd>
            </div>
          ))}
        </dl>
      </Card>
    </section>
  );
}
