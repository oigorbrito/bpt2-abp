# ADR 0013 — Versioned module migrations

Status: **Accepted** (2027-01-01, owner request "Fazer os dois itens" on the 2027-01-01 review)

Supersedes the module part of the decision in [the 2026-08-28 migration authority audit](../audits/2026-08-28-ci-smoke-and-migration-authority.md) (`BUSINESS_MODULE_GATE_MIGRATIONS = EFÊMERAS`).

## Context

Until now the five business-module DbContexts (catalog, media, sellers, marketplace, ingestion) had no versioned migrations. `scripts/fresh-migration-gate.sh` generated throwaway `Data/Migrations/Gate` migrations from the current model and applied them to an empty database. That proved "empty database → current model" (DATA-003), but:

- no database could be upgraded from one commit to the next; every environment, staging included, had to be recreated (`deploy/staging/README.md` said so);
- a schema change could not be reviewed as a migration, and its `Down` was never exercised;
- nothing stopped a model change from shipping without a migration, because the gate always generated one.

## Decision

- Each business module versions its migrations in `Data/Migrations/` of its own project. Migration names carry the module (`InitialCatalog`, `InitialMarketplace`, …) because all contexts share one `__EFMigrationsHistory` table.
- The initial migrations are generated from the model at the commit that introduces them; the host keeps `20260823012701_Initial`.
- `scripts/fresh-migration-gate.sh` no longer generates migrations. It fails when `dotnet ef migrations has-pending-model-changes` reports a model change without a migration, then applies the versioned migrations of all six contexts. It works on an empty database and on one that already has earlier versioned migrations.
- `scripts/migration-upgrade-gate.sh` proves for every context that the newest migration applies on top of the previous one, rolls back, and applies again (`previous → latest → previous → latest`). Optional SQL fixtures in `scripts/fixtures/migration-upgrade/<MigrationId>.before.sql|after.sql` prove that existing rows survive the upgrade.
- `scripts/migration-contexts.sh` is the single list of contexts both gates use.
- `check-harness.py` still rejects tracked `Data/Migrations/Gate` paths, so a stray output of the old mechanism cannot be committed.

## Consequences

- A database created with the old ephemeral `GateInitial*` migrations (for example the current disposable Railway staging database) is **not** upgradeable to the versioned ones: it must be recreated once.
- Every model change now needs `dotnet ef migrations add <Name><Module>` in the module project; the fresh gate fails otherwise.
- Persistent production rollout still needs backup/restore and a deploy procedure; this ADR only establishes the versioned migration authority and the upgrade/rollback proof.

## Evidence

- Negative: after adding `Lead.ContactKeyHash` without a migration, `has-pending-model-changes` exited 1 ("Changes have been made to the model since the last migration").
- Fresh gate passed on an empty PostgreSQL 16 database and again on the same, already migrated database.
- Upgrade gate passed for all six contexts, including `AddLeadContactKeyHash` with a data fixture (two pre-existing Leads kept every column and got `ContactKeyHash = NULL`).
- CI evidence lives on the PR that introduced this ADR.
