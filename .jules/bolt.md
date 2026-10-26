## 2025-02-23 - Cache Intl.NumberFormat Instances in Frontend
**Learning:** Instantiating `Intl.NumberFormat` on every function call or component render (e.g., in `formatPrice` or listing card rendering) introduces noticeable execution overhead in JS/TS environments. Reusing module-scoped static instances is stateless and significantly faster.
**Action:** Always module-scope `Intl.NumberFormat` or `Intl.DateTimeFormat` instances in frontend helper modules rather than instantiating them inline inside formatters or render loops.
