## 2025-02-27 - Open Redirect in Next.js Callback & Return URLs
**Vulnerability:** Open redirect in OAuth callbacks and return parameters due to incomplete slash checks (`startsWith("/") && !startsWith("//")`).
**Learning:** Browser URL parsing and `new URL()` normalize backslashes (`\`) to forward slashes (`/`), allowing backslash relative URLs like `/\evil.com` or `/\\evil.com` to bypass `!startsWith("//")` checks while resolving to external origins (`http://evil.com`).
**Prevention:** In addition to checking `!url.startsWith("//") && !url.startsWith("/\\")`, parse relative paths against a dummy base origin (`new URL(url, "http://localhost")`) and ensure `parsed.origin === "http://localhost"`.
