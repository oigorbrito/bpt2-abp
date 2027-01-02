# Staging packaging

This directory packages the existing BPT2 runtime without changing its product architecture.

- `Dockerfile.api`: .NET 10 / ABP host.
- `Dockerfile.web`: Next.js standalone public web.
- `Dockerfile.migrations`: disposable .NET SDK runner for `scripts/fresh-migration-gate.sh`.
- PostgreSQL remains an external service.
- Runtime secrets and credentials are not baked into either image.

## Important database boundary

Module migrations are versioned since [ADR 0013](../../docs/adr/0013-versioned-module-migrations.md). `Dockerfile.migrations` runs `scripts/fresh-migration-gate.sh`, which now applies only the missing versioned migrations, so the same database can be upgraded between deploys.

- A database created before ADR 0013 (ephemeral `GateInitial*` migrations, like the 2026-10 Railway staging database) must be **recreated once**; the versioned `Initial*` migrations cannot be applied on top of it.
- Each new migration is proven by `scripts/migration-upgrade-gate.sh` (upgrade from the previous migration, rollback, re-apply).
- A persistent production rollout still needs backup/restore and a deploy procedure; this is not established yet.

## Required runtime configuration

API:

- `OpenIddict__UseDevelopmentEncryptionAndSigningCertificate=true` is allowed only for disposable hosted staging when no production PFX is mounted; production must keep this unset/false and provide `openiddict.pfx`.
- Outside `Development` the host refuses to start while ABP template secrets are active (`StringEncryption:DefaultPassPhrase` missing or equal to the template/ABP default, and, when seeding with `--migrate-database`, `App:AdminPassword` missing or `1q2w3E*`). Provide `StringEncryption__DefaultPassPhrase` and, for the seed, `App__AdminPassword`. A disposable environment may instead set `Security__AllowTemplateDefaults=true`, which also keeps the password grant on `BomPraTi_App` when the seed creates that client; production must leave it unset/false.
- The API image has no `ASPNETCORE_ENVIRONMENT`, so it runs as `Production`.
- Lead protection (all optional, conservative defaults): `Marketplace__Leads__DeduplicationWindow` (default `00:30:00`), `RateLimiting__Leads__AuthenticatedPermitLimit` (10), `RateLimiting__Leads__AnonymousPermitLimit` (60), `RateLimiting__Leads__Window` (`00:01:00`), `RateLimiting__Leads__Enabled` (`true`). The anonymous limit is per client address, and the web service calls the API server-side, so it acts as a shared cap for web-originated contacts; the web service applies the per-buyer limit.
- `ConnectionStrings__Default`
- `App__SelfUrl`
- `App__CorsOrigins`
- `App__RedirectAllowedUrls`
- `AuthServer__Authority`
- `OpenIddict__Applications__BomPraTi_SellerWeb__RootUrl`
- `OpenIddict__Applications__BomPraTi_BuyerWeb__RootUrl`

Web:

- `BPT_API_BASE_URL` at runtime for server-side API calls;
- `BPT_PUBLIC_BASE_URL` is required at build time for production metadata and should also be present at runtime;
- `NEXT_PUBLIC_BPT_API_BASE_URL` and `NEXT_PUBLIC_BPT_AUTHORITY` are build-time public origins because Next.js embeds public variables into the browser bundle.
- `BPT_CONTACT_RATE_LIMIT_PER_MINUTE` (optional, default 10): WhatsApp contacts per buyer address per minute, counted per web instance in memory, keyed by the last `X-Forwarded-For` hop (assumes one proxy in front, as on Railway).

The hosted acceptance target must prove the browser-visible Next.js UI, the BPT2 API/PostgreSQL path, and the Podium7 catalog feed separately.
