import { AlertCircle, CheckCircle2 } from "lucide-react";

export interface AdminFeedbackBannerProps {
  error: string | null;
  notice: string | null;
}

/** Displays accessible error or status feedback for admin mutations. */
export function AdminFeedbackBanner({ error, notice }: AdminFeedbackBannerProps) {
  return (
    <>
      {error && (
        <div
          role="alert"
          className="flex items-start gap-2 rounded-lg border border-red-200 bg-[var(--color-danger-bg)] px-4 py-3 text-sm text-[var(--color-danger)]"
        >
          <AlertCircle aria-hidden="true" className="mt-0.5 h-4 w-4 shrink-0" />
          <span>{error}</span>
        </div>
      )}
      {notice && (
        <div
          role="status"
          className="flex items-start gap-2 rounded-lg border border-emerald-200 bg-[var(--color-success-bg)] px-4 py-3 text-sm text-[var(--color-success)]"
        >
          <CheckCircle2 aria-hidden="true" className="mt-0.5 h-4 w-4 shrink-0" />
          <span>{notice}</span>
        </div>
      )}
    </>
  );
}
