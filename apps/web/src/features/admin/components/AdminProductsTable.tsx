import { Pencil, Trash2 } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import type { ProductSummary } from "@/features/catalog/types";
import { formatPriceUah } from "@/lib/formatters/currency";

export interface AdminProductsTableProps {
  products: ProductSummary[];
  isLoading: boolean;
  isSubmitting: boolean;
  onEdit: (slug: string) => void;
  onDeactivate: (product: ProductSummary) => void;
}

export function AdminProductsTable({
  products,
  isLoading,
  isSubmitting,
  onEdit,
  onDeactivate,
}: AdminProductsTableProps) {
  return (
    <Card className="overflow-x-auto">
      {isLoading ? (
        <p className="p-6 text-sm text-[var(--color-text-secondary)]">Завантаження товарів…</p>
      ) : (
        <table className="w-full min-w-[640px] text-start text-sm">
          <thead className="border-b border-slate-200 bg-slate-50 text-xs uppercase text-[var(--color-text-secondary)]">
            <tr>
              <th className="px-4 py-3 font-semibold">SKU</th>
              <th className="px-4 py-3 font-semibold">Назва</th>
              <th className="px-4 py-3 font-semibold">Ціна</th>
              <th className="px-4 py-3 font-semibold">Залишок</th>
              <th className="px-4 py-3 text-end font-semibold">Дії</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {products.map((product) => (
              <tr key={product.id} className="hover:bg-slate-50/70">
                <td className="px-4 py-3 font-mono text-xs tabular-nums">{product.sku}</td>
                <td className="px-4 py-3 font-medium text-slate-900">{product.name}</td>
                <td className="px-4 py-3 tabular-nums">{formatPriceUah(product.price)}</td>
                <td className="px-4 py-3 tabular-nums">{product.stockQuantity}</td>
                <td className="px-4 py-3">
                  <div className="flex justify-end gap-2">
                    <Button
                      type="button"
                      variant="outline"
                      size="sm"
                      disabled={isSubmitting}
                      onClick={() => onEdit(product.slug)}
                    >
                      <Pencil aria-hidden="true" className="h-3.5 w-3.5" />
                      Змінити
                    </Button>
                    <Button
                      type="button"
                      variant="ghost"
                      size="sm"
                      disabled={isSubmitting}
                      aria-label={`Деактивувати ${product.name}`}
                      onClick={() => onDeactivate(product)}
                    >
                      <Trash2 aria-hidden="true" className="h-3.5 w-3.5 text-[var(--color-danger)]" />
                    </Button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </Card>
  );
}
