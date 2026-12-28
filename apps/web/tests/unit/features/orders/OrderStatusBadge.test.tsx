import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { OrderStatusBadge } from "@/features/orders/components/OrderStatusBadge";

describe("OrderStatusBadge", () => {
  it("renders localized Ukrainian labels for known statuses", () => {
    render(<OrderStatusBadge status="paid" />);
    expect(screen.getByText("Оплачено")).toBeInTheDocument();
  });

  it("falls back to raw status for unknown values", () => {
    render(<OrderStatusBadge status="custom_state" />);
    expect(screen.getByText("custom_state")).toBeInTheDocument();
  });
});
