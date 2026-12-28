# Accessibility Checklist (WCAG 2.2 AA)

- [ ] Automated `@axe-core/playwright` (`wcag2a`, `wcag2aa`, `wcag21aa`, `wcag22aa`) reports `0` `critical` / `serious` violations on `/`, `/catalog`, `/products/[slug]`, `/login`, `/register`
- [ ] Skip-to-content link works via first `Tab` press and moves focus to `<main>`
- [ ] Login and Register forms operate completely via `Tab` / `Shift+Tab` / `Enter`
- [ ] Every input has a visible `<label for>` and errors connect via `aria-describedby` + `role="alert"`
- [ ] Live password checklist on `/register` announces updates (`aria-live="polite"`)
- [ ] Visible `focus-visible` indicator on all interactive controls
- [ ] Color contrast >= 4.5:1 for normal text and >= 3:1 for large text/UI components
- [ ] Product images have meaningful non-empty `alt` text; icons-only controls have `aria-label`
- [ ] Mobile `390×844` has zero horizontal overflow and touch targets >= `24×24px`
