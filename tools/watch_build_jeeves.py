#!/usr/bin/env python3
"""Read gitjobs.Ci for one workflow and say if the wanted commit is green.

Exit 0 when a completed success row contains the wanted commit.
Exit 1 when that commit is queued, in progress, failed, or not recorded.
Exit 2 when the row source cannot be read.

One JSON object on stdout. No secrets.
"""
from __future__ import annotations

import argparse
import json
import os
import subprocess
import sys
from pathlib import Path
from typing import Any, Callable, Iterable, Mapping

Row = Mapping[str, Any]
Contains = Callable[[str, str], bool]


def _sha(row: Row) -> str:
    return str(row.get("HeadSha") or row.get("head_sha") or "").strip().lower()


def _status(row: Row) -> str:
    return str(row.get("Status") or row.get("status") or "").strip().lower()


def _conclusion(row: Row) -> str:
    return str(row.get("Conclusion") or row.get("conclusion") or "").strip().lower()


def _run(row: Row) -> str:
    return str(row.get("ExternalId") or row.get("external_id") or "").strip()


def _when(row: Row) -> str:
    return str(row.get("UpdatedAtUtc") or row.get("updated_at") or "")


def _own(wanted: str, sha: str) -> bool:
    return bool(wanted) and sha.startswith(wanted)


def _default_git_dir() -> str | None:
    for raw in (os.environ.get("JEEVES_BUILD_GIT_DIR"), r"C:\ai\bobiverse"):
        if not raw:
            continue
        root = Path(raw)
        if (root / ".git").exists():
            return str(root)
    return None


def _git_ancestor(wanted: str, head: str, git_dir: str) -> bool:
    if _own(wanted, head):
        return True
    if len(head) < 7:
        return False
    proc = subprocess.run(
        ["git", "-C", git_dir, "merge-base", "--is-ancestor", wanted, head],
        capture_output=True,
        text=True,
        timeout=20,
    )
    return proc.returncode == 0


def contains_wanted(wanted: str, git_dir: str | None) -> Contains:
    root = git_dir or _default_git_dir()
    if root:
        return lambda _want, sha: _git_ancestor(wanted, sha, root)
    return lambda _want, sha: _own(wanted, sha)


def classify(rows: Iterable[Row], wanted: str, contains: Contains | None = None) -> dict:
    """Newest matching row wins. Success on a descendant counts; failure does not."""
    needle = wanted.strip().lower()
    if len(needle) < 7:
        raise ValueError("wanted sha must be at least 7 hex characters")
    ordered = sorted(list(rows), key=_when, reverse=True)
    holds = contains or (lambda _want, sha: _own(needle, sha))

    for row in ordered:
        sha = _sha(row)
        if _status(row) == "completed" and _conclusion(row) == "success" and holds(needle, sha):
            return _doc("success", row, needle, install=True)

    for row in ordered:
        if _own(needle, _sha(row)):
            status = _status(row)
            conclusion = _conclusion(row)
            if status == "completed" and conclusion in ("failure", "cancelled", "timed_out"):
                state = "failure" if conclusion == "failure" else conclusion
            elif status in ("queued", "in_progress", "waiting", "pending", "requested"):
                state = status
            elif status == "completed" and conclusion == "success":
                state = "success"
                return _doc(state, row, needle, install=True)
            else:
                state = status or "unknown"
            return _doc(state, row, needle, install=False)

    return {
        "state": "missing",
        "install": False,
        "wanted": needle,
        "sha": "",
        "run": "",
        "status": "",
        "conclusion": "",
    }


def _doc(state: str, row: Row, wanted: str, *, install: bool) -> dict:
    return {
        "state": state,
        "install": install,
        "wanted": wanted,
        "sha": _sha(row),
        "run": _run(row),
        "status": _status(row),
        "conclusion": _conclusion(row),
    }


def load_fixture(path: str) -> list[dict]:
    data = json.loads(open(path, encoding="utf-8").read())
    if isinstance(data, dict):
        data = data.get("rows") or []
    if not isinstance(data, list):
        raise ValueError("fixture must be a list of Ci rows")
    return data


def fetch_sql(repo: str, workflow: str) -> list[dict]:
    import pyodbc

    cs = r"DRIVER={SQL Server};SERVER=WALRUS\BOB;DATABASE=git;Trusted_Connection=yes;"
    cn = pyodbc.connect(cs, timeout=8)
    cur = cn.cursor()
    cur.execute(
        """
        SELECT c.UpdatedAtUtc, c.Status, c.Conclusion, c.HeadSha, c.ExternalId
        FROM gitjobs.Ci c
        JOIN gitjobs.Repo r ON r.RepoId = c.RepoId
        WHERE r.Name = ? AND c.Source = ? AND c.Name = ?
        ORDER BY c.UpdatedAtUtc DESC
        """,
        repo,
        "workflow_run",
        workflow,
    )
    cols = ["UpdatedAtUtc", "Status", "Conclusion", "HeadSha", "ExternalId"]
    return [dict(zip(cols, row)) for row in cur.fetchall()]


def main(argv: list[str] | None = None) -> int:
    p = argparse.ArgumentParser(description="Classify a build-jeeves row in gitjobs.Ci")
    p.add_argument("--sha", required=True, help="wanted commit prefix (7+ hex)")
    p.add_argument("--workflow", default="build-jeeves")
    p.add_argument("--repo", default="SimonBarnett/bobiverse")
    p.add_argument("--fixture", help="JSON rows instead of SQL")
    p.add_argument("--git-dir", help="product clone for merge-base --is-ancestor (else JEEVES_BUILD_GIT_DIR)")
    args = p.parse_args(argv)
    try:
        rows = load_fixture(args.fixture) if args.fixture else fetch_sql(args.repo, args.workflow)
        holds = contains_wanted(args.sha, args.git_dir)
        doc = classify(rows, args.sha, holds)
    except Exception as exc:  # noqa: BLE001
        print(json.dumps({"state": "error", "install": False, "error": type(exc).__name__}))
        return 2
    print(json.dumps(doc, default=str))
    return 0 if doc.get("install") else 1


if __name__ == "__main__":
    sys.exit(main())
