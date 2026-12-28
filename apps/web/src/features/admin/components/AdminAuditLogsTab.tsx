"use client";

import { RefreshCw } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { formatDateTimeUk } from "@/lib/formatters/date";
import { useAdminAuditLogs } from "../hooks/useAdminAuditLogs";
import { AdminFeedbackBanner } from "./AdminFeedbackBanner";
import { AdminPaginationControls } from "./AdminPaginationControls";

export interface AdminAuditLogsTabProps {
  accessToken: string;
}

export function AdminAuditLogsTab({ accessToken }: AdminAuditLogsTabProps) {
  const { data, page, setPage, isLoading, error, reload } = useAdminAuditLogs(accessToken);

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-2">
        <p className="text-sm text-[var(--color-text-secondary)]">
          Незмінюваний журнал адміністративних дій (newest-first).
        </p>
        <Button type="button" variant="outline" size="sm" onClick={() => void reload()}>
          <RefreshCw aria-hidden="true" className="h-3.5 w-3.5" />
          Оновити
        </Button>
      </div>

      <AdminFeedbackBanner error={error} notice={null} />

      <Card className="overflow-x-auto">
        {isLoading ? (
          <p className="p-6 text-sm text-[var(--color-text-secondary)]">Завантаження аудит-логу…</p>
        ) : !data || data.items.length === 0 ? (
          <p className="p-6 text-sm text-[var(--color-text-secondary)]">Записів ще немає.</p>
        ) : (
          <table className="w-full min-w-[720px] text-start text-sm">
            <thead className="border-b border-slate-200 bg-slate-50 text-xs uppercase text-[var(--color-text-secondary)]">
              <tr>
                <th className="px-4 py-3 font-semibold">Час</th>
                <th className="px-4 py-3 font-semibold">Подія</th>
                <th className="px-4 py-3 font-semibold">Сутність</th>
                <th className="px-4 py-3 font-semibold">Trace ID</th>
                <th className="px-4 py-3 font-semibold">Diff</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {data.items.map((ev) => (
                <tr key={ev.id} className="align-top hover:bg-slate-50/70">
                  <td className="px-4 py-3 whitespace-nowrap text-xs tabular-nums text-[var(--color-text-secondary)]">
                    {formatDateTimeUk(ev.createdAt)}
                  </td>
                  <td className="px-4 py-3">
                    <Badge variant="default" className="font-mono text-[11px]">
                      {ev.action}
                    </Badge>
                  </td>
                  <td className="px-4 py-3 font-mono text-xs text-slate-700">
                    {ev.entityType}
                    <div className="truncate max-w-44 text-[11px] text-[var(--color-text-secondary)]">
                      {ev.entityId}
                    </div>
                  </td>
                  <td className="px-4 py-3 font-mono text-[11px] text-[var(--color-text-secondary)]">
                    {ev.traceId}
                  </td>
                  <td className="px-4 py-3">
                    <details className="text-xs">
                      <summary className="cursor-pointer font-medium text-[var(--color-accent)]">
                        JSON
                      </summary>
                      <pre className="mt-1 max-w-xs overflow-x-auto rounded bg-slate-900 p-2 text-[11px] text-slate-100">
                        {ev.diffJson}
                      </pre>
                    </details>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </Card>

      {data && (
        <AdminPaginationControls page={page} totalPages={data.totalPages} onPageChange={setPage} />
      )}
    </div>
  );
}
