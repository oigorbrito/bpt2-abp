function trimTrailingSlash(value: string): string {
  return value.replace(/\/+$/, "");
}

function serverApiBaseUrl(): string {
  const value = process.env.BPT_API_BASE_URL ?? process.env.NEXT_PUBLIC_BPT_API_BASE_URL;
  if (!value) {
    throw new Error("BPT_API_BASE_URL or NEXT_PUBLIC_BPT_API_BASE_URL is required at runtime.");
  }

  return trimTrailingSlash(value);
}

export type RecordedLead = {
  id: string;
  whatsAppNumber: string | null;
  deduplicated: boolean;
};

export class LeadRequestError extends Error {
  constructor(
    readonly status: number,
    readonly retryAfter: string | null,
  ) {
    super(`Lead create failed with HTTP ${status}.`);
  }
}

/**
 * Records the contact and returns the Seller's WhatsApp number, which the public listing API no longer
 * exposes. `contactKey` is the anonymous per-browser key used by the API to deduplicate repeated clicks.
 */
export async function recordWhatsAppLead(
  listingId: string,
  authorization?: string | null,
  contactKey?: string | null,
): Promise<RecordedLead> {
  const url = new URL("/api/app/lead", `${serverApiBaseUrl()}/`);
  url.searchParams.set("listingId", listingId);
  if (contactKey) url.searchParams.set("contactKey", contactKey);
  const headers = new Headers({ Accept: "application/json" });
  if (authorization?.startsWith("Bearer ")) headers.set("Authorization", authorization);

  const response = await fetch(url, {
    method: "POST",
    cache: "no-store",
    headers,
  });

  if (!response.ok) {
    throw new LeadRequestError(response.status, response.headers.get("retry-after"));
  }

  const lead = (await response.json()) as Partial<RecordedLead> | null;
  return {
    id: String(lead?.id ?? ""),
    whatsAppNumber: typeof lead?.whatsAppNumber === "string" ? lead.whatsAppNumber : null,
    deduplicated: lead?.deduplicated === true,
  };
}
