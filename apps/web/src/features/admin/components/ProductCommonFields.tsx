import type { FieldErrors, UseFormRegister } from "react-hook-form";
import { Input } from "@/components/ui/input";
import { FormField } from "@/features/auth/components/FormField";
import type { CatalogFacet } from "@/features/catalog/types";

interface CommonFieldsValues {
  name: string;
  shortDescription: string;
  description: string;
  price: number;
  stockQuantity: number;
  categoryId: string;
  brandId: string;
  imageUrl: string;
  imageAlt: string;
}

export interface ProductCommonFieldsProps {
  idPrefix: string;
  // eslint-disable-next-line @typescript-eslint/no-explicit-any
  register: UseFormRegister<any>;
  errors: FieldErrors<CommonFieldsValues>;
  categories: CatalogFacet[];
  brands: CatalogFacet[];
}

const selectClassName =
  "flex min-h-10 w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[var(--color-accent)]";

/** Shared product form fields used by both Create and Edit admin forms. */
export function ProductCommonFields({
  idPrefix,
  register,
  errors,
  categories,
  brands,
}: ProductCommonFieldsProps) {
  return (
    <div className="grid gap-4 sm:grid-cols-2">
      <FormField id={`${idPrefix}-name`} label="Назва товару" error={errors.name?.message}>
        <Input id={`${idPrefix}-name`} {...register("name")} aria-invalid={Boolean(errors.name)} />
      </FormField>
      <FormField id={`${idPrefix}-short`} label="Короткий опис" error={errors.shortDescription?.message}>
        <Input
          id={`${idPrefix}-short`}
          {...register("shortDescription")}
          aria-invalid={Boolean(errors.shortDescription)}
        />
      </FormField>
      <FormField id={`${idPrefix}-price`} label="Ціна (UAH)" error={errors.price?.message}>
        <Input
          id={`${idPrefix}-price`}
          type="number"
          step="0.01"
          min="0.01"
          className="tabular-nums"
          {...register("price")}
          aria-invalid={Boolean(errors.price)}
        />
      </FormField>
      <FormField id={`${idPrefix}-stock`} label="Залишок на складі" error={errors.stockQuantity?.message}>
        <Input
          id={`${idPrefix}-stock`}
          type="number"
          step="1"
          min="0"
          className="tabular-nums"
          {...register("stockQuantity")}
          aria-invalid={Boolean(errors.stockQuantity)}
        />
      </FormField>
      <FormField id={`${idPrefix}-category`} label="Категорія" error={errors.categoryId?.message}>
        <select id={`${idPrefix}-category`} className={selectClassName} {...register("categoryId")}>
          <option value="">Оберіть категорію</option>
          {categories.map((cat) => (
            <option key={cat.id} value={cat.id}>
              {cat.name}
            </option>
          ))}
        </select>
      </FormField>
      <FormField id={`${idPrefix}-brand`} label="Бренд" error={errors.brandId?.message}>
        <select id={`${idPrefix}-brand`} className={selectClassName} {...register("brandId")}>
          <option value="">Оберіть бренд</option>
          {brands.map((brand) => (
            <option key={brand.id} value={brand.id}>
              {brand.name}
            </option>
          ))}
        </select>
      </FormField>
      <FormField id={`${idPrefix}-img`} label="URL зображення" error={errors.imageUrl?.message}>
        <Input id={`${idPrefix}-img`} {...register("imageUrl")} aria-invalid={Boolean(errors.imageUrl)} />
      </FormField>
      <FormField id={`${idPrefix}-alt`} label="Alt-текст зображення" error={errors.imageAlt?.message}>
        <Input id={`${idPrefix}-alt`} {...register("imageAlt")} aria-invalid={Boolean(errors.imageAlt)} />
      </FormField>
      <div className="sm:col-span-2">
        <FormField id={`${idPrefix}-desc`} label="Повний опис" error={errors.description?.message}>
          <textarea
            id={`${idPrefix}-desc`}
            rows={3}
            className="flex w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-900 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[var(--color-accent)]"
            {...register("description")}
            aria-invalid={Boolean(errors.description)}
          />
        </FormField>
      </div>
    </div>
  );
}
