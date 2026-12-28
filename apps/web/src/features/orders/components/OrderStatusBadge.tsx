import { Badge } from "@/components/ui/badge";

interface StatusMeta {
  label: string;
  variant: "default" | "success" | "warning" | "danger" | "accent";
}

const STATUS_MAP: Record<string, StatusMeta> = {
  paid: { label: "Оплачено", variant: "success" },
  processing: { label: "В обробці", variant: "accent" },
  shipped: { label: "Відправлено", variant: "warning" },
  delivered: { label: "Доставлено", variant: "success" },
  cancelled: { label: "Скасовано", variant: "danger" },
};

export interface OrderStatusBadgeProps {
  status: string;
}

/** Renders a localized order status badge using semantic color paired with text. */
export function OrderStatusBadge({ status }: OrderStatusBadgeProps) {
  const meta = STATUS_MAP[status.toLowerCase()] ?? { label: status, variant: "default" };
  return <Badge variant={meta.variant}>{meta.label}</Badge>;
}
