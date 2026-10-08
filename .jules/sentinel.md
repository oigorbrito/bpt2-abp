
## 2025-02-27 - Open Redirect in Next.js Callback
**Vulnerability:** Open redirect in OAuth callback due to incomplete URL validation (`startsWith("/")`).
**Learning:** Protocol-relative URLs (e.g., `//evil.com`) also start with `/` and bypass basic slash checks.
**Prevention:** Always check `!url.startsWith("//")` along with `url.startsWith("/")` when validating local redirects.

## 2025-03-05 - Backslash Bypass in Open Redirect Validation
**Vulnerability:** Open redirect bypass using backslashes (e.g. `/\\evil.com` or `/\evil.com`) bypassing basic `!url.startsWith("//")` checks.
**Learning:** Browsers and WHATWG URL standard normalize backslashes (`\`) to slashes (`/`), resolving `/\\evil.com` as a protocol-relative link to `http://evil.com`.
**Prevention:** Reject any URL starting with `/\\` or containing backslashes, and verify using `new URL(url, origin).origin === origin` via a centralized `isSafeRelativeUrl` validator.
