import Link from "next/link";
import { buildCatalogQueryString } from "../queryParams";
import type { CatalogQueryParams } from "../types";

interface CatalogPaginationProps {
  currentPage: number;
  totalPages: number;
  params: CatalogQueryParams;
}

export function CatalogPagination({
  currentPage,
  totalPages,
  params,
}: CatalogPaginationProps) {
  if (totalPages <= 1) {
    return null;
  }

  const pageHref = (page: number) => {
    const qs = buildCatalogQueryString({ ...params, page });
    return qs ? `/catalog?${qs}` : "/catalog";
  };

  const pages = Array.from({ length: totalPages }, (_, index) => index + 1);

  return (
    <nav
      aria-label="Пагінація каталогу"
      className="mt-8 flex flex-wrap items-center justify-center gap-2"
    >
      {currentPage > 1 ? (
        <Link
          href={pageHref(currentPage - 1)}
          className="inline-flex min-h-10 min-w-10 items-center justify-center rounded-md border border-slate-300 bg-white px-3 text-sm font-medium text-[var(--color-text)] hover:bg-slate-50"
        >
          Назад
        </Link>
      ) : (
        <span
          aria-disabled="true"
          className="inline-flex min-h-10 min-w-10 items-center justify-center rounded-md border border-slate-200 bg-slate-100 px-3 text-sm font-medium text-slate-400"
        >
          Назад
        </span>
      )}

      {pages.map((page) =>
        page === currentPage ? (
          <span
            key={page}
            aria-current="page"
            className="inline-flex min-h-10 min-w-10 items-center justify-center rounded-md bg-[var(--color-accent)] px-3 text-sm font-semibold tabular-nums text-white"
          >
            {page}
          </span>
        ) : (
          <Link
            key={page}
            href={pageHref(page)}
            className="inline-flex min-h-10 min-w-10 items-center justify-center rounded-md border border-slate-300 bg-white px-3 text-sm font-medium tabular-nums text-[var(--color-text)] hover:bg-slate-50"
          >
            {page}
          </Link>
        ),
      )}

      {currentPage < totalPages ? (
        <Link
          href={pageHref(currentPage + 1)}
          className="inline-flex min-h-10 min-w-10 items-center justify-center rounded-md border border-slate-300 bg-white px-3 text-sm font-medium text-[var(--color-text)] hover:bg-slate-50"
        >
          Далі
        </Link>
      ) : (
        <span
          aria-disabled="true"
          className="inline-flex min-h-10 min-w-10 items-center justify-center rounded-md border border-slate-200 bg-slate-100 px-3 text-sm font-medium text-slate-400"
        >
          Далі
        </span>
      )}
    </nav>
  );
}
