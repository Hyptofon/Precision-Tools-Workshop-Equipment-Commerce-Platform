import { describe, expect, it } from "vitest";
import { getSafeRedirectPath } from "@/features/auth/safeRedirect";

describe("getSafeRedirectPath", () => {
  it("allows internal relative paths", () => {
    expect(getSafeRedirectPath("/catalog")).toBe("/catalog");
    expect(getSafeRedirectPath("/account/orders?page=2")).toBe("/account/orders?page=2");
  });

  it("blocks open-redirect and empty values", () => {
    expect(getSafeRedirectPath(null)).toBe("/");
    expect(getSafeRedirectPath(undefined)).toBe("/");
    expect(getSafeRedirectPath("")).toBe("/");
    expect(getSafeRedirectPath("https://evil.example")).toBe("/");
    expect(getSafeRedirectPath("//evil.example")).toBe("/");
  });
});
