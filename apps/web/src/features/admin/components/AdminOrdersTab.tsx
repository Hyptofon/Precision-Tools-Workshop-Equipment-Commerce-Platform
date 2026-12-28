"use client";

import { RefreshCw } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { OrderStatusBadge } from "@/features/orders/components/OrderStatusBadge";
import { formatPriceUah } from "@/lib/formatters/currency";
import { formatDateTimeUk } from "@/lib/formatters/date";
import { ORDER_ALLOWED_TRANSITIONS, ORDER_STATUS_FILTERS, ORDER_STATUS_LABELS } from "../constants";
import { useAdminOrders } from "../hooks/useAdminOrders";
import { AdminFeedbackBanner } from "./AdminFeedbackBanner";
import { AdminPaginationControls } from "./AdminPaginationControls";

export interface AdminOrdersTabProps {
  accessToken: string;
}

export function AdminOrdersTab({ accessToken }: AdminOrdersTabProps) {
  const {
    data, statusFilter, changeFilter, page, setPage,
    isLoading, updatingId, error, notice, reload, transitionStatus,
  } = useAdminOrders(accessToken);

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <label className="flex items-center gap-2 text-sm text-slate-800">
          <span>Фільтр статусу:</span>
          <select
            value={statusFilter}
            onChange={(e) => changeFilter(e.target.value)}
            className="min-h-9 rounded-lg border border-slate-300 bg-white px-2.5 text-sm"
          >
            {ORDER_STATUS_FILTERS.map((opt) => (
              <option key={opt.value} value={opt.value}>
                {opt.label}
              </option>
            ))}
          </select>
        </label>
        <Button type="button" variant="outline" size="sm" onClick={() => void reload()}>
          <RefreshCw aria-hidden="true" className="h-3.5 w-3.5" />
          Оновити
        </Button>
      </div>

      <AdminFeedbackBanner error={error} notice={notice} />

      <Card className="overflow-x-auto">
        {isLoading ? (
          <p className="p-6 text-sm text-[var(--color-text-secondary)]">Завантаження замовлень…</p>
        ) : !data || data.items.length === 0 ? (
          <p className="p-6 text-sm text-[var(--color-text-secondary)]">Замовлень не знайдено.</p>
        ) : (
          <table className="w-full min-w-[760px] text-start text-sm">
            <thead className="border-b border-slate-200 bg-slate-50 text-xs uppercase text-[var(--color-text-secondary)]">
              <tr>
                <th className="px-4 py-3 font-semibold">Номер</th>
                <th className="px-4 py-3 font-semibold">Клієнт</th>
                <th className="px-4 py-3 font-semibold">Дата</th>
                <th className="px-4 py-3 font-semibold">Сума</th>
                <th className="px-4 py-3 font-semibold">Статус</th>
                <th className="px-4 py-3 text-end font-semibold">Перехід</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {data.items.map((order) => {
                const nextStatuses = ORDER_ALLOWED_TRANSITIONS[order.status.toLowerCase()] ?? [];
                return (
                  <tr key={order.id} className="hover:bg-slate-50/70">
                    <td className="px-4 py-3 font-mono text-xs font-semibold tabular-nums">
                      {order.orderNumber}
                    </td>
                    <td className="px-4 py-3 text-slate-700">{order.customerEmail}</td>
                    <td className="px-4 py-3 tabular-nums text-[var(--color-text-secondary)]">
                      {formatDateTimeUk(order.createdAt)}
                    </td>
                    <td className="px-4 py-3 tabular-nums font-medium">
                      {formatPriceUah(order.totalAmount)}
                    </td>
                    <td className="px-4 py-3">
                      <OrderStatusBadge status={order.status} />
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex justify-end gap-1.5">
                        {nextStatuses.length === 0 ? (
                          <span className="text-xs text-[var(--color-text-secondary)]">Фінальний</span>
                        ) : (
                          nextStatuses.map((target) => (
                            <Button
                              key={target}
                              type="button"
                              size="sm"
                              variant={target === "cancelled" ? "outline" : "default"}
                              disabled={updatingId === order.id}
                              onClick={() => void transitionStatus(order.id, target)}
                            >
                              {ORDER_STATUS_LABELS[target] ?? target}
                            </Button>
                          ))
                        )}
                      </div>
                    </td>
                  </tr>
                );
              })}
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
