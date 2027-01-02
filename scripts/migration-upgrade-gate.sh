#!/usr/bin/env bash
set -euo pipefail

# Proves, for every DbContext, that its newest versioned migration can be applied on a
# database that is at the previous migration, rolled back, and applied again:
#
#   previous -> [before.sql] -> latest -> [after.sql] -> previous (Down) -> latest
#
# "previous" is the migration before the newest one, or 0 (empty) when a context has a
# single migration. Optional data fixtures prove that an upgrade keeps existing rows:
#   scripts/fixtures/migration-upgrade/<MigrationId>.before.sql  runs at the previous state
#   scripts/fixtures/migration-upgrade/<MigrationId>.after.sql   runs after the upgrade and
#                                                                 must raise on a violated invariant
# Fixtures run through psql with the standard PG* environment variables.
#
# Use a disposable database: the gate rolls migrations back.

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
HOST="$ROOT/main/BomPraTi/BomPraTi.csproj"
CONNECTION="${BPT_DB_CONNECTION:?BPT_DB_CONNECTION is required}"
FIXTURES="$ROOT/scripts/fixtures/migration-upgrade"

# shellcheck source=scripts/migration-contexts.sh
source "$ROOT/scripts/migration-contexts.sh"

command -v dotnet >/dev/null || { echo "dotnet SDK is required." >&2; exit 2; }

dotnet tool restore
dotnet build "$HOST" --configuration Release --nologo

ef() {
  dotnet tool run dotnet-ef "$@" --startup-project "$HOST" --configuration Release --no-build
}

update_to() {
  local project="$1" context="$2" target="$3"
  echo "  $context -> $target"
  ef database update "$target" --project "$ROOT/$project" --context "$context" --connection "$CONNECTION" >/dev/null
}

run_fixture() {
  local file="$1"
  [[ -f "$file" ]] || return 0
  command -v psql >/dev/null || { echo "psql is required for $file" >&2; exit 2; }
  echo "  fixture ${file#$ROOT/}"
  psql -v ON_ERROR_STOP=1 --quiet --file "$file"
}

for entry in "${BPT_MIGRATION_CONTEXTS[@]}"; do
  read -r project context <<<"$entry"
  echo "Upgrade/rollback for $context"

  mapfile -t ids < <(
    ef migrations list --project "$ROOT/$project" --context "$context" --no-connect --json --prefix-output \
      | sed -n 's/^data:[[:space:]]*//p' \
      | python3 -c 'import json,sys; [print(m["id"]) for m in json.loads(sys.stdin.read())]'
  )
  if [[ "${#ids[@]}" -eq 0 ]]; then
    echo "$context has no versioned migrations" >&2
    exit 1
  fi

  latest="${ids[-1]}"
  previous="0"
  if [[ "${#ids[@]}" -ge 2 ]]; then
    previous="${ids[-2]}"
  fi

  update_to "$project" "$context" "$previous"
  run_fixture "$FIXTURES/$latest.before.sql"
  update_to "$project" "$context" "$latest"
  run_fixture "$FIXTURES/$latest.after.sql"
  update_to "$project" "$context" "$previous"
  update_to "$project" "$context" "$latest"
done

echo "MIGRATION UPGRADE GATE: PASSED"
