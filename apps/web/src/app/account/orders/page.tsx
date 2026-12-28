import type { Metadata } from "next";
import { OrdersListView } from "@/features/orders/components/OrdersListView";

export const metadata: Metadata = {
  title: "Мої замовлення",
  robots: { index: false, follow: false },
};

export default function OrdersPage() {
  return (
    <section className="mx-auto max-w-5xl px-4 py-10 sm:px-6">
      <OrdersListView />
    </section>
  );
}
