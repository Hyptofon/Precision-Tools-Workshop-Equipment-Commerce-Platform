import Link from "next/link";
import { ShieldCheck } from "lucide-react";
import { Card } from "@/components/ui/card";

export interface AuthCardShellProps {
  title: string;
  description: string;
  footerText: string;
  footerLinkLabel: string;
  footerHref: string;
  children: React.ReactNode;
}

export function AuthCardShell({
  title,
  description,
  footerText,
  footerLinkLabel,
  footerHref,
  children,
}: AuthCardShellProps) {
  return (
    <section className="mx-auto flex w-full max-w-md flex-col justify-center px-4 py-12 sm:py-16">
      <Card className="p-6 shadow-sm sm:p-8">
        <div className="space-y-2 pb-6">
          <div className="inline-flex h-10 w-10 items-center justify-center rounded-xl bg-slate-900 text-white">
            <ShieldCheck aria-hidden="true" className="h-5 w-5" />
          </div>
          <h1 className="text-2xl font-bold tracking-tight text-slate-900">{title}</h1>
          <p className="text-sm leading-relaxed text-[var(--color-text-secondary)]">
            {description}
          </p>
        </div>
        <div className="space-y-6">
          {children}
          <p className="border-t border-slate-100 pt-4 text-center text-sm text-[var(--color-text-secondary)]">
            {footerText}{" "}
            <Link
              href={footerHref}
              className="font-semibold text-[var(--color-accent)] underline-offset-4 hover:underline"
            >
              {footerLinkLabel}
            </Link>
          </p>
        </div>
      </Card>
    </section>
  );
}
