import { Suspense } from "react";
import type { Metadata } from "next";
import { LoginForm } from "@/features/auth/components/LoginForm";

export const metadata: Metadata = {
  title: "Вхід — TORQ",
  description: "Увійдіть до свого облікового запису TORQ для доступу до замовлень і кошика.",
  robots: { index: false, follow: false },
};

export default function LoginPage() {
  return (
    <Suspense fallback={<div className="mx-auto max-w-md px-4 py-16 text-center text-sm text-slate-500">Завантаження…</div>}>
      <LoginForm />
    </Suspense>
  );
}
