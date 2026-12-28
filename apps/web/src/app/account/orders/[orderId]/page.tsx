import type { Metadata } from "next";
import { OrderDetailView } from "@/features/orders/components/OrderDetailView";

export const metadata: Metadata = {
  title: "Деталі замовлення",
  robots: { index: false, follow: false },
};

export default async function OrderDetailPage({
  params,
}: {
  params: Promise<{ orderId: string }>;
}) {
  const { orderId } = await params;

  return (
    <section className="mx-auto max-w-5xl px-4 py-10 sm:px-6">
      <OrderDetailView orderId={orderId} />
    </section>
  );
}
