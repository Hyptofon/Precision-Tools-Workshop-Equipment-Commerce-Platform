"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { FormField } from "@/features/auth/components/FormField";
import type { CatalogFacet } from "@/features/catalog/types";
import { createProductFormSchema } from "../schemas";
import type { CreateProductInput } from "../types";
import { ProductCommonFields } from "./ProductCommonFields";

export interface AdminProductCreateFormProps {
  categories: CatalogFacet[];
  brands: CatalogFacet[];
  isSubmitting: boolean;
  onSubmit: (input: CreateProductInput) => Promise<boolean>;
  onCancel: () => void;
}

export function AdminProductCreateForm({
  categories,
  brands,
  isSubmitting,
  onSubmit,
  onCancel,
}: AdminProductCreateFormProps) {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<CreateProductInput>({
    resolver: zodResolver(createProductFormSchema),
    defaultValues: {
      sku: "",
      slug: "",
      name: "",
      shortDescription: "",
      description: "",
      price: 0,
      stockQuantity: 0,
      categoryId: categories[0]?.id ?? "",
      brandId: brands[0]?.id ?? "",
      imageUrl: "/images/products/makita-ddf486z.svg",
      imageAlt: "",
    },
  });

  const submit = handleSubmit(async (values) => {
    const ok = await onSubmit(values);
    if (ok) onCancel();
  });

  return (
    <Card className="space-y-4 p-5">
      <div className="flex items-center justify-between gap-2">
        <h3 className="text-base font-semibold text-slate-900">Новий товар</h3>
        <Button type="button" variant="ghost" size="sm" onClick={onCancel}>
          Скасувати
        </Button>
      </div>
      <form onSubmit={submit} className="space-y-4" noValidate>
        <div className="grid gap-4 sm:grid-cols-2">
          <FormField id="create-sku" label="SKU" error={errors.sku?.message}>
            <Input id="create-sku" placeholder="TRQ-NEW-001" {...register("sku")} />
          </FormField>
          <FormField id="create-slug" label="Slug (URL)" error={errors.slug?.message}>
            <Input id="create-slug" placeholder="torq-new-tool" {...register("slug")} />
          </FormField>
        </div>
        <ProductCommonFields
          idPrefix="create"
          register={register}
          errors={errors}
          categories={categories}
          brands={brands}
        />
        <div className="flex justify-end gap-2">
          <Button type="button" variant="outline" onClick={onCancel}>
            Скасувати
          </Button>
          <Button type="submit" disabled={isSubmitting}>
            {isSubmitting ? "Збереження…" : "Створити товар"}
          </Button>
        </div>
      </form>
    </Card>
  );
}
