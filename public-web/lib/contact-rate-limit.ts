/**
 * Per-buyer limit on the WhatsApp contact route, kept in memory per Next.js instance.
 *
 * The API also limits Lead creation, but it sees every anonymous buyer of the public web as one
 * server-side caller; this limit is the per-buyer one. It is best-effort: each instance keeps its own
 * counters and they reset on restart.
 */

type Window = { startedAt: number; count: number };

const windows = new Map<string, Window>();
const MAX_TRACKED_CLIENTS = 10_000;

export type ContactRateLimit = { permitLimit: number; windowMs: number };

export function contactRateLimitFromEnv(env: NodeJS.ProcessEnv = process.env): ContactRateLimit {
  const permitLimit = Number.parseInt(env.BPT_CONTACT_RATE_LIMIT_PER_MINUTE ?? "", 10);
  return {
    permitLimit: Number.isFinite(permitLimit) && permitLimit > 0 ? permitLimit : 10,
    windowMs: 60_000,
  };
}

/**
 * Client address as seen by the proxy in front of the app: the last X-Forwarded-For entry (the one the
 * proxy appended), so a client cannot pick its own key by sending the header itself. Assumes exactly one
 * proxy hop, as on Railway.
 */
export function clientAddress(headers: Headers): string {
  const forwarded = headers.get("x-forwarded-for");
  if (forwarded) {
    const hops = forwarded.split(",").map((hop) => hop.trim()).filter(Boolean);
    const last = hops.at(-1);
    if (last) return last;
  }

  return headers.get("x-real-ip")?.trim() || "unknown";
}

/** Returns the seconds to wait when the key is over its limit, or null when the request may go on. */
export function takeContactPermit(key: string, limit: ContactRateLimit, now: number = Date.now()): number | null {
  const current = windows.get(key);
  if (!current || now - current.startedAt >= limit.windowMs) {
    if (windows.size >= MAX_TRACKED_CLIENTS) {
      for (const [trackedKey, window] of windows) {
        if (now - window.startedAt >= limit.windowMs) windows.delete(trackedKey);
      }
      if (windows.size >= MAX_TRACKED_CLIENTS) windows.clear();
    }

    windows.set(key, { startedAt: now, count: 1 });
    return null;
  }

  if (current.count >= limit.permitLimit) {
    return Math.max(1, Math.ceil((current.startedAt + limit.windowMs - now) / 1000));
  }

  current.count += 1;
  return null;
}

export function resetContactRateLimitForTests(): void {
  windows.clear();
}
