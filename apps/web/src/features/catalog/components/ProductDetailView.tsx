import Link from "next/link";
import { ArrowLeft, ShieldCheck, ShoppingCart, Truck } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { formatPriceUah } from "../formatters";
import type { ProductDetail } from "../types";
import { StockBadge } from "./StockBadge";

interface ProductDetailViewProps {
  product: ProductDetail;
}

export function ProductDetailView({ product }: ProductDetailViewProps) {
  return (
    <div className="mx-auto max-w-6xl px-4 py-8">
      <nav aria-label="Хлібні крихти" className="mb-6 text-sm text-[var(--color-text-secondary)]">
        <ol className="flex flex-wrap items-center gap-2">
          <li>
            <Link href="/" className="hover:text-[var(--color-text)]">
              Головна
            </Link>
          </li>
          <li aria-hidden="true">/</li>
          <li>
            <Link href="/catalog" className="hover:text-[var(--color-text)]">
              Каталог
            </Link>
          </li>
          <li aria-hidden="true">/</li>
          <li>
            <Link
              href={`/catalog?categorySlug=${encodeURIComponent(product.categorySlug)}`}
              className="hover:text-[var(--color-text)]"
            >
              {product.categoryName}
            </Link>
          </li>
          <li aria-hidden="true">/</li>
          <li aria-current="page" className="font-medium text-[var(--color-text)]">
            {product.name}
          </li>
        </ol>
      </nav>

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

          <Card className="mt-6 p-5">
            <div className="flex flex-wrap items-center justify-between gap-4">
              <p className="tabular-nums text-3xl font-extrabold text-[var(--color-text)]">
                {formatPriceUah(product.price)}
              </p>
              <StockBadge inStock={product.inStock} quantity={product.stockQuantity} />
            </div>

            <div className="mt-5 flex flex-wrap gap-3">
              {product.inStock ? (
                <Button asChild size="lg" className="flex-1">
                  <Link href="/cart">
                    <ShoppingCart aria-hidden="true" className="h-4 w-4" />
                    Перейти до кошика
                  </Link>
                </Button>
              ) : (
                <Button type="button" size="lg" disabled className="flex-1 bg-slate-200 text-slate-500">
                  Немає в наявності
                </Button>
              )}
              <Button asChild variant="outline" size="lg">
                <Link href="/catalog">
                  <ArrowLeft aria-hidden="true" className="h-4 w-4" />
                  До каталогу
                </Link>
              </Button>
            </div>
            <p className="mt-3 text-xs text-[var(--color-text-secondary)]">
              Додавання в кошик та оформлення замовлення з Idempotency-Key працюють через API; UI кошика та чекауту буде додано наступним PR.
            </p>
          </Card>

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

          <section aria-labelledby="product-specs-heading" className="mt-8">
            <h2
              id="product-specs-heading"
              className="text-lg font-semibold text-[var(--color-text)]"
            >
              Основні характеристики
            </h2>
            <Card className="mt-3 overflow-hidden">
              <dl className="divide-y divide-slate-200 text-sm">
                <div className="flex justify-between gap-4 px-4 py-3">
                  <dt className="text-[var(--color-text-secondary)]">Бренд</dt>
                  <dd className="font-medium text-[var(--color-text)]">{product.brandName}</dd>
                </div>
                <div className="flex justify-between gap-4 px-4 py-3">
                  <dt className="text-[var(--color-text-secondary)]">Категорія</dt>
                  <dd className="font-medium text-[var(--color-text)]">{product.categoryName}</dd>
                </div>
                <div className="flex justify-between gap-4 px-4 py-3">
                  <dt className="text-[var(--color-text-secondary)]">SKU</dt>
                  <dd className="tabular-nums font-medium text-[var(--color-text)]">
                    {product.sku}
                  </dd>
                </div>
                <div className="flex justify-between gap-4 px-4 py-3">
                  <dt className="text-[var(--color-text-secondary)]">Залишок на складі</dt>
                  <dd className="tabular-nums font-medium text-[var(--color-text)]">
                    {product.stockQuantity} шт.
                  </dd>
                </div>
              </dl>
            </Card>
          </section>
        </div>
      </article>
    </div>
  );
}
