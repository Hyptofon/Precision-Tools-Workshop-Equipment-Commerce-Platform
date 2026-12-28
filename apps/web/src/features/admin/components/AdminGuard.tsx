import Link from "next/link";
import { ShieldAlert, Lock } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";

export interface AdminGuardProps {
  isHydrating: boolean;
  isSignedIn: boolean;
  isAdmin: boolean;
  children: React.ReactNode;
}

/** UX-only guard for /admin. Server enforces [Authorize(Policy = "AdminOnly")]. */
export function AdminGuard({ isHydrating, isSignedIn, isAdmin, children }: AdminGuardProps) {
  if (isHydrating) {
    return (
      <Card className="p-8 text-center text-sm text-[var(--color-text-secondary)]">
        Перевірка прав доступу…
      </Card>
    );
  }

  if (!isSignedIn) {
    return (
      <Card className="mx-auto max-w-md space-y-4 p-8 text-center">
        <Lock aria-hidden="true" className="mx-auto h-8 w-8 text-[var(--color-text-secondary)]" />
        <h2 className="text-lg font-semibold text-slate-900">Потрібна авторизація</h2>
        <p className="text-sm text-[var(--color-text-secondary)]">
          Увійдіть під обліковим записом адміністратора, щоб керувати каталогом і замовленнями.
        </p>
        <Button asChild>
          <Link href="/login?next=/admin">Увійти</Link>
        </Button>
      </Card>
    );
  }

  if (!isAdmin) {
    return (
      <Card className="mx-auto max-w-md space-y-4 p-8 text-center" role="alert">
        <ShieldAlert aria-hidden="true" className="mx-auto h-8 w-8 text-[var(--color-danger)]" />
        <h2 className="text-lg font-semibold text-slate-900">Доступ заборонено (403)</h2>
        <p className="text-sm text-[var(--color-text-secondary)]">
          Цей розділ доступний лише адміністраторам. Сервер відхиляє несанкціоновані запити до{" "}
          <code className="rounded bg-slate-100 px-1 py-0.5 text-xs">/api/v1/admin/*</code>.
        </p>
        <Button asChild variant="outline">
          <Link href="/catalog">Повернутися до каталогу</Link>
        </Button>
      </Card>
    );
  }

  return <>{children}</>;
}
