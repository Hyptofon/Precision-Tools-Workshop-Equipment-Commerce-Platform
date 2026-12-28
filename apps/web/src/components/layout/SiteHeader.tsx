import Link from "next/link";
import { LayoutGrid, Wrench } from "lucide-react";
import { HeaderAuthActions } from "@/features/auth/components/HeaderAuthActions";
import { HeaderCartLink } from "@/features/cart/components/HeaderCartLink";

export function SiteHeader() {
  return (
    <header className="sticky top-0 z-40 border-b border-slate-200/90 bg-white/95 backdrop-blur">
      <div className="mx-auto flex h-16 max-w-6xl items-center justify-between gap-2 px-3 sm:px-4">
        <Link
          href="/"
          className="inline-flex shrink-0 items-center gap-2 text-lg font-extrabold tracking-tight text-slate-900 transition-colors hover:text-[var(--color-accent)] sm:gap-2.5 sm:text-xl"
        >
          <span className="inline-flex h-8 w-8 items-center justify-center rounded-lg bg-slate-900 text-white">
            <Wrench aria-hidden="true" className="h-4 w-4" />
          </span>
          <span>TORQ</span>
        </Link>

        <nav aria-label="Головна навігація" className="flex shrink-0 items-center gap-1 sm:gap-3">
          <Link
            href="/catalog"
            aria-label="Каталог"
            className="inline-flex min-h-9 min-w-9 items-center justify-center gap-1.5 rounded-lg px-2 py-1.5 text-sm font-medium text-slate-700 transition-colors hover:bg-slate-100 hover:text-slate-900 sm:px-3"
          >
            <LayoutGrid aria-hidden="true" className="h-4 w-4" />
            <span className="hidden sm:inline">Каталог</span>
          </Link>
          <HeaderCartLink />
          <HeaderAuthActions />
        </nav>
      </div>
    </header>
  );
}
