"use client";

import { useState } from "react";
import { ClipboardList, Package, ScrollText } from "lucide-react";
import { Button } from "@/components/ui/button";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { ADMIN_TABS, type AdminTab } from "../constants";
import { AdminAuditLogsTab } from "./AdminAuditLogsTab";
import { AdminGuard } from "./AdminGuard";
import { AdminOrdersTab } from "./AdminOrdersTab";
import { AdminProductsTab } from "./AdminProductsTab";

const TAB_ICONS: Record<AdminTab, React.ComponentType<{ className?: string; "aria-hidden"?: boolean }>> = {
  products: Package,
  orders: ClipboardList,
  audit: ScrollText,
};

export function AdminDashboardView() {
  const { user, accessToken, isHydrating } = useAuth();
  const [activeTab, setActiveTab] = useState<AdminTab>("products");
  const isAdmin = user?.role === "admin";

  return (
    <AdminGuard isHydrating={isHydrating} isSignedIn={Boolean(user)} isAdmin={isAdmin}>
      <div className="space-y-6">
        <div role="tablist" aria-label="Розділи адмін-панелі" className="flex flex-wrap gap-2 border-b border-slate-200 pb-3">
          {ADMIN_TABS.map((tab) => {
            const Icon = TAB_ICONS[tab.id];
            const selected = activeTab === tab.id;
            return (
              <Button
                key={tab.id}
                type="button"
                role="tab"
                aria-selected={selected}
                variant={selected ? "secondary" : "outline"}
                size="sm"
                onClick={() => setActiveTab(tab.id)}
              >
                <Icon aria-hidden={true} className="h-4 w-4" />
                {tab.label}
              </Button>
            );
          })}
        </div>

        {accessToken && activeTab === "products" && <AdminProductsTab accessToken={accessToken} />}
        {accessToken && activeTab === "orders" && <AdminOrdersTab accessToken={accessToken} />}
        {accessToken && activeTab === "audit" && <AdminAuditLogsTab accessToken={accessToken} />}
      </div>
    </AdminGuard>
  );
}
