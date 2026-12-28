import { describe, expect, it } from "vitest";
import { formatPriceUah } from "@/lib/formatters/currency";

describe("formatPriceUah", () => {
  it("formats integers with two decimals and UAH symbol", () => {
    const formatted = formatPriceUah(5000);
    expect(formatted).toContain("5");
    expect(formatted).toContain("000");
    expect(formatted).toContain("00");
    expect(formatted).toContain("₴");
  });

  it("formats fractional amounts with fixed precision", () => {
    const formatted = formatPriceUah(149.5);
    expect(formatted).toContain("149,50");
    expect(formatted).toContain("₴");
  });
});
