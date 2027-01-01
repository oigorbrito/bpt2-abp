#!/usr/bin/env bash
set -euo pipefail

# Applies the versioned migrations of the host and of every business module to the
# database in BPT_DB_CONNECTION, after proving that no DbContext has model changes
# without a migration. Safe to run against an empty database and against one that
# already has earlier versioned migrations (EF applies only what is missing).
#
# Module migrations live in modules/*/src/*/Data/Migrations and are versioned
# (ADR 0013). scripts/migration-upgrade-gate.sh proves each latest migration
# upgrades from, and rolls back to, the previous one.

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
HOST="$ROOT/main/BomPraTi/BomPraTi.csproj"
CONNECTION="${BPT_DB_CONNECTION:?BPT_DB_CONNECTION is required}"

# shellcheck source=scripts/migration-contexts.sh
source "$ROOT/scripts/migration-contexts.sh"

command -v dotnet >/dev/null || { echo "dotnet SDK is required." >&2; exit 2; }

dotnet tool restore

dotnet build "$HOST" --configuration Release --nologo

for entry in "${BPT_MIGRATION_CONTEXTS[@]}"; do
  read -r project context <<<"$entry"
  echo "Checking $context for model changes without a migration..."
  dotnet tool run dotnet-ef migrations has-pending-model-changes \
    --project "$ROOT/$project" \
    --startup-project "$HOST" \
    --context "$context" \
    --configuration Release \
    --no-build
done

for entry in "${BPT_MIGRATION_CONTEXTS[@]}"; do
  read -r project context <<<"$entry"
  echo "Applying versioned migrations for $context..."
  dotnet tool run dotnet-ef database update \
    --project "$ROOT/$project" \
    --startup-project "$HOST" \
    --context "$context" \
    --connection "$CONNECTION" \
    --configuration Release \
    --no-build
done

echo "FRESH MIGRATION GATE: PASSED"
