import { describe, expect, it } from "vitest";
import { evaluatePasswordRules } from "@/features/auth/passwordRules";

describe("evaluatePasswordRules", () => {
  it("marks all rules failed for an empty password", () => {
    const statuses = evaluatePasswordRules("");
    expect(statuses.length).toBeGreaterThan(0);
    expect(statuses.every((rule) => !rule.passed)).toBe(true);
  });

  it("marks all rules passed for a strong password", () => {
    const statuses = evaluatePasswordRules("TorqPass1!");
    expect(statuses.every((rule) => rule.passed)).toBe(true);
  });
});
