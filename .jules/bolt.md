## 2026-03-31 - Cache Intl.NumberFormat instances in public-web

**Learning:** Re-instantiating `new Intl.NumberFormat()` inside render loops or helper functions (like `formatPrice` or mileage formatters) incurs severe CPU and GC overhead (~50x slower than `.format()` on a cached instance) due to locale data initialization and ICU options parsing on every call.
**Action:** Always maintain module-scoped cached `Intl.NumberFormat` instances for currency and number formatting in `public-web/lib/public-listings.ts` and import those shared helpers across frontend components instead of creating inline formatters inside React components or helper functions.
