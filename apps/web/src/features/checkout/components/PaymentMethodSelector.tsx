import type { UseFormRegister } from "react-hook-form";
import { PAYMENT_METHOD_OPTIONS } from "../constants";
import type { CheckoutFormValues } from "../types";

export interface PaymentMethodSelectorProps {
  register: UseFormRegister<CheckoutFormValues>;
  error?: string;
}

export function PaymentMethodSelector({ register, error }: PaymentMethodSelectorProps) {
  return (
    <fieldset className="space-y-3">
      <legend className="text-base font-semibold text-[var(--color-text)]">Спосіб оплати</legend>
      <div className="space-y-2.5">
        {PAYMENT_METHOD_OPTIONS.map((option) => (
          <label
            key={option.value}
            className="flex cursor-pointer items-start gap-3 rounded-xl border border-slate-200 bg-white p-4 transition-colors has-[:checked]:border-[var(--color-accent)] has-[:checked]:bg-orange-50/40"
          >
            <input
              type="radio"
              value={option.value}
              className="mt-1 h-4 w-4 accent-[var(--color-accent)]"
              {...register("paymentMethod")}
            />
            <div>
              <span className="block text-sm font-semibold text-[var(--color-text)]">
                {option.label}
              </span>
              <span className="mt-0.5 block text-xs text-[var(--color-text-secondary)]">
                {option.description}
              </span>
            </div>
          </label>
        ))}
      </div>
      {error && (
        <p role="alert" className="text-xs font-medium text-[var(--color-danger)]">
          {error}
        </p>
      )}
    </fieldset>
  );
}
