## 2026-10-07 - Next.js App Router API Fetch Caching Anti-Pattern
**Learning:** Defaulting to `cache: 'no-store'` for static backend API fetches is a performance anti-pattern. Custom in-memory `Map` caching bypasses built-in revalidation logic and causes memory leaks. Caching list/search endpoints with unbounded query combinations (skip, take, query) introduces a DOS risk.
**Action:** Exclusively rely on Next.js server-side cache/revalidation (`next: { revalidate: [seconds] }`) and only apply this to individual item endpoints with bounded cardinality parameters (e.g., `getVehicle(id)`).
