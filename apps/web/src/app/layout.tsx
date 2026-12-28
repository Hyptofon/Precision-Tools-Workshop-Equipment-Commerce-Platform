import type { Metadata } from "next";
import { Inter } from "next/font/google";
import Link from "next/link";
import { LayoutGrid, ShoppingCart, User, Wrench } from "lucide-react";
import { getSiteUrl } from "@/lib/env";
import "./globals.css";

const inter = Inter({
  subsets: ["latin", "cyrillic"],
  display: "swap",
  variable: "--font-inter",
});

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
    <html lang="uk" className={inter.variable}>
      <body className="flex min-h-screen flex-col">
        <a
          href="#main-content"
          className="sr-only focus:not-sr-only focus:fixed focus:top-2 focus:start-2 focus:z-50 focus:rounded-md focus:bg-slate-900 focus:px-4 focus:py-2 focus:text-sm focus:font-semibold focus:text-white"
        >
          Перейти до основного вмісту
        </a>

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

        <main id="main-content" className="flex-1">
          {children}
        </main>

        <footer className="border-t border-slate-200 bg-white py-8 text-sm text-[var(--color-text-secondary)]">
          <div className="mx-auto flex max-w-6xl flex-col items-start justify-between gap-3 px-4 sm:flex-row sm:items-center">
            <div className="flex items-center gap-2 font-semibold text-slate-900">
              <Wrench aria-hidden="true" className="h-4 w-4 text-[var(--color-accent)]" />
              <span>TORQ — Precision Tools &amp; Workshop Equipment</span>
            </div>
            <p>Гарантія точності залишків і прозорого оформлення замовлень.</p>
          </div>
        </footer>
      </body>
    </html>
  );
}
