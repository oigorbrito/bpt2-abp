
## 2025-02-27 - Open Redirect in Next.js Callback
**Vulnerability:** Open redirect in OAuth callback due to incomplete URL validation (`startsWith("/")`).
**Learning:** Protocol-relative URLs (e.g., `//evil.com`) also start with `/` and bypass basic slash checks.
**Prevention:** Always check `!url.startsWith("//")` along with `url.startsWith("/")` when validating local redirects.

## 2025-03-04 - Open Redirect Backslash Bypass in Next.js
**Vulnerability:** Open redirect via backslash paths (`/\evil.com` or `/\\evil.com`) in local URL redirect/navigation.
**Learning:** Checking `!url.startsWith("//")` is insufficient because browsers normalize backslashes (`/\`) in paths to forward slashes (`//`), enabling open redirects.
**Prevention:** Centralize local URL validation using `isSafeLocalUrl` / `safeLocalUrl` which rejects `//` and `/\\` prefixes and parses URLs against `http://localhost` to confirm the origin remains unchanged.
