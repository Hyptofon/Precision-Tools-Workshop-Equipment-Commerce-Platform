import type { Metadata } from "next";
import { CheckoutFormView } from "@/features/checkout/components/CheckoutFormView";

export const metadata: Metadata = {
  title: "Оформлення замовлення — TORQ",
  robots: { index: false, follow: false },
};

export default function CheckoutPage() {
  return <CheckoutFormView />;
}
