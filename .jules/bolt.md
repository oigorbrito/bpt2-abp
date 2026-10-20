## 2025-05-18 - Cache Intl.NumberFormat instances for hot rendering paths
**Learning:** Instantiating `new Intl.NumberFormat()` inside price or number formatting functions called during listing rendering incurs severe V8/ICU initialization overhead (~824ms per 10k calls uncached vs ~9.8ms cached, over 80x speedup).
**Action:** Use module-scoped cached `Intl.NumberFormat` instances in helper libraries (`public-listings.ts`) instead of instantiating `new Intl.NumberFormat` per call or per render.
