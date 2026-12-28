import { Button } from "@/components/ui/button";

export interface AdminPaginationControlsProps {
  page: number;
  totalPages: number;
  onPageChange: (nextPage: number) => void;
}

/** Reusable pager controls for paginated admin tables. */
export function AdminPaginationControls({
  page,
  totalPages,
  onPageChange,
}: AdminPaginationControlsProps) {
  if (totalPages <= 1) return null;
  return (
    <div className="flex items-center justify-end gap-2 text-sm">
      <Button variant="outline" size="sm" disabled={page <= 1} onClick={() => onPageChange(page - 1)}>
        Назад
      </Button>
      <span className="tabular-nums text-[var(--color-text-secondary)]">
        {page} / {totalPages}
      </span>
      <Button
        variant="outline"
        size="sm"
        disabled={page >= totalPages}
        onClick={() => onPageChange(page + 1)}
      >
        Далі
      </Button>
    </div>
  );
}
