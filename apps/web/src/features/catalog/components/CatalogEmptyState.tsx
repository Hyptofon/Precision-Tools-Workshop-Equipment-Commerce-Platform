import Link from "next/link";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";

export function CatalogEmptyState() {
  return (
    <Card className="p-10 text-center">
      <h2 className="text-lg font-semibold text-[var(--color-text)]">
        Товари за вашим запитом не знайдено
      </h2>
      <p className="mt-2 text-sm text-[var(--color-text-secondary)]">
        Спробуйте змінити пошуковий рядок або скинути частину фільтрів.
      </p>
      <Button asChild className="mt-5">
        <Link href="/catalog">Показати всі товари</Link>
      </Button>
    </Card>
  );
}
