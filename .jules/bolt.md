## 2026-10-06 - Next.js Caching for Static Backend Endpoints
**Learning:** Defaulting to `cache: 'no-store'` for static backend API fetches like `getVehicle(id)` is a performance anti-pattern. Instead, Next.js server-side revalidation should be used on endpoints where parameters have bounded cardinality. We must never cache unbounded queries (e.g. search listings) as that poses a DOS risk.
**Action:** Replaced `cache: 'no-store'` with `next: { revalidate: 3600 }` in `public-web/lib/catalog.ts` to leverage built-in Next.js caching.
