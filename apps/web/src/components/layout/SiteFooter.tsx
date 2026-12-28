import { Wrench } from "lucide-react";

export function SiteFooter() {
  return (
    <footer className="border-t border-slate-200 bg-white py-8 text-sm text-[var(--color-text-secondary)]">
      <div className="mx-auto flex max-w-6xl flex-col items-start justify-between gap-3 px-4 sm:flex-row sm:items-center">
        <div className="flex items-center gap-2 font-semibold text-slate-900">
          <Wrench aria-hidden="true" className="h-4 w-4 text-[var(--color-accent)]" />
          <span>TORQ — Precision Tools &amp; Workshop Equipment</span>
        </div>
        <p>Гарантія точності залишків і прозорого оформлення замовлень.</p>
      </div>
    </footer>
  );
}
