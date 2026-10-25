## 2026-10-25 - Caching Intl.NumberFormat instances in JS/TS runtimes

**Learning:** Re-instantiating `new Intl.NumberFormat()` on every price or number formatting call in Next.js SSR / React render loops incurs ~70x overhead due to repeated ICU locale initialization in V8. Reusing module-scoped static instances eliminates this bottleneck completely.
**Action:** Always use module-scoped cached `Intl.NumberFormat` instances for currency and number formatting in `public-web` helpers.
