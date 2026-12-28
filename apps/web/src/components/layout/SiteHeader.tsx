import Link from "next/link";
import { LayoutGrid, ShoppingCart, User, Wrench } from "lucide-react";

export function SiteHeader() {
  return (
    <header className="sticky top-0 z-40 border-b border-slate-200/90 bg-white/95 backdrop-blur">
      <div className="mx-auto flex h-16 max-w-6xl items-center justify-between px-4">
        <Link
          href="/"
          className="inline-flex items-center gap-2.5 text-xl font-extrabold tracking-tight text-slate-900 transition-colors hover:text-[var(--color-accent)]"
        >
          <span className="inline-flex h-8 w-8 items-center justify-center rounded-lg bg-slate-900 text-white">
            <Wrench aria-hidden="true" className="h-4 w-4" />
          </span>
          <span>TORQ</span>
        </Link>

        <nav aria-label="Головна навігація" className="flex items-center gap-2 sm:gap-3">
          <Link
            href="/catalog"
            className="inline-flex min-h-9 items-center gap-1.5 rounded-lg px-3 py-1.5 text-sm font-medium text-slate-700 transition-colors hover:bg-slate-100 hover:text-slate-900"
          >
            <LayoutGrid aria-hidden="true" className="h-4 w-4" />
            <span>Каталог</span>
          </Link>
          <Link
            href="/cart"
            className="inline-flex min-h-9 items-center gap-1.5 rounded-lg px-3 py-1.5 text-sm font-medium text-slate-700 transition-colors hover:bg-slate-100 hover:text-slate-900"
          >
            <ShoppingCart aria-hidden="true" className="h-4 w-4" />
            <span>Кошик</span>
          </Link>
          <Link
            href="/login"
            className="inline-flex min-h-9 items-center gap-1.5 rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm font-medium text-slate-900 transition-colors hover:border-slate-400 hover:bg-slate-50"
          >
            <User aria-hidden="true" className="h-4 w-4" />
            <span>Увійти</span>
          </Link>
        </nav>
      </div>
    </header>
  );
}
