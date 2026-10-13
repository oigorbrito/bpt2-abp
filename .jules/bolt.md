## 2026-03-31 - Cache Intl.NumberFormat instances in module scope

**Learning:** Instantiating `new Intl.NumberFormat()` inside hot render paths or list item formatters (e.g., price and mileage formatting in vehicle listing cards) creates significant CPU and GC allocation overhead because V8 constructs internal ICU formatters on every invocation.

**Action:** Always create module-scoped `Intl.NumberFormat` instances in utility modules (like `public-listings.ts`) and reuse them across format functions instead of instantiating `Intl` inside render functions or loops.
