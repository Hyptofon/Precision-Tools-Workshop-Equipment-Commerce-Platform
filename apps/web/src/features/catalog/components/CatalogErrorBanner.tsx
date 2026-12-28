interface CatalogErrorBannerProps {
  message: string;
}

export function CatalogErrorBanner({ message }: CatalogErrorBannerProps) {
  return (
    <div
      role="alert"
      className="rounded-xl border border-red-200 bg-[var(--color-danger-bg)] p-6 text-sm text-[var(--color-danger)]"
    >
      <p className="font-semibold">Помилка завантаження каталогу</p>
      <p className="mt-1">{message}</p>
    </div>
  );
}
