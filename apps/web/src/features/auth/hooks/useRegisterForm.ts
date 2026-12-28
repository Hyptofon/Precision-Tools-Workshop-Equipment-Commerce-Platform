"use client";

import { useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { resolveAuthErrorMessage } from "../errorMessage";
import { evaluatePasswordRules } from "../passwordRules";
import { getSafeRedirectPath } from "../safeRedirect";
import { registerFormSchema, type RegisterFormValues } from "../schemas";
import { useAuth } from "./useAuth";

/** Manages registration form state, live password rules, Zod validation, and safe redirect. */
export function useRegisterForm() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const { register } = useAuth();
  const [serverError, setServerError] = useState<string | null>(null);

  const form = useForm<RegisterFormValues>({
    resolver: zodResolver(registerFormSchema),
    defaultValues: { fullName: "", email: "", password: "" },
    mode: "onBlur",
  });

  const watchedPassword = form.watch("password");
  const passwordRules = evaluatePasswordRules(watchedPassword ?? "");

  const onSubmit = form.handleSubmit(async (values) => {
    setServerError(null);
    const result = await register(values);
    if (!result.data) {
      setServerError(
        resolveAuthErrorMessage(result.errorCode, result.error, result.retryAfter),
      );
      return;
    }

    const nextPath = getSafeRedirectPath(searchParams.get("next"));
    router.push(nextPath);
    router.refresh();
  });

  return {
    form,
    passwordRules,
    serverError,
    isSubmitting: form.formState.isSubmitting,
    onSubmit,
  };
}
