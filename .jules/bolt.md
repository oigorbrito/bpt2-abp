## 2026-03-30 - Cache Intl.NumberFormat instances in public-web

**Learning:** `new Intl.NumberFormat()` constructor calls in V8 carry significant instantiation overhead (locale resolution, ICU options parsing). Re-instantiating `Intl.NumberFormat` on every `formatPrice` or number format call during feed and page renders causes garbage collection pressure and CPU slowdowns.
**Action:** Always use module-scoped cached `Intl.NumberFormat` instances for currency and number formatting in Next.js public-web utility functions.
