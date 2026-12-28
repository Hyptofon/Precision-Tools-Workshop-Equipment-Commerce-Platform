import Link from "next/link";
import { ShieldCheck, Truck } from "lucide-react";
import { Card } from "@/components/ui/card";
import type { ProductDetail } from "../types";
import { ProductBreadcrumbs } from "./ProductBreadcrumbs";
import { ProductPurchasePanel } from "./ProductPurchasePanel";
import { ProductSpecifications } from "./ProductSpecifications";

interface ProductDetailViewProps {
  product: ProductDetail;
}

export function ProductDetailView({ product }: ProductDetailViewProps) {
  return (
    <div className="mx-auto max-w-6xl px-4 py-8">
      <ProductBreadcrumbs
        categoryName={product.categoryName}
        categorySlug={product.categorySlug}
        productName={product.name}
      />

      <article className="grid gap-10 lg:grid-cols-12">
        <div className="lg:col-span-6">
          <Card className="overflow-hidden rounded-2xl">
            <img
              src={product.imageUrl}
              alt={product.imageAlt}
              width={640}
              height={480}
              className="aspect-[4/3] w-full object-cover outline -outline-offset-1 outline-black/10"
            />
          </Card>

          <div className="mt-4 grid gap-3 sm:grid-cols-2">
            <Card className="flex items-start gap-3 p-4 text-xs text-[var(--color-text-secondary)]">
              <Truck aria-hidden="true" className="mt-0.5 h-4 w-4 shrink-0 text-[var(--color-accent)]" />
              <div>
                <p className="font-semibold text-[var(--color-text)]">Безкоштовна доставка</p>
                <p className="mt-0.5">Для замовлень від 5 000,00 грн.</p>
              </div>
            </Card>
            <Card className="flex items-start gap-3 p-4 text-xs text-[var(--color-text-secondary)]">
              <ShieldCheck aria-hidden="true" className="mt-0.5 h-4 w-4 shrink-0 text-[var(--color-accent)]" />
              <div>
                <p className="font-semibold text-[var(--color-text)]">Атомарний резерв</p>
                <p className="mt-0.5">Залишок фіксується в PostgreSQL.</p>
              </div>
            </Card>
          </div>
        </div>

        <div className="flex flex-col lg:col-span-6">
          <div className="flex flex-wrap items-center gap-3 text-sm text-[var(--color-text-secondary)]">
            <Link
              href={`/catalog?brandSlug=${encodeURIComponent(product.brandSlug)}`}
              className="font-semibold uppercase tracking-wide text-[var(--color-accent)] hover:underline"
            >
              {product.brandName}
            </Link>
            <span aria-hidden="true">·</span>
            <span>
              Артикул:{" "}
              <span className="tabular-nums font-medium text-[var(--color-text)]">
                {product.sku}
              </span>
            </span>
          </div>

          <h1 className="mt-3 text-3xl font-extrabold leading-tight tracking-tight text-[var(--color-text)]">
            {product.name}
          </h1>

          <p className="mt-4 max-w-[65ch] text-base leading-relaxed text-[var(--color-text-secondary)]">
            {product.shortDescription}
          </p>

          <ProductPurchasePanel
            productId={product.id}
            slug={product.slug}
            price={product.price}
            inStock={product.inStock}
            stockQuantity={product.stockQuantity}
          />

          <section aria-labelledby="product-description-heading" className="mt-8">
            <h2
              id="product-description-heading"
              className="text-lg font-semibold text-[var(--color-text)]"
            >
              Опис товару
            </h2>
            <p className="mt-2 max-w-[65ch] text-base leading-relaxed text-[var(--color-text-secondary)]">
              {product.description}
            </p>
          </section>

          <ProductSpecifications
            brandName={product.brandName}
            categoryName={product.categoryName}
            sku={product.sku}
            stockQuantity={product.stockQuantity}
          />
        </div>
      </article>
    </div>
  );
}
