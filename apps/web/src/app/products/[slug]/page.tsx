import type { Metadata } from "next";
import { notFound } from "next/navigation";
import { fetchProductBySlug } from "@/features/catalog/api";
import { CatalogErrorBanner } from "@/features/catalog/components/CatalogErrorBanner";
import { ProductDetailView } from "@/features/catalog/components/ProductDetailView";
import {
  buildProductDescription,
  buildProductJsonLd,
  buildProductTitle,
} from "@/features/catalog/seo";

export const dynamic = "force-dynamic";

interface ProductPageProps {
  params: Promise<{ slug: string }>;
}

export async function generateMetadata({ params }: ProductPageProps): Promise<Metadata> {
  const { slug } = await params;
  const result = await fetchProductBySlug(slug);

  if (!result.data) {
    return {
      title: "Товар не знайдено | TORQ",
      description: "Запитаний товар відсутній у каталозі TORQ або тимчасово недоступний.",
    };
  }

  const product = result.data;
  const title = buildProductTitle(product);
  const description = buildProductDescription(product);
  const canonicalPath = `/products/${encodeURIComponent(product.slug)}`;

  return {
    title,
    description,
    alternates: {
      canonical: canonicalPath,
    },
    openGraph: {
      type: "website",
      title,
      description,
      url: canonicalPath,
      images: [
        {
          url: product.imageUrl,
          alt: product.imageAlt,
          width: 640,
          height: 480,
        },
      ],
    },
  };
}

export default async function ProductPage({ params }: ProductPageProps) {
  const { slug } = await params;
  const result = await fetchProductBySlug(slug);

  if (result.status === 404) {
    notFound();
  }

  if (result.error || !result.data) {
    return (
      <section className="mx-auto max-w-4xl px-4 py-12">
        <h1 className="sr-only">Сторінка товару</h1>
        <CatalogErrorBanner message={result.error ?? "Не вдалося завантажити картку товару."} />
      </section>
    );
  }

  const product = result.data;
  const jsonLd = buildProductJsonLd(product);

  return (
    <>
      <script
        type="application/ld+json"
        dangerouslySetInnerHTML={{ __html: JSON.stringify(jsonLd).replace(/</g, "\\u003c") }}
      />
      <ProductDetailView product={product} />
    </>
  );
}
