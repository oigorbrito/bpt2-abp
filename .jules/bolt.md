## 2026-10-23 - Module-Scoped Intl.NumberFormat Caching
**Learning:** Instantiating `new Intl.NumberFormat()` inside utility functions called during list/grid rendering causes significant object allocation and C++ initialization overhead (~16x slowdown compared to cached instance).
**Action:** Always reuse module-scoped cached `Intl.NumberFormat` instances for currency and number formatting in shared web utilities.
