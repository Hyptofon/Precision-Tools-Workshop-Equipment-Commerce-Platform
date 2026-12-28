import { describe, expect, it } from "vitest";
import {
  buildCatalogQueryString,
  parseCatalogSearchParams,
} from "@/features/catalog/queryParams";

describe("catalog queryParams", () => {
  it("normalizes raw search params and ignores invalid sort/negative prices", () => {
    const parsed = parseCatalogSearchParams({
      q: "  makita  ",
      categorySlug: ["drills", " "],
      minPrice: "-10",
      maxPrice: "5000",
      inStockOnly: "true",
      sort: "unknown_sort",
      page: "0",
    });

    expect(parsed.q).toBe("makita");
    expect(parsed.categorySlug).toEqual(["drills"]);
    expect(parsed.minPrice).toBeUndefined();
    expect(parsed.maxPrice).toBe(5000);
    expect(parsed.inStockOnly).toBe(true);
    expect(parsed.sort).toBeUndefined();
    expect(parsed.page).toBe(1);
  });

  it("builds deterministic query strings", () => {
    const qs = buildCatalogQueryString({
      q: "drill",
      categorySlug: ["drills"],
      brandSlug: ["makita"],
      minPrice: 100,
      maxPrice: 900,
      inStockOnly: true,
      sort: "price_asc",
      page: 2,
      pageSize: 12,
    });

    expect(qs).toBe(
      "q=drill&categorySlug=drills&brandSlug=makita&minPrice=100&maxPrice=900&inStockOnly=true&sort=price_asc&page=2",
    );
  });
});
