import { Check, Circle } from "lucide-react";
import type { PasswordRuleStatus } from "../types";

export interface PasswordRulesChecklistProps {
  id: string;
  rules: PasswordRuleStatus[];
}

export function PasswordRulesChecklist({ id, rules }: PasswordRulesChecklistProps) {
  return (
    <ul
      id={id}
      aria-live="polite"
      className="space-y-1.5 rounded-lg border border-slate-200 bg-slate-50 p-3 text-xs"
    >
      {rules.map((rule) => (
        <li
          key={rule.id}
          className={`flex items-center gap-2 ${
            rule.passed ? "font-medium text-emerald-700" : "text-slate-600"
          }`}
        >
          {rule.passed ? (
            <Check aria-hidden="true" className="h-3.5 w-3.5 shrink-0 text-emerald-600" />
          ) : (
            <Circle aria-hidden="true" className="h-3.5 w-3.5 shrink-0 text-slate-400" />
          )}
          <span>{rule.label}</span>
        </li>
      ))}
    </ul>
  );
}
