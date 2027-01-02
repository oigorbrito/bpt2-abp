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
 * Validates that a string is a safe relative local URL to prevent open redirect vulnerabilities.
 */
export function isSafeLocalUrl(url: string | null | undefined): url is string {
  if (!url || typeof url !== "string") {
    return false;
  }
  // Disallow protocol-relative slashes and backslashes (e.g. //evil.com, /\evil.com)
  if (!url.startsWith("/") || url.startsWith("//") || url.startsWith("/\\")) {
    return false;
  }
  try {
    const parsed = new URL(url, "http://127.0.0.1");
    return parsed.origin === "http://127.0.0.1" && parsed.pathname.startsWith("/");
  } catch {
    return false;
  }
}

/**
 * Returns `url` if it is a safe local URL, otherwise returns `fallback`.
 */
export function safeLocalUrl(url: string | null | undefined, fallback: string): string {
  return isSafeLocalUrl(url) ? url : fallback;
}
