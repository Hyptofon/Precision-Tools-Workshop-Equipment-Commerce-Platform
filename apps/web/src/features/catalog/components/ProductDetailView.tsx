import Link from "next/link";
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
          <div className="overflow-hidden rounded-2xl border border-slate-200 bg-[var(--color-surface)]">
            <img
              src={product.imageUrl}
              alt={product.imageAlt}
              width={640}
              height={480}
              className="aspect-[4/3] w-full object-cover outline -outline-offset-1 outline-black/10"
            />
          </div>
        </div>

        <div className="flex flex-col lg:col-span-6">
          <div className="flex flex-wrap items-center gap-3 text-sm text-[var(--color-text-secondary)]">
            <Link
              href={`/catalog?brandSlug=${encodeURIComponent(product.brandSlug)}`}
              className="font-semibold text-[var(--color-accent)] hover:underline"
            >
              {product.brandName}
            </Link>
            <span aria-hidden="true">·</span>
            <span>
              Артикул: <span className="tabular-nums font-medium text-[var(--color-text)]">{product.sku}</span>
            </span>
          </div>

          <h1 className="mt-3 text-3xl font-bold leading-tight tracking-tight text-[var(--color-text)]">
            {product.name}
          </h1>

          <p className="mt-4 max-w-[65ch] text-base leading-relaxed text-[var(--color-text-secondary)]">
            {product.shortDescription}
          </p>

          <div className="mt-6 rounded-xl border border-slate-200 bg-[var(--color-surface)] p-5">
            <div className="flex flex-wrap items-center justify-between gap-4">
              <p className="tabular-nums text-3xl font-bold text-[var(--color-text)]">
                {formatPriceUah(product.price)}
              </p>
              <StockBadge inStock={product.inStock} quantity={product.stockQuantity} />
            </div>

            <div className="mt-5 flex flex-wrap gap-3">
              {product.inStock ? (
                <Link
                  href="/cart"
                  className="inline-flex min-h-11 flex-1 items-center justify-center rounded-md bg-[var(--color-accent)] px-6 py-3 text-sm font-semibold text-white hover:bg-[var(--color-accent-hover)]"
                >
                  Перейти до кошика
                </Link>
              ) : (
                <button
                  type="button"
                  disabled
                  className="inline-flex min-h-11 flex-1 cursor-not-allowed items-center justify-center rounded-md bg-slate-200 px-6 py-3 text-sm font-semibold text-slate-500"
                >
                  Немає в наявності
                </button>
              )}
              <Link
                href="/catalog"
                className="inline-flex min-h-11 items-center justify-center rounded-md border border-slate-300 bg-white px-5 py-3 text-sm font-medium text-[var(--color-text)] hover:bg-slate-50"
              >
                До каталогу
              </Link>
            </div>
            <p className="mt-3 text-xs text-[var(--color-text-secondary)]">
              Додавання в кошик та оформлення замовлення з Idempotency-Key працюють через API; UI кошика та чекауту буде додано наступним PR.
            </p>
          </div>

          <section aria-labelledby="product-description-heading" className="mt-8">
            <h2 id="product-description-heading" className="text-lg font-semibold text-[var(--color-text)]">
              Опис товару
            </h2>
            <p className="mt-2 max-w-[65ch] text-base leading-relaxed text-[var(--color-text-secondary)]">
              {product.description}
            </p>
          </section>

          <section aria-labelledby="product-specs-heading" className="mt-8">
            <h2 id="product-specs-heading" className="text-lg font-semibold text-[var(--color-text)]">
              Основні характеристики
            </h2>
            <dl className="mt-3 divide-y divide-slate-200 rounded-xl border border-slate-200 bg-[var(--color-surface)] text-sm">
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
                <dd className="tabular-nums font-medium text-[var(--color-text)]">{product.sku}</dd>
              </div>
              <div className="flex justify-between gap-4 px-4 py-3">
                <dt className="text-[var(--color-text-secondary)]">Залишок на складі</dt>
                <dd className="tabular-nums font-medium text-[var(--color-text)]">
                  {product.stockQuantity} шт.
                </dd>
              </div>
            </dl>
          </section>
        </div>
      </article>
    </div>
  );
}
