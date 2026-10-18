## 2026-08-30 - Module-scoped Intl.NumberFormat Caching
**Learning:** Instantiating `Intl.NumberFormat` inside helper functions or JSX components on every call creates significant overhead (~70x slower) due to ICU locale data initialization in V8/Node.
**Action:** Always reuse module-scoped cached `Intl.NumberFormat` instances for currency and number formatting.
