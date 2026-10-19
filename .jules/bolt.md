## 2025-05-18 - Module-Scoped Intl.NumberFormat Caching

**Learning:** Instantiating `new Intl.NumberFormat(...)` on every function call or render pass in Node/Next.js causes significant execution and object allocation overhead (~100x slower compared to cached instances).

**Action:** Always create module-scoped cached `Intl.NumberFormat` instances in shared utility files when formatting numbers or currency across renders.
