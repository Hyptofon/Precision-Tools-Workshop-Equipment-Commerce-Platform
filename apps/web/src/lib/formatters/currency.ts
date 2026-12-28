const uahFormatter = new Intl.NumberFormat("uk-UA", {
  style: "currency",
  currency: "UAH",
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

/** Formats a numeric price in Ukrainian hryvnia with fixed 2-decimal precision. */
export function formatPriceUah(amount: number): string {
  return uahFormatter.format(amount);
}
