import { NextRequest, NextResponse } from "next/server";
import { clientAddress, contactRateLimitFromEnv, takeContactPermit } from "@/lib/contact-rate-limit";
import { LeadRequestError, recordWhatsAppLead } from "@/lib/leads";
import { whatsAppUrl } from "@/lib/public-listings";

const CONTACT_KEY_COOKIE = "bpt_contact_key";
const CONTACT_KEY_MAX_AGE_SECONDS = 60 * 60 * 24 * 30;

function tooManyRequests(retryAfterSeconds: string | number | null): NextResponse {
  const response = new NextResponse("Too many contact attempts; try again shortly.", { status: 429 });
  if (retryAfterSeconds !== null) response.headers.set("Retry-After", String(retryAfterSeconds));
  return response;
}

export async function POST(request: NextRequest) {
  const formData = await request.formData();
  const listingId = formData.get("listingId");

  if (typeof listingId !== "string" || listingId.length === 0) {
    return new NextResponse("listingId is required", { status: 400 });
  }

  const retryAfter = takeContactPermit(clientAddress(request.headers), contactRateLimitFromEnv());
  if (retryAfter !== null) {
    return tooManyRequests(retryAfter);
  }

  // Opaque per-browser key so repeated clicks from one anonymous buyer count as one Lead.
  const existingKey = request.cookies.get(CONTACT_KEY_COOKIE)?.value;
  const contactKey = existingKey && /^[A-Za-z0-9_-]{16,128}$/.test(existingKey) ? existingKey : crypto.randomUUID();

  let lead;
  try {
    lead = await recordWhatsAppLead(listingId, request.headers.get("authorization"), contactKey);
  } catch (error) {
    if (error instanceof LeadRequestError) {
      if (error.status === 429) return tooManyRequests(error.retryAfter);
      if (error.status === 400 || error.status === 404) return new NextResponse("Listing not found", { status: 404 });
    }
    throw error;
  }

  const contactUrl = whatsAppUrl(lead.whatsAppNumber);
  if (!contactUrl) {
    return new NextResponse("Contact unavailable", { status: 404 });
  }

  const response = request.headers.get("accept")?.includes("application/json")
    ? NextResponse.json({ url: contactUrl })
    : NextResponse.redirect(contactUrl, 303);

  if (existingKey !== contactKey) {
    response.cookies.set(CONTACT_KEY_COOKIE, contactKey, {
      httpOnly: true,
      sameSite: "lax",
      secure: request.nextUrl.protocol === "https:" || request.headers.get("x-forwarded-proto") === "https",
      path: "/api/contact",
      maxAge: CONTACT_KEY_MAX_AGE_SECONDS,
    });
  }

  return response;
}
