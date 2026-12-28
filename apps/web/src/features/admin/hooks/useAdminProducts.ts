"use client";

import { useCallback, useEffect, useState } from "react";
import { catalogApiService } from "@/features/catalog/api";
import type { CatalogFacet, ProductDetail, ProductSummary } from "@/features/catalog/types";
import { adminApi } from "../api";
import type { AdminApiService, CreateProductInput, UpdateProductInput } from "../types";

export function useAdminProducts(accessToken: string | null, service: AdminApiService = adminApi) {
  const [products, setProducts] = useState<ProductSummary[]>([]);
  const [categories, setCategories] = useState<CatalogFacet[]>([]);
  const [brands, setBrands] = useState<CatalogFacet[]>([]);
  const [editing, setEditing] = useState<ProductDetail | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  const loadAll = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    const [prodRes, catRes, brandRes] = await Promise.all([
      catalogApiService.fetchProducts({ page: 1, pageSize: 48, sort: "newest" }),
      catalogApiService.fetchCategories(),
      catalogApiService.fetchBrands(),
    ]);
    if (prodRes.error || !prodRes.data) setError(prodRes.error ?? "Не вдалося завантажити товари.");
    else setProducts(prodRes.data.items);
    if (catRes.data) setCategories(catRes.data);
    if (brandRes.data) setBrands(brandRes.data);
    setIsLoading(false);
  }, []);

  useEffect(() => {
    void loadAll();
  }, [loadAll]);

  const startEdit = useCallback(async (slug: string) => {
    setError(null);
    setNotice(null);
    const result = await catalogApiService.fetchProductBySlug(slug);
    if (result.error || !result.data) {
      setError(result.error ?? "Не вдалося завантажити деталі товару.");
      return;
    }
    setEditing(result.data);
  }, []);

  const create = useCallback(
    async (input: CreateProductInput) => {
      if (!accessToken) return false;
      setIsSubmitting(true);
      setError(null);
      setNotice(null);
      const res = await service.createProduct(accessToken, input);
      setIsSubmitting(false);
      if (res.error || !res.data) {
        setError(res.error ?? "Не вдалося створити товар.");
        return false;
      }
      setNotice(`Товар «${res.data.name}» створено (v${res.data.version}).`);
      await loadAll();
      return true;
    },
    [accessToken, loadAll, service],
  );

  const update = useCallback(
    async (productId: string, input: UpdateProductInput) => {
      if (!accessToken) return false;
      setIsSubmitting(true);
      setError(null);
      setNotice(null);
      const res = await service.updateProduct(accessToken, productId, input);
      setIsSubmitting(false);
      if (res.error || !res.data) {
        setError(
          res.status === 409
            ? "Конфлікт версій (CONCURRENCY_CONFLICT): товар вже змінено. Оновіть дані."
            : (res.error ?? "Не вдалося оновити товар."),
        );
        return false;
      }
      setNotice(`Товар «${res.data.name}» оновлено (v${res.data.version}).`);
      setEditing(null);
      await loadAll();
      return true;
    },
    [accessToken, loadAll, service],
  );

  const deactivate = useCallback(
    async (product: ProductSummary) => {
      if (!accessToken) return;
      setIsSubmitting(true);
      setError(null);
      setNotice(null);
      const res = await service.deactivateProduct(accessToken, product.id);
      setIsSubmitting(false);
      if (res.error) return setError(res.error);
      setNotice(`Товар «${product.name}» деактивовано.`);
      await loadAll();
    },
    [accessToken, loadAll, service],
  );

  return {
    products, categories, brands, editing, setEditing,
    isLoading, isSubmitting, error, notice,
    reload: loadAll, startEdit, create, update, deactivate,
  };
}
