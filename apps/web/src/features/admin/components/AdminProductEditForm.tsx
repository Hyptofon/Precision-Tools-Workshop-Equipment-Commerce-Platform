"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import type { CatalogFacet, ProductDetail } from "@/features/catalog/types";
import { updateProductFormSchema } from "../schemas";
import type { UpdateProductInput } from "../types";
import { ProductCommonFields } from "./ProductCommonFields";

export interface AdminProductEditFormProps {
  product: ProductDetail;
  categories: CatalogFacet[];
  brands: CatalogFacet[];
  isSubmitting: boolean;
  onSubmit: (productId: string, input: UpdateProductInput) => Promise<boolean>;
  onCancel: () => void;
}

export function AdminProductEditForm({
  product,
  categories,
  brands,
  isSubmitting,
  onSubmit,
  onCancel,
}: AdminProductEditFormProps) {
  const categoryId = categories.find((c) => c.slug === product.categorySlug)?.id ?? "";
  const brandId = brands.find((b) => b.slug === product.brandSlug)?.id ?? "";

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<UpdateProductInput>({
    resolver: zodResolver(updateProductFormSchema),
    defaultValues: {
      expectedVersion: product.version,
      name: product.name,
      shortDescription: product.shortDescription,
      description: product.description,
      price: product.price,
      stockQuantity: product.stockQuantity,
      categoryId,
      brandId,
      imageUrl: product.imageUrl,
      imageAlt: product.imageAlt,
      isActive: true,
    },
  });

  const submit = handleSubmit(async (values) => {
    await onSubmit(product.id, values);
  });

  return (
    <Card className="space-y-4 p-5">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div className="flex items-center gap-2">
          <h3 className="text-base font-semibold text-slate-900">Редагування: {product.sku}</h3>
          <Badge variant="accent" className="tabular-nums">
            expectedVersion: {product.version}
          </Badge>
        </div>
        <Button type="button" variant="ghost" size="sm" onClick={onCancel}>
          Скасувати
        </Button>
      </div>
      <form onSubmit={submit} className="space-y-4" noValidate>
        <input type="hidden" {...register("expectedVersion")} />
        <ProductCommonFields
          idPrefix="edit"
          register={register}
          errors={errors}
          categories={categories}
          brands={brands}
        />
        <label className="flex items-center gap-2 text-sm text-slate-800">
          <input type="checkbox" className="h-4 w-4 accent-[var(--color-accent)]" {...register("isActive")} />
          Активний у публічному каталозі
        </label>
        <div className="flex justify-end gap-2">
          <Button type="button" variant="outline" onClick={onCancel}>
            Скасувати
          </Button>
          <Button type="submit" disabled={isSubmitting}>
            {isSubmitting ? "Збереження…" : "Зберегти зміни"}
          </Button>
        </div>
      </form>
    </Card>
  );
}
