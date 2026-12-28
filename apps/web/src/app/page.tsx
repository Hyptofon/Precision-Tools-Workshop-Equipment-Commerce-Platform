import { HeroSection } from "@/features/home/components/HeroSection";
import { HighlightsGrid } from "@/features/home/components/HighlightsGrid";
import { HOME_HIGHLIGHTS } from "@/features/home/constants";

export default function HomePage() {
  return (
    <div className="torq-grid-bg border-b border-slate-200/70">
      <section className="mx-auto max-w-6xl px-4 py-16 sm:py-24">
        <HeroSection />
        <HighlightsGrid items={HOME_HIGHLIGHTS} />
      </section>
    </div>
  );
}
