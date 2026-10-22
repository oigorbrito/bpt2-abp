# Bolt's Journal - Critical Learnings

## 2026-03-29 - Module-Scoped Intl Formatter Caching in Next.js/SSR
**Learning:** Instantiating `new Intl.NumberFormat()` inside UI rendering functions or export helpers causes a ~16.7x slowdown per format call due to repeated V8/Intl spec initialization overhead. Creating module-scoped `Intl.NumberFormat` instances in helper modules (`public-web/lib/public-listings.ts`) drastically reduces execution overhead (~1.04s down to 62ms for 10k ops) and eliminates garbage collection churn during list rendering.
**Action:** Always cache `Intl.NumberFormat` instances at module scope rather than constructing them on-demand inside formatting functions or JSX renders.
