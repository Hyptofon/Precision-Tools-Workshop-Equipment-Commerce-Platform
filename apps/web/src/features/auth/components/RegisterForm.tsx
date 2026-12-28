"use client";

import { Loader2, UserPlus } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { AUTH_ROUTES } from "../constants";
import { useRegisterForm } from "../hooks/useRegisterForm";
import { AuthCardShell } from "./AuthCardShell";
import { AuthErrorAlert } from "./AuthErrorAlert";
import { FormField } from "./FormField";
import { PasswordRulesChecklist } from "./PasswordRulesChecklist";

export function RegisterForm() {
  const { form, passwordRules, serverError, isSubmitting, onSubmit } = useRegisterForm();
  const { errors } = form.formState;
  const passwordDescribedBy = errors.password
    ? "register-password-rules register-password-error"
    : "register-password-rules";

  return (
    <AuthCardShell
      title="Реєстрація в TORQ"
      description="Створіть обліковий запис покупця для відстеження замовлень та PDF-інвойсів."
      footerText="Уже маєте акаунт?"
      footerLinkLabel="Увійти"
      footerHref={AUTH_ROUTES.login}
    >
      <form onSubmit={onSubmit} noValidate className="space-y-4">
        {serverError && <AuthErrorAlert message={serverError} />}

        <FormField id="register-full-name" label="Повне ім’я" error={errors.fullName?.message}>
          <Input
            id="register-full-name"
            type="text"
            autoComplete="name"
            placeholder="Іван Коваленко"
            aria-invalid={Boolean(errors.fullName)}
            aria-describedby={errors.fullName ? "register-full-name-error" : undefined}
            {...form.register("fullName")}
          />
        </FormField>

        <FormField id="register-email" label="Email" error={errors.email?.message}>
          <Input
            id="register-email"
            type="email"
            autoComplete="email"
            placeholder="user@example.com"
            aria-invalid={Boolean(errors.email)}
            aria-describedby={errors.email ? "register-email-error" : undefined}
            {...form.register("email")}
          />
        </FormField>

        <div className="space-y-2.5">
          <FormField id="register-password" label="Пароль" error={errors.password?.message}>
            <Input
              id="register-password"
              type="password"
              autoComplete="new-password"
              placeholder="Створіть надійний пароль"
              aria-invalid={Boolean(errors.password)}
              aria-describedby={passwordDescribedBy}
              {...form.register("password")}
            />
          </FormField>
          <PasswordRulesChecklist id="register-password-rules" rules={passwordRules} />
        </div>

        <Button type="submit" size="lg" className="w-full" disabled={isSubmitting}>
          {isSubmitting ? (
            <>
              <Loader2 aria-hidden="true" className="h-4 w-4 animate-spin" />
              <span>Створюємо акаунт…</span>
            </>
          ) : (
            <>
              <UserPlus aria-hidden="true" className="h-4 w-4" />
              <span>Зареєструватися</span>
            </>
          )}
        </Button>
      </form>
    </AuthCardShell>
  );
}
