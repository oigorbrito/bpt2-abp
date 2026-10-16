# Bolt's Journal

## 2026-10-04 - `Intl.NumberFormat` Instantiation Overhead in Hot Render Paths
**Learning:** Instantiating `new Intl.NumberFormat()` inside utility functions or render methods incurs severe CPU overhead due to locale resolution and ICU table lookups (~10–30μs per call vs ~0.2μs with a cached instance).
**Action:** Always declare module-scoped static `Intl.NumberFormat` instances in frontend utility files instead of creating them per format call or render loop.
