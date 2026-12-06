#!/usr/bin/env python3
"""Token-free monitor: digest parent offered/accepted as implement FR (BOB-G1 class).

Exit 0 ok, 1 finding, 2 error. Prints one JSON line on stdout.
Fixture mode: ``--fixture path.json`` with rows shaped like queue assign events.
"""
from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
if str(ROOT / "tools") not in sys.path:
    sys.path.insert(0, str(ROOT / "tools"))

from fr_digest_offer_gate import issue_skip_fr_reason  # noqa: E402


def check_rows(rows: list[dict]) -> tuple[int, dict]:
    findings: list[dict] = []
    for row in rows:
        state = str(row.get("state") or "").lower()
        if state not in ("offered", "accepted", "assigned"):
            continue
        labels = row.get("labels") or []
        title = str(row.get("title") or "")
        body = str(row.get("body") or "")
        why = issue_skip_fr_reason(title=title, body=body, labels=labels)
        if why is None:
            continue
        findings.append(
            {
                "repo": row.get("repo"),
                "number": row.get("number"),
                "state": state,
                "skip_reason": why,
                "title": title[:120],
            }
        )
    if findings:
        return 1, {"ok": False, "findings": findings, "check": "fr_digest"}
    return 0, {"ok": True, "findings": [], "check": "fr_digest"}


def main(argv: list[str] | None = None) -> int:
    p = argparse.ArgumentParser(description="fr-digest offer monitor (FR #133)")
    p.add_argument("--fixture", type=Path, help="JSON list of assign/offer rows")
    args = p.parse_args(argv)
    if args.fixture is None:
        out = {"ok": True, "soft_ok": "no_live_queue", "check": "fr_digest", "findings": []}
        print(json.dumps(out, separators=(",", ":")))
        return 0
    try:
        raw = json.loads(args.fixture.read_text(encoding="utf-8"))
    except OSError as exc:
        print(json.dumps({"ok": False, "error": str(exc), "check": "fr_digest"}))
        return 2
    if not isinstance(raw, list):
        print(json.dumps({"ok": False, "error": "fixture must be a list", "check": "fr_digest"}))
        return 2
    code, payload = check_rows(raw)
    print(json.dumps(payload, separators=(",", ":")))
    return code


if __name__ == "__main__":
    raise SystemExit(main())