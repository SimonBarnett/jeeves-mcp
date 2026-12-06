"""FR #133: fr-digest digest parents must not be implement seat jobs."""
from __future__ import annotations

import json
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
TOOLS = ROOT / "tools"
if str(TOOLS) not in sys.path:
    sys.path.insert(0, str(TOOLS))

from fr_digest_offer_gate import issue_skip_fr_reason, is_fr_digest_parent  # noqa: E402

ISSUE_123_BODY = """Depends-on: (none)

What: Parent chart for the Jeeves agent launch update. Not a job.

Suggested fix: land A, B, and C as separate PRs. Do not implement this digest issue.
"""

ISSUE_123_TITLE = "Digest: Jeeves agent launch — .NET host, webhook settings, console"


def test_fr133_label_fr_digest_skipped():
    why = issue_skip_fr_reason(
        title=ISSUE_123_TITLE,
        body=ISSUE_123_BODY,
        labels=("feature-request", "fr-digest", "hold"),
    )
    assert why == "label:fr-digest"
    assert is_fr_digest_parent(
        title=ISSUE_123_TITLE, body=ISSUE_123_BODY, labels=("fr-digest",)
    )


def test_fr133_product_child_fr_still_offerable():
    assert (
        issue_skip_fr_reason(
            title="FR: Jeeves agent seat host is .NET, not node",
            body="Depends-on: #124\n\nImplement seat host.\n",
            labels=("feature-request",),
        )
        is None
    )


def test_fr133_kind_body_without_label():
    body = "Kind: fr-digest\n\nNot an implementation ticket.\n"
    assert issue_skip_fr_reason(title="Digest: batch", body=body, labels=()) == "fr_digest_kind"


def test_fr133_monitor_fixture_finding_exit_1(tmp_path: Path):
    fixture = tmp_path / "rows.json"
    fixture.write_text(
        json.dumps(
            [
                {
                    "repo": "SimonBarnett/jeeves-mcp",
                    "number": 123,
                    "state": "assigned",
                    "title": ISSUE_123_TITLE,
                    "body": ISSUE_123_BODY,
                    "labels": ["feature-request", "fr-digest", "hold"],
                }
            ]
        ),
        encoding="utf-8",
    )
    proc = subprocess.run(
        [
            sys.executable,
            str(TOOLS / "monitor" / "fr_digest.py"),
            "--fixture",
            str(fixture),
        ],
        capture_output=True,
        text=True,
        cwd=ROOT,
        check=False,
    )
    assert proc.returncode == 1
    payload = json.loads(proc.stdout.strip())
    assert payload["ok"] is False
    assert payload["findings"][0]["number"] == 123