## 2025-05-18 - Module-level Intl.NumberFormat Caching
**Learning:** Instantiating `new Intl.NumberFormat()` inside frequently called helper functions or render components incurs severe ICU initialization and heap allocation overhead in V8.
**Action:** Always reuse module-level `Intl.NumberFormat` instances for currency and number formatting in utility modules like `public-web/lib/public-listings.ts`.
