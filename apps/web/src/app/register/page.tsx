import { Suspense } from "react";
import type { Metadata } from "next";
import { RegisterForm } from "@/features/auth/components/RegisterForm";

export const metadata: Metadata = {
  title: "Реєстрація — TORQ",
  description: "Створіть обліковий запис покупця TORQ для оформлення замовлень та завантаження PDF-інвойсів.",
  robots: { index: false, follow: false },
};

export default function RegisterPage() {
  return (
    <Suspense fallback={<div className="mx-auto max-w-md px-4 py-16 text-center text-sm text-slate-500">Завантаження…</div>}>
      <RegisterForm />
    </Suspense>
  );
}
