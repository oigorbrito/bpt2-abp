import { describe, it } from "node:test";
import assert from "node:assert/strict";
import { isSafeLocalUrl, safeLocalUrl } from "./site-url.ts";

describe("isSafeLocalUrl", () => {
  it("allows safe relative paths", () => {
    assert.equal(isSafeLocalUrl("/"), true);
    assert.equal(isSafeLocalUrl("/favoritos"), true);
    assert.equal(isSafeLocalUrl("/anuncios/123?sort=price-asc"), true);
    assert.equal(isSafeLocalUrl("/search#section"), true);
  });

  it("rejects absolute URLs", () => {
    assert.equal(isSafeLocalUrl("http://evil.com"), false);
    assert.equal(isSafeLocalUrl("https://evil.com"), false);
    assert.equal(isSafeLocalUrl("javascript:alert(1)"), false);
  });

  it("rejects protocol-relative URLs", () => {
    assert.equal(isSafeLocalUrl("//evil.com"), false);
    assert.equal(isSafeLocalUrl("//evil.com/path"), false);
  });

  it("rejects backslash bypass payloads", () => {
    assert.equal(isSafeLocalUrl("/\\evil.com"), false);
    assert.equal(isSafeLocalUrl("/\\/evil.com"), false);
    assert.equal(isSafeLocalUrl("/path\\with\\backslashes"), false);
  });

  it("rejects non-string or invalid inputs", () => {
    assert.equal(isSafeLocalUrl(null), false);
    assert.equal(isSafeLocalUrl(undefined), false);
    assert.equal(isSafeLocalUrl(123), false);
    assert.equal(isSafeLocalUrl({}), false);
  });
});

describe("safeLocalUrl", () => {
  it("returns trimmed valid local URL when safe", () => {
    assert.equal(safeLocalUrl(" /favoritos "), "/favoritos");
    assert.equal(safeLocalUrl("/anuncios/123"), "/anuncios/123");
  });

  it("returns fallback URL when unsafe or invalid", () => {
    assert.equal(safeLocalUrl("//evil.com", "/favoritos"), "/favoritos");
    assert.equal(safeLocalUrl("/\\evil.com", "/"), "/");
    assert.equal(safeLocalUrl("https://evil.com"), "/");
    assert.equal(safeLocalUrl(null, "/default"), "/default");
  });
});
