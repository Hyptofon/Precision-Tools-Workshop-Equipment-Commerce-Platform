"use client";

import { useState } from "react";
import { Plus, RefreshCw } from "lucide-react";
import { Button } from "@/components/ui/button";
import { useAdminProducts } from "../hooks/useAdminProducts";
import { AdminFeedbackBanner } from "./AdminFeedbackBanner";
import { AdminProductCreateForm } from "./AdminProductCreateForm";
import { AdminProductEditForm } from "./AdminProductEditForm";
import { AdminProductsTable } from "./AdminProductsTable";

export interface AdminProductsTabProps {
  accessToken: string;
}

export function AdminProductsTab({ accessToken }: AdminProductsTabProps) {
  const [showCreate, setShowCreate] = useState(false);
  const {
    products, categories, brands, editing, setEditing,
    isLoading, isSubmitting, error, notice,
    reload, startEdit, create, update, deactivate,
  } = useAdminProducts(accessToken);

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <p className="text-sm text-[var(--color-text-secondary)]">
          Активні товари каталогу: <span className="font-semibold tabular-nums">{products.length}</span>
        </p>
        <div className="flex items-center gap-2">
          <Button type="button" variant="outline" size="sm" onClick={() => void reload()}>
            <RefreshCw aria-hidden="true" className="h-3.5 w-3.5" />
            Оновити
          </Button>
          <Button
            type="button"
            size="sm"
            onClick={() => {
              setEditing(null);
              setShowCreate((prev) => !prev);
            }}
          >
            <Plus aria-hidden="true" className="h-3.5 w-3.5" />
            Додати товар
          </Button>
        </div>
      </div>

      <AdminFeedbackBanner error={error} notice={notice} />

      {showCreate && (
        <AdminProductCreateForm
          categories={categories}
          brands={brands}
          isSubmitting={isSubmitting}
          onSubmit={create}
          onCancel={() => setShowCreate(false)}
        />
      )}

      {editing && (
        <AdminProductEditForm
          key={`${editing.id}-${editing.version}`}
          product={editing}
          categories={categories}
          brands={brands}
          isSubmitting={isSubmitting}
          onSubmit={update}
          onCancel={() => setEditing(null)}
        />
      )}

      <AdminProductsTable
        products={products}
        isLoading={isLoading}
        isSubmitting={isSubmitting}
        onEdit={(slug) => {
          setShowCreate(false);
          void startEdit(slug);
        }}
        onDeactivate={(product) => void deactivate(product)}
      />
    </div>
  );
}
