# Current work

Last verified: **2027-01-01**

Snapshot volatile only.

## Current outcome

- Podium Catalog Feed HTTP V1 is completed and hosted-E2E validated.
- BPT2 #246 / Podium7 #345 are integrated.
- BPT2 run `36865432643` and cross-repo run `36867723586` passed.
- Pages #247 is complete: isolated `gh-pages`, browser JS PASS, same-origin JSON PASS.
- Staging packaging #283 is merged; #286 fixed its workflow concurrency guard.
- Security/accessibility cleanup #287-#289 and follow-ups #295/#296 are merged.
- #297 cache optimization was closed without merge for missing retained evidence, unrelated changes and a failing gate; branch preserved.
- 2027-01-01 GitHub read: 76 open PRs — 71 automated Sentinel/Palette/Bolt PRs (many duplicates of the same open-redirect, aria-label and `Intl.NumberFormat` changes), 5 Dependabot, plus the review-fix PRs (#378 and its follow-up). `main` still unprotected; #284 and #160 open; #275 closed.
- Review fixes (2027-01-01): #378 merged to `main`; #379 was merged into #378's branch after #378 landed, so its content reaches `main` only through #384. Items 2 and 5 of the review (versioned module migrations per ADR 0013; Lead dedup, rate limit and WhatsApp number off the public API) are in the PR that follows #384.

## Pages follow-up decision

The Pages experiment is closed and must not be reopened as a probe task.

The current published BPT2 page is intentionally a minimal static capability probe, not the product frontend. Owner-provided browser evidence on 2026-10-03 confirmed:

- `JavaScript: PASS`;
- `Same-origin JSON fetch: PASS`;
- project path `/bpt2-abp/`;
- probe schema `bpt2.github-pages-static-probe.v1`.

Comparison with `oigorbrito/rpy` established the preferred pattern if BPT2 later needs a visual Pages surface:

- use an explicit GitHub Actions Pages workflow;
- build a narrow static artifact from approved frontend assets;
- publish with `upload-pages-artifact` + `deploy-pages`;
- keep backend/API/PostgreSQL/authenticated Podium transport outside Pages;
- do not publish the repository tree and do not rely on Pages for runtime behavior.

For BPT2, a future visual Pages surface should be treated as a separate product/documentation task. Prefer either a deliberately static shell derived from `public-web` or a proven Next.js static export subset; do not assume the full Next.js application is Pages-compatible.

This follow-up is **not a blocker for #284** and does not change the backend + `public-web` monorepo decision.

## Remaining work

### #284 — public hosted staging acceptance

Next deployment target.

```text
Browser -> HTTPS Next.js -> BPT2 API -> disposable PostgreSQL
Podium7 -> HTTPS Catalog Feed -> BPT2 -> disposable PostgreSQL
```

Hosted staging was live on Railway on 2026-10-04 (not re-checked on 2027-01-01).

- PostgreSQL 18 is online; fresh migrations passed across all six contexts and host seed completed.
- #299 enables explicit ephemeral OpenIddict signing only for disposable staging; #300 packages/asserts ABP client libs.
- API: `https://bpt2-api-staging.up.railway.app`; Web: `https://bpt2-web-staging.up.railway.app`.
- Public HTTPS discovery, Next.js home/static asset, listing discovery and disposable-fixture API/web detail all returned 200.
- Remaining: configure GitHub Environment `bpt2-staging` with `BPT2_BASE_URL` + bounded `BPT2_ACCESS_TOKEN`, then run Podium7 #357 subject to #358.

Module migrations are versioned (ADR 0013); the 2026-10 staging DB predates them and must be recreated once. Persistent production rollout (backup/restore) is still **not** established.

### #275 — larger-cardinality typo benchmark

Issue closed (2027-01-01 read). Keep substring search as production control unless retained larger-cardinality evidence says otherwise.

### #160 — main integration policy

`ADMIN_ONLY`.

Desired outcome: block direct writes to `main`, require PR integration, and avoid required-check rules that deadlock path-filtered PRs.

## Cross-repository staging

Podium7 #357 adds the external BPT2 staging acceptance workflow.

Podium7 #358 tracks the current hosted-runner recurrence: exact-head jobs repeatedly fail with `steps:null` before repository execution.

Do not treat this as a code regression and do not merge #357 on stale PASS.

## Blockers

| ID | State | Disposition |
| --- | --- | --- |
| BR-02 | #160 main policy absent | admin-only |
| BR-03 | integration certification resolved | no blocker |
| BR-04 | Pages #247 resolved | do not reopen |
| BR-05 | #284 BPT2 staging live; Podium credential/config pending | configure GitHub Environment without committing credentials |
| BR-06 | Podium7 #358 pre-runner failure | external blocker |
| BR-07 | #275 closed | no blocker |

## Topology

- BPT2 backend + `public-web`: ADR 0012 remains `KEEP_MONOREPO`.
- Podium7 ↔ BPT2 colocation remains `INSUFFICIENT_EVIDENCE`; no migration authorized.
- #283 demonstrates monorepo does not require a single deploy unit.

## Resume order

1. Refresh live PR/issue state across **all authors**.
2. Keep the live disposable Railway staging intact until #284 closes.
3. Configure GitHub Environment `bpt2-staging` with the live API origin and a bounded bearer secret, then run Podium7 #357 subject to #358.
4. Treat any visual Pages work as a separate follow-up: use the RPY-style explicit static-artifact workflow and keep backend/runtime out of Pages.
5. #275 is closed; require retained larger-cardinality evidence before production search changes.
6. Treat #160 as repository administration only; once the review-fix PR lands, `BPT2 CI / required` is the candidate required check (no path filter).
7. Do not revive closed cache/performance drafts without current profiling/benchmark evidence.
8. Do not reopen Pages #247.

## Canonical links

- [PRODUCT](../PRODUCT.md)
- [QUALITY](../QUALITY.md)
- [LOCAL DEVELOPMENT](../LOCAL-DEVELOPMENT.md)
- [ADR 0012](../adr/0012-repository-topology.md)
- [Plan 0072](../exec-plans/completed/0072-podium-catalog-feed-http-v1.md)
- [Staging packaging](../../deploy/staging/README.md)
