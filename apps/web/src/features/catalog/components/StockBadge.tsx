import { AlertTriangle, CheckCircle2, XCircle } from "lucide-react";
import { Badge } from "@/components/ui/badge";

interface StockBadgeProps {
  inStock: boolean;
  quantity: number;
}

export function StockBadge({ inStock, quantity }: StockBadgeProps) {
  if (!inStock || quantity <= 0) {
    return (
      <Badge variant="danger">
        <XCircle aria-hidden="true" className="h-3.5 w-3.5" />
        <span>Немає в наявності</span>
      </Badge>
    );
  }

  if (quantity === 1) {
    return (
      <Badge variant="warning">
        <AlertTriangle aria-hidden="true" className="h-3.5 w-3.5" />
        <span>Залишилась 1 шт.</span>
      </Badge>
    );
  }

  return (
    <Badge variant="success">
      <CheckCircle2 aria-hidden="true" className="h-3.5 w-3.5" />
      <span>
        В наявності (<span className="tabular-nums">{quantity}</span>)
      </span>
    </Badge>
  );
}
