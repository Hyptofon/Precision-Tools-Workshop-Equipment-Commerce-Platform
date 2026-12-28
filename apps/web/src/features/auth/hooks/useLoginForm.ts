"use client";

import { useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { resolveAuthErrorMessage } from "../errorMessage";
import { getSafeRedirectPath } from "../safeRedirect";
import { loginFormSchema, type LoginFormValues } from "../schemas";
import { useAuth } from "./useAuth";

/** Manages login form state, Zod validation, server errors, and safe redirect. */
export function useLoginForm() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const { login } = useAuth();
  const [serverError, setServerError] = useState<string | null>(null);

  const form = useForm<LoginFormValues>({
    resolver: zodResolver(loginFormSchema),
    defaultValues: { email: "", password: "" },
    mode: "onBlur",
  });

  const onSubmit = form.handleSubmit(async (values) => {
    setServerError(null);
    const result = await login(values);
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
    serverError,
    isSubmitting: form.formState.isSubmitting,
    onSubmit,
  };
}
