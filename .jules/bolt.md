# Bolt's Journal

## 2026-10-10 - Cached Intl.NumberFormat instances in public-web

**Learning:** `new Intl.NumberFormat(...)` in JavaScript/V8 carries significant constructor overhead due to locale parsing and ICU initialization (~0.085ms per call vs ~0.0009ms for cached instance formatting, an ~88x performance difference). Instantiating formatters inside helper functions called during component list rendering (such as price formatting on listing cards) causes unnecessary allocation and garbage collection.
**Action:** Always use module-scoped cached `Intl.NumberFormat` instances for currency and number formatting in `public-web/lib/public-listings.ts` and related UI utilities.
