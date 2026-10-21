import assert from "node:assert";
import { test } from "node:test";
import { isSafeLocalUrl, safeLocalUrl } from "./site-url.ts";

test("isSafeLocalUrl accepts valid local relative paths", () => {
  assert.strictEqual(isSafeLocalUrl("/"), true);
  assert.strictEqual(isSafeLocalUrl("/favoritos"), true);
  assert.strictEqual(isSafeLocalUrl("/anuncios/123"), true);
  assert.strictEqual(isSafeLocalUrl("/anuncios?page=2&filter=abc"), true);
  assert.strictEqual(isSafeLocalUrl(" /favoritos "), true);
});

test("isSafeLocalUrl rejects open redirect payloads and invalid inputs", () => {
  assert.strictEqual(isSafeLocalUrl("//evil.com"), false);
  assert.strictEqual(isSafeLocalUrl("//evil.com/path"), false);
  assert.strictEqual(isSafeLocalUrl("/\\evil.com"), false);
  assert.strictEqual(isSafeLocalUrl("/\\/evil.com"), false);
  assert.strictEqual(isSafeLocalUrl("///evil.com"), false);
  assert.strictEqual(isSafeLocalUrl("https://evil.com"), false);
  assert.strictEqual(isSafeLocalUrl("http://evil.com"), false);
  assert.strictEqual(isSafeLocalUrl("javascript:alert(1)"), false);
  assert.strictEqual(isSafeLocalUrl(""), false);
  assert.strictEqual(isSafeLocalUrl("   "), false);
  assert.strictEqual(isSafeLocalUrl(null), false);
  assert.strictEqual(isSafeLocalUrl(undefined), false);
});

test("safeLocalUrl returns valid local URL or fallback", () => {
  assert.strictEqual(safeLocalUrl("/favoritos", "/"), "/favoritos");
  assert.strictEqual(safeLocalUrl("//evil.com", "/favoritos"), "/favoritos");
  assert.strictEqual(safeLocalUrl("/\\evil.com", "/"), "/");
  assert.strictEqual(safeLocalUrl(null, "/favoritos"), "/favoritos");
  assert.strictEqual(safeLocalUrl(undefined, "/"), "/");
});
