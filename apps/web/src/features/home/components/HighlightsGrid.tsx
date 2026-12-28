import { Card } from "@/components/ui/card";
import type { HighlightItem } from "../types";

interface HighlightsGridProps {
  items: HighlightItem[];
}

export function HighlightsGrid({ items }: HighlightsGridProps) {
  return (
    <div className="mt-16 grid gap-6 sm:grid-cols-3">
      {items.map(({ icon: Icon, title, description }) => (
        <Card key={title} className="p-6">
          <div className="mb-4 inline-flex h-10 w-10 items-center justify-center rounded-lg bg-orange-50 text-[var(--color-accent)]">
            <Icon aria-hidden="true" className="h-5 w-5" />
          </div>
          <h2 className="text-base font-semibold text-slate-900">{title}</h2>
          <p className="mt-2 text-sm leading-relaxed text-[var(--color-text-secondary)]">
            {description}
          </p>
        </Card>
      ))}
    </div>
  );
}
