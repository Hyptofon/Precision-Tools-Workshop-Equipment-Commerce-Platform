import type { Metadata } from "next";
import { AdminDashboardView } from "@/features/admin/components/AdminDashboardView";

export const metadata: Metadata = {
  title: "Адмін-панель | TORQ",
  robots: { index: false, follow: false },
};

export default function AdminPage() {
  return (
    <div className="space-y-6">
      <div className="space-y-1">
        <h1 className="text-2xl font-bold tracking-tight text-slate-900">Адмін-панель</h1>
        <p className="text-sm text-[var(--color-text-secondary)]">
          Керування каталогом товарів, статусами замовлень та журналом аудиту.
        </p>
      </div>
      <AdminDashboardView />
    </div>
  );
}
