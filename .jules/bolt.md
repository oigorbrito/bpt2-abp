## 2024-10-08 - Next.js Fetch Caching
**Learning:** Defaulting to `cache: 'no-store'` for static backend API fetches is a performance anti-pattern. However, we must only cache individual item endpoints where parameters have bounded cardinality. Caching unbounded list queries is a DOS risk. Custom in-memory Map caching is also an anti-pattern as it bypasses Next.js revalidation and causes memory leaks.
**Action:** Replaced `cache: 'no-store'` with `next: { revalidate: 3600 }` for the bounded `getVehicle(id)` endpoint.
