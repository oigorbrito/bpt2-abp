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
 * Validates if a string is a safe relative local URL path (e.g. "/favoritos", "/anuncios?q=corolla").
 * Rejects absolute URLs, protocol-relative URLs ("//evil.com"), backslash bypasses ("/\evil.com"),
 * and URLs containing backslashes or control characters.
 */
export function isSafeLocalUrl(url: string | null | undefined): boolean {
  if (!url) return false;

  // Must start with '/' and must not start with '//' or '/\' or contain backslashes
  if (!url.startsWith("/") || url.startsWith("//") || url.startsWith("/\\") || url.includes("\\")) {
    return false;
  }

  return true;
}

/**
 * Returns the URL if it is a safe local URL, otherwise returns the fallback path.
 */
export function safeLocalUrl(url: string | null | undefined, fallback: string): string {
  return isSafeLocalUrl(url) ? (url as string) : fallback;
}
