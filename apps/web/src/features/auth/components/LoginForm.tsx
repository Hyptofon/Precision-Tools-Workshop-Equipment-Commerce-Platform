"use client";

import { Loader2, LogIn } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { AUTH_ROUTES } from "../constants";
import { useLoginForm } from "../hooks/useLoginForm";
import { AuthCardShell } from "./AuthCardShell";
import { AuthErrorAlert } from "./AuthErrorAlert";
import { FormField } from "./FormField";

export function LoginForm() {
  const { form, serverError, isSubmitting, onSubmit } = useLoginForm();
  const { errors } = form.formState;

  return (
    <AuthCardShell
      title="Вхід до TORQ"
      description="Увійдіть, щоб переглядати замовлення та оформлювати покупки швидше."
      footerText="Ще немає акаунту?"
      footerLinkLabel="Зареєструватися"
      footerHref={AUTH_ROUTES.register}
    >
      <form onSubmit={onSubmit} noValidate className="space-y-4">
        {serverError && <AuthErrorAlert message={serverError} />}

        <FormField id="login-email" label="Email" error={errors.email?.message}>
          <Input
            id="login-email"
            type="email"
            autoComplete="email"
            placeholder="customer@torq.dev"
            aria-invalid={Boolean(errors.email)}
            aria-describedby={errors.email ? "login-email-error" : undefined}
            {...form.register("email")}
          />
        </FormField>

        <FormField id="login-password" label="Пароль" error={errors.password?.message}>
          <Input
            id="login-password"
            type="password"
            autoComplete="current-password"
            placeholder="••••••••"
            aria-invalid={Boolean(errors.password)}
            aria-describedby={errors.password ? "login-password-error" : undefined}
            {...form.register("password")}
          />
        </FormField>

        <Button type="submit" size="lg" className="w-full" disabled={isSubmitting}>
          {isSubmitting ? (
            <>
              <Loader2 aria-hidden="true" className="h-4 w-4 animate-spin" />
              <span>Входимо…</span>
            </>
          ) : (
            <>
              <LogIn aria-hidden="true" className="h-4 w-4" />
              <span>Увійти</span>
            </>
          )}
        </Button>
      </form>
    </AuthCardShell>
  );
}
