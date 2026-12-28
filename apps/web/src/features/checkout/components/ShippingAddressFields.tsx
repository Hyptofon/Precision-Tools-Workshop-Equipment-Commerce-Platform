import type { FieldErrors, UseFormRegister } from "react-hook-form";
import { Input } from "@/components/ui/input";
import { FormField } from "@/features/auth/components/FormField";
import type { CheckoutFormValues } from "../types";

export interface ShippingAddressFieldsProps {
  register: UseFormRegister<CheckoutFormValues>;
  errors?: FieldErrors<CheckoutFormValues>["shippingAddress"];
}

export function ShippingAddressFields({ register, errors }: ShippingAddressFieldsProps) {
  return (
    <fieldset className="space-y-4">
      <legend className="text-base font-semibold text-[var(--color-text)]">Адреса доставки</legend>

      <FormField
        id="recipientName"
        label="Ім’я та прізвище отримувача"
        error={errors?.recipientName?.message}
      >
        <Input
          id="recipientName"
          autoComplete="name"
          aria-invalid={Boolean(errors?.recipientName)}
          aria-describedby={errors?.recipientName ? "recipientName-error" : undefined}
          {...register("shippingAddress.recipientName")}
        />
      </FormField>

      <div className="grid gap-4 sm:grid-cols-2">
        <FormField id="phone" label="Телефон" error={errors?.phone?.message}>
          <Input
            id="phone"
            type="tel"
            inputMode="tel"
            autoComplete="tel"
            placeholder="+380671234567"
            aria-invalid={Boolean(errors?.phone)}
            aria-describedby={errors?.phone ? "phone-error" : undefined}
            {...register("shippingAddress.phone")}
          />
        </FormField>

        <FormField id="postalCode" label="Поштовий індекс" error={errors?.postalCode?.message}>
          <Input
            id="postalCode"
            inputMode="numeric"
            autoComplete="postal-code"
            placeholder="01001"
            aria-invalid={Boolean(errors?.postalCode)}
            aria-describedby={errors?.postalCode ? "postalCode-error" : undefined}
            {...register("shippingAddress.postalCode")}
          />
        </FormField>
      </div>

      <FormField id="city" label="Місто" error={errors?.city?.message}>
        <Input
          id="city"
          autoComplete="address-level2"
          placeholder="Київ"
          aria-invalid={Boolean(errors?.city)}
          aria-describedby={errors?.city ? "city-error" : undefined}
          {...register("shippingAddress.city")}
        />
      </FormField>

      <FormField
        id="streetAddress"
        label="Вулиця, будинок, квартира або відділення"
        error={errors?.streetAddress?.message}
      >
        <Input
          id="streetAddress"
          autoComplete="street-address"
          placeholder="вул. Хрещатик, 22, кв. 5"
          aria-invalid={Boolean(errors?.streetAddress)}
          aria-describedby={errors?.streetAddress ? "streetAddress-error" : undefined}
          {...register("shippingAddress.streetAddress")}
        />
      </FormField>
    </fieldset>
  );
}
