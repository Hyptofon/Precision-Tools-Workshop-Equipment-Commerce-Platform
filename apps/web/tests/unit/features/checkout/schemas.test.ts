import { describe, expect, it } from "vitest";
import { checkoutFormSchema } from "@/features/checkout/schemas";

describe("checkoutFormSchema", () => {
  it("accepts valid shipping address and payment method", () => {
    const result = checkoutFormSchema.safeParse({
      shippingAddress: {
        recipientName: "Olena Koval",
        phone: "+380501112233",
        city: "Kyiv",
        streetAddress: "Khreshchatyk St, 1",
        postalCode: "01001",
      },
      paymentMethod: "card",
    });

    expect(result.success).toBe(true);
  });

  it("rejects unsupported payment methods", () => {
    const result = checkoutFormSchema.safeParse({
      shippingAddress: {
        recipientName: "Olena Koval",
        phone: "+380501112233",
        city: "Kyiv",
        streetAddress: "Khreshchatyk St, 1",
        postalCode: "01001",
      },
      paymentMethod: "crypto",
    });

    expect(result.success).toBe(false);
  });
});
