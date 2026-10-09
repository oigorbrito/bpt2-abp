const LOCAL_FALLBACK = "http://127.0.0.1:3000";

export function publicSiteUrl(): URL {
  const configured = process.env.BPT_PUBLIC_BASE_URL?.trim();

  if (!configured) {
    if (process.env.NODE_ENV === "production" && process.env.CI !== "true") {
      throw new Error("BPT_PUBLIC_BASE_URL is required in production.");
    }

    return new URL(LOCAL_FALLBACK);
  }

  const url = new URL(configured);
  if (url.protocol !== "http:" && url.protocol !== "https:") {
    throw new Error("BPT_PUBLIC_BASE_URL must use http or https.");
  }

  url.pathname = "/";
  url.search = "";
  url.hash = "";
  return url;
}

export function publicUrl(path: string): string {
  return new URL(path.replace(/^\/+/, ""), publicSiteUrl()).toString();
}

/**
 * Validates that a string is a relative local path on the current site,
 * preventing open redirects caused by protocol-relative URLs (`//evil.com`)
 * or backslash bypasses (`/\evil.com`, `/\\evil.com`).
 */
export function isSafeLocalUrl(url: unknown): boolean {
  if (typeof url !== "string" || !url.startsWith("/")) {
    return false;
  }

  if (url.startsWith("//") || url.startsWith("/\\")) {
    return false;
  }

  try {
    const parsed = new URL(url, "http://localhost");
    return parsed.origin === "http://localhost";
  } catch {
    return false;
  }
}

/**
 * Returns `url` if it is a safe local path, otherwise returns `fallback`.
 */
export function safeLocalUrl(url: unknown, fallback: string): string {
  return isSafeLocalUrl(url) ? (url as string) : fallback;
}
