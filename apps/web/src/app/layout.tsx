import type { Metadata } from "next";
import Link from "next/link";
import { getSiteUrl } from "@/lib/env";
import "./globals.css";

const siteUrl = getSiteUrl();

export const metadata: Metadata = {
  metadataBase: new URL(siteUrl),
  title: "TORQ — Професійний інструмент та обладнання для майстерень",
  description:
    "Інтернет-магазин професійного ручного, електричного та вимірювального інструменту Bosch, Makita, DeWalt, Knipex із гарантованою наявністю на складі.",
  alternates: {
    canonical: "/",
  },
  openGraph: {
    type: "website",
    locale: "uk_UA",
    siteName: "TORQ",
    title: "TORQ — Професійний інструмент та обладнання для майстерень",
    description:
      "Інтернет-магазин професійного інструменту Bosch, Makita, DeWalt та Knipex із точними залишками та прозорим чекаутом.",
    url: "/",
  },
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="uk">
      <body className="flex min-h-screen flex-col">
        <a
          href="#main-content"
          className="sr-only focus:not-sr-only focus:fixed focus:top-2 focus:start-2 focus:z-50 focus:rounded focus:bg-slate-900 focus:px-4 focus:py-2 focus:text-white"
        >
          Перейти до основного вмісту
        </a>

        <header className="sticky top-0 z-40 border-b border-slate-200 bg-white/95 backdrop-blur">
          <div className="mx-auto flex h-16 max-w-6xl items-center justify-between px-4">
            <Link
              href="/"
              className="text-xl font-bold tracking-tight text-slate-900 hover:text-[var(--color-accent)]"
            >
              TORQ
            </Link>
            <nav aria-label="Головна навігація" className="flex items-center gap-6 text-sm font-medium">
              <Link href="/catalog" className="inline-flex min-h-6 items-center text-slate-700 hover:text-slate-900">
                Каталог
              </Link>
              <Link href="/cart" className="inline-flex min-h-6 items-center text-slate-700 hover:text-slate-900">
                Кошик
              </Link>
              <Link href="/login" className="inline-flex min-h-6 items-center text-slate-700 hover:text-slate-900">
                Увійти
              </Link>
            </nav>
          </div>
        </header>

        <main id="main-content" className="flex-1">
          {children}
        </main>

        <footer className="border-t border-slate-200 bg-white py-8 text-sm text-slate-600">
          <div className="mx-auto flex max-w-6xl flex-col items-start justify-between gap-2 px-4 sm:flex-row sm:items-center">
            <p>© 2026 TORQ — Precision Tools &amp; Workshop Equipment.</p>
            <p>Гарантія точності залишків і прозорого оформлення замовлень.</p>
          </div>
        </footer>
      </body>
    </html>
  );
}
