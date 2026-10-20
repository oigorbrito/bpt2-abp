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

export function isSafeLocalUrl(url: unknown): url is string {
  if (typeof url !== "string" || !url.startsWith("/") || url.startsWith("//") || url.includes("\\")) {
    return false;
  }

  if (/[\x00-\x1F\x7F-\x9F\s]/.test(url)) {
    return false;
  }

  try {
    const parsed = new URL(url, "http://127.0.0.1");
    return parsed.origin === "http://127.0.0.1" && parsed.pathname.startsWith("/");
  } catch {
    return false;
  }
}

export function safeLocalUrl(url: unknown, fallback = "/"): string {
  return isSafeLocalUrl(url) ? url : fallback;
}
