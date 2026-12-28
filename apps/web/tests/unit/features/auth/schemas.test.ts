import { describe, expect, it } from "vitest";
import { loginFormSchema, registerFormSchema } from "@/features/auth/schemas";

describe("auth form schemas", () => {
  it("accepts valid register payload", () => {
    const result = registerFormSchema.safeParse({
      fullName: "Iryna Melnyk",
      email: "iryna@torq.dev",
      password: "StrongPassword1!",
    });
    expect(result.success).toBe(true);
  });

  it("rejects email without TLD and weak password on register", () => {
    const result = registerFormSchema.safeParse({
      fullName: "A",
      email: "user@localhost",
      password: "weak",
    });
    expect(result.success).toBe(false);
    if (!result.success) {
      const fields = result.error.issues.map((i) => i.path[0]);
      expect(fields).toContain("fullName");
      expect(fields).toContain("email");
      expect(fields).toContain("password");
    }
  });

  it("requires non-empty password on login", () => {
    expect(loginFormSchema.safeParse({ email: "qa@torq.dev", password: "" }).success).toBe(false);
    expect(loginFormSchema.safeParse({ email: "qa@torq.dev", password: "x" }).success).toBe(true);
  });
});
