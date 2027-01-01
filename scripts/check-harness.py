#!/usr/bin/env python3
from __future__ import annotations

import os
import re
import subprocess
import sys
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

REQUIRED_FILES = [
    "AGENTS.md",
    "ARCHITECTURE.md",
    "docs/README.md",
    "docs/LOCAL-DEVELOPMENT.md",
    "docs/agent/CURRENT-WORK.md",
    "docs/PRODUCT.md",
    "docs/MDV.md",
    "docs/ENGINEERING.md",
    "docs/QUALITY.md",
    "docs/SECURITY.md",
    "docs/PLANS.md",
    "docs/exec-plans/tech-debt-tracker.md",
    "docs/exec-plans/completed/README.md",
    "docs/references/OPENAI_ENGINEERING_GUIDANCE.md",
    "docs/generated/repository-facts.md",
    "scripts/generate-repo-facts.py",
]

REQUIRED_DIRS = [
    "docs/agent",
    "docs/adr",
    "docs/exec-plans/active",
    "docs/exec-plans/completed",
    "docs/generated",
    "docs/references",
]

ALLOWED_AGENTS_H2 = {"Start here", "Canonical sources", "Execution"}
MARKDOWN_LINK = re.compile(r"\[[^\]]+\]\(([^)]+)\)")
DATE_FIELD = re.compile(r"^(Last verified|Reviewed):\s+\*\*(\d{4}-\d{2}-\d{2})\*\*\s*$", re.MULTILINE)


def fail(errors: list[str], message: str) -> None:
    errors.append(message)


def check_required(errors: list[str]) -> None:
    for relative in REQUIRED_FILES:
        if not (ROOT / relative).is_file():
            fail(errors, f"missing required file: {relative}")
    for relative in REQUIRED_DIRS:
        if not (ROOT / relative).is_dir():
            fail(errors, f"missing required directory: {relative}")


def check_agents(errors: list[str]) -> None:
    path = ROOT / "AGENTS.md"
    if not path.exists():
        return
    text = path.read_text(encoding="utf-8")
    lines = text.splitlines()
    if len(lines) > 80:
        fail(errors, f"AGENTS.md has {len(lines)} lines; maximum is 80")
    if len(text.encode("utf-8")) > 8192:
        fail(errors, "AGENTS.md exceeds 8 KiB; move detail to docs/")
    headings = {line[3:].strip() for line in lines if line.startswith("## ")}
    unexpected = headings - ALLOWED_AGENTS_H2
    if unexpected:
        fail(errors, f"AGENTS.md contains non-map sections: {sorted(unexpected)}")
    required_refs = {
        "docs/agent/CURRENT-WORK.md",
        "docs/README.md",
        "docs/ENGINEERING.md",
        "docs/QUALITY.md",
    }
    for ref in required_refs:
        if ref not in text:
            fail(errors, f"AGENTS.md must point to {ref}")


def local_markdown_files() -> list[Path]:
    files = [ROOT / "AGENTS.md", ROOT / "ARCHITECTURE.md", ROOT / "README.md"]
    files.extend((ROOT / "docs").rglob("*.md"))
    return sorted(path for path in files if path.is_file())


def check_links(errors: list[str]) -> None:
    for path in local_markdown_files():
        text = path.read_text(encoding="utf-8")
        for raw in MARKDOWN_LINK.findall(text):
            target = raw.strip().split(maxsplit=1)[0].strip("<>")
            if not target or target.startswith(("#", "http://", "https://", "mailto:")):
                continue
            target = target.split("#", 1)[0]
            resolved = (path.parent / target).resolve()
            try:
                resolved.relative_to(ROOT.resolve())
            except ValueError:
                fail(errors, f"{path.relative_to(ROOT)} links outside repository: {raw}")
                continue
            if not resolved.exists():
                fail(errors, f"broken local link in {path.relative_to(ROOT)}: {raw}")


def parse_date_field(path: Path, field: str, errors: list[str]):
    text = path.read_text(encoding="utf-8")
    for name, value in DATE_FIELD.findall(text):
        if name == field:
            try:
                return datetime.strptime(value, "%Y-%m-%d").date()
            except ValueError:
                fail(errors, f"invalid {field} date in {path.relative_to(ROOT)}: {value}")
                return None
    fail(errors, f"missing '{field}: **YYYY-MM-DD**' in {path.relative_to(ROOT)}")
    return None


def freshness_reference_date():
    """Date that freshness is measured against.

    Using the wall clock made the same commit pass one day and fail later, so the
    result was not reproducible. The reference is, in order: BPT_HARNESS_REFERENCE_DATE
    (YYYY-MM-DD), the committer date of HEAD, and only without git the current UTC date.
    """
    override = os.environ.get("BPT_HARNESS_REFERENCE_DATE", "").strip()
    if override:
        return datetime.strptime(override, "%Y-%m-%d").date(), "BPT_HARNESS_REFERENCE_DATE"
    try:
        committed = subprocess.run(
            ["git", "-C", str(ROOT), "log", "-1", "--format=%cI", "HEAD"],
            check=True,
            capture_output=True,
            text=True,
        ).stdout.strip()
        if committed:
            return datetime.fromisoformat(committed).astimezone(timezone.utc).date(), "HEAD commit date"
    except (OSError, subprocess.CalledProcessError, ValueError):
        pass
    return datetime.now(timezone.utc).date(), "current UTC date (git unavailable)"


def check_freshness(errors: list[str]) -> None:
    today, source = freshness_reference_date()
    checks = [
        (ROOT / "docs/agent/CURRENT-WORK.md", "Last verified", 45),
        (ROOT / "docs/references/OPENAI_ENGINEERING_GUIDANCE.md", "Reviewed", 180),
    ]
    for path, field, max_age in checks:
        if not path.exists():
            continue
        value = parse_date_field(path, field, errors)
        if value is None:
            continue
        age = (today - value).days
        if age < 0:
            fail(errors, f"{path.relative_to(ROOT)} has future {field} date: {value} (reference {today} [{source}])")
        elif age > max_age:
            fail(errors, f"{path.relative_to(ROOT)} is stale ({age} days before {today} [{source}]; max {max_age})")


def check_current_work(errors: list[str]) -> None:
    path = ROOT / "docs/agent/CURRENT-WORK.md"
    if not path.exists():
        return
    lines = path.read_text(encoding="utf-8").splitlines()
    if len(lines) > 120:
        fail(errors, f"CURRENT-WORK.md has {len(lines)} lines; keep current state short")
    forbidden = {"## Histórico", "## History", "## Changelog"}
    found = {line.strip() for line in lines} & forbidden
    if found:
        fail(errors, f"CURRENT-WORK.md must not accumulate history: {sorted(found)}")


def check_plans(errors: list[str]) -> None:
    active_dir = ROOT / "docs/exec-plans/active"
    if not active_dir.exists():
        return
    required_sections = {"## Objetivo", "## Critérios de aceite", "## Progress log", "## Decision log"}
    for path in sorted(active_dir.glob("*.md")):
        if path.name.lower() == "readme.md":
            continue
        text = path.read_text(encoding="utf-8")
        if "Status: **ATIVO**" not in text:
            fail(errors, f"active plan is not marked ATIVO: {path.relative_to(ROOT)}")
        missing = [section for section in required_sections if section not in text]
        if missing:
            fail(errors, f"active plan missing sections {missing}: {path.relative_to(ROOT)}")


def check_http_smoke_wiring(errors: list[str]) -> None:
    scripts_dir = ROOT / "scripts"
    workflows_dir = ROOT / ".github/workflows"
    if not scripts_dir.exists() or not workflows_dir.exists():
        return

    workflow_text = "\n".join(
        path.read_text(encoding="utf-8")
        for path in sorted(workflows_dir.glob("*.yml"))
        if path.is_file()
    )

    for smoke in sorted(scripts_dir.glob("*-http-smoke.sh")):
        relative = smoke.relative_to(ROOT).as_posix()
        executed = (
            f"bash {relative}" in workflow_text
            or f"./{relative}" in workflow_text
        )
        if not executed:
            fail(
                errors,
                f"HTTP smoke is not executed by any root workflow: {relative}",
            )


def ephemeral_migration_output_paths(paths: list[str]) -> list[str]:
    return sorted(
        path
        for path in paths
        if "/Data/Migrations/Gate/" in f"/{path}"
    )


def check_ephemeral_migration_outputs(errors: list[str]) -> None:
    result = subprocess.run(
        ["git", "ls-files"],
        cwd=ROOT,
        text=True,
        capture_output=True,
    )
    if result.returncode != 0:
        detail = (result.stdout + result.stderr).strip()
        fail(errors, f"tracked-file inventory failed: {detail}")
        return

    tracked = [line.strip() for line in result.stdout.splitlines() if line.strip()]
    for path in ephemeral_migration_output_paths(tracked):
        fail(
            errors,
            f"ephemeral Fresh Migration Gate output must not be versioned: {path}",
        )


def check_generated(errors: list[str]) -> None:
    result = subprocess.run(
        [sys.executable, str(ROOT / "scripts/generate-repo-facts.py"), "--check"],
        cwd=ROOT,
        text=True,
        capture_output=True,
    )
    if result.returncode != 0:
        detail = (result.stdout + result.stderr).strip()
        fail(errors, f"generated facts check failed: {detail}")


def main() -> int:
    errors: list[str] = []
    check_required(errors)
    check_agents(errors)
    check_links(errors)
    # The unconditional CI workflow skips freshness so a stale status snapshot does not block
    # unrelated code changes; the path-filtered Harness Gate still enforces it for docs/harness changes.
    if "--skip-freshness" not in sys.argv[1:]:
        check_freshness(errors)
    check_current_work(errors)
    check_plans(errors)
    check_http_smoke_wiring(errors)
    check_ephemeral_migration_outputs(errors)
    check_generated(errors)

    if errors:
        print("HARNESS CHECK: FAILED")
        for error in errors:
            print(f"- {error}")
        return 1

    print("HARNESS CHECK: PASSED")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
