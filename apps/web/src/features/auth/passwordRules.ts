import { PASSWORD_RULES } from "./constants";
import type { PasswordRuleStatus } from "./types";

/** Evaluates password complexity rules live to guide users before form submission. */
export function evaluatePasswordRules(password: string): PasswordRuleStatus[] {
  return PASSWORD_RULES.map((rule) => ({
    id: rule.id,
    label: rule.label,
    passed: rule.test(password),
  }));
}
