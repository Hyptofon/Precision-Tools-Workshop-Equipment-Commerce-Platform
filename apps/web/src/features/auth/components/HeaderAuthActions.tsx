"use client";

import Link from "next/link";
import { LogOut, Package, Shield, User } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { AUTH_ROUTES } from "../constants";
import { useAuth } from "../hooks/useAuth";

export function HeaderAuthActions() {
  const { user, isHydrating, logout } = useAuth();

  if (isHydrating) {
    return (
      <span
        aria-label="Перевірка сесії"
        className="inline-flex min-h-9 w-14 items-center justify-center rounded-lg border border-slate-200 bg-slate-50 text-xs text-slate-500 sm:w-24"
      >
        …
      </span>
    );
  }

  if (!user) {
    return (
      <Link
        href={AUTH_ROUTES.login}
        className="inline-flex min-h-9 items-center gap-1.5 rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm font-medium text-slate-900 transition-colors hover:border-slate-400 hover:bg-slate-50"
      >
        <User aria-hidden="true" className="h-4 w-4" />
        <span>Увійти</span>
      </Link>
    );
  }

  const displayName = user.fullName.trim().split(/\s+/)[0] || user.email;
  const isAdmin = user.role === "admin";

  return (
    <div className="flex items-center gap-2">
      <Link
        href={isAdmin ? AUTH_ROUTES.admin : AUTH_ROUTES.orders}
        className="inline-flex min-h-9 items-center gap-1.5 rounded-lg px-2.5 py-1.5 text-sm font-medium text-slate-800 transition-colors hover:bg-slate-100"
      >
        {isAdmin ? (
          <Shield aria-hidden="true" className="h-4 w-4 text-[var(--color-accent)]" />
        ) : (
          <Package aria-hidden="true" className="h-4 w-4 text-slate-600" />
        )}
        <span className="max-w-28 truncate">{displayName}</span>
        {isAdmin && (
          <Badge variant="accent" className="hidden px-1.5 py-0 text-[10px] sm:inline-flex">
            Admin
          </Badge>
        )}
      </Link>
      <Button
        type="button"
        variant="outline"
        size="sm"
        onClick={() => void logout()}
        aria-label="Вийти з акаунту"
      >
        <LogOut aria-hidden="true" className="h-3.5 w-3.5" />
        <span className="hidden sm:inline">Вийти</span>
      </Button>
    </div>
  );
}
