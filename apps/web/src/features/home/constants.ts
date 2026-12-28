import { Database, FileCheck2, Gauge } from "lucide-react";
import type { HighlightItem } from "./types";

export const HOME_HIGHLIGHTS: HighlightItem[] = [
  {
    icon: Database,
    title: "Точні залишки",
    description:
      "Списання товарів виконується атомарно в PostgreSQL — без overselling навіть під паралельним навантаженням.",
  },
  {
    icon: Gauge,
    title: "Швидкий каталог",
    description:
      "Серверний рендеринг Next.js у парі з Redis Cache-Aside та версіонованим простором імен.",
  },
  {
    icon: FileCheck2,
    title: "Надійний чекаут",
    description:
      "Захист від повторних списань через Idempotency-Key та миттєвий PDF-інвойс після оплати.",
  },
];
