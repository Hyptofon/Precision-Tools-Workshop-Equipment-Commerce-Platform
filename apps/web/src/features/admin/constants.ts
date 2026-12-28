export type AdminTab = "products" | "orders" | "audit";

export const ADMIN_TABS: { id: AdminTab; label: string }[] = [
  { id: "products", label: "Товари" },
  { id: "orders", label: "Замовлення" },
  { id: "audit", label: "Аудит-лог" },
];

export const ORDER_STATUS_LABELS: Record<string, string> = {
  paid: "Оплачено",
  processing: "В обробці",
  shipped: "Відправлено",
  delivered: "Доставлено",
  cancelled: "Скасовано",
};

export const ORDER_STATUS_FILTERS: { value: string; label: string }[] = [
  { value: "", label: "Усі статуси" },
  { value: "paid", label: ORDER_STATUS_LABELS.paid },
  { value: "processing", label: ORDER_STATUS_LABELS.processing },
  { value: "shipped", label: ORDER_STATUS_LABELS.shipped },
  { value: "delivered", label: ORDER_STATUS_LABELS.delivered },
  { value: "cancelled", label: ORDER_STATUS_LABELS.cancelled },
];

/** Mirrors Torq.Domain.Services.OrderStateMachine allowed lifecycle transitions. */
export const ORDER_ALLOWED_TRANSITIONS: Record<string, string[]> = {
  paid: ["processing", "cancelled"],
  processing: ["shipped", "cancelled"],
  shipped: ["delivered"],
  delivered: [],
  cancelled: [],
};
