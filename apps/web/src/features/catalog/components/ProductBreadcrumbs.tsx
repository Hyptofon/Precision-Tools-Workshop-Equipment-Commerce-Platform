import Link from "next/link";

interface ProductBreadcrumbsProps {
  categoryName: string;
  categorySlug: string;
  productName: string;
}

export function ProductBreadcrumbs({
  categoryName,
  categorySlug,
  productName,
}: ProductBreadcrumbsProps) {
  return (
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
            href={`/catalog?categorySlug=${encodeURIComponent(categorySlug)}`}
            className="hover:text-[var(--color-text)]"
          >
            {categoryName}
          </Link>
        </li>
        <li aria-hidden="true">/</li>
        <li aria-current="page" className="font-medium text-[var(--color-text)]">
          {productName}
        </li>
      </ol>
    </nav>
  );
}
