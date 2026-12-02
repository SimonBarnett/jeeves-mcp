"""watch_build_jeeves classifies gitjobs.Ci rows without SQL."""
from __future__ import annotations

import json
import subprocess
import sys
from pathlib import Path

from watch_build_jeeves import _git_is_ancestor, classify

ROOT = Path(__file__).resolve().parents[1]
TOOL = ROOT / "tools" / "watch_build_jeeves.py"
WANT = "8aed2d428"


def test_queued_wanted_commit_is_not_installable():
    doc = classify(
        [{"UpdatedAtUtc": "2026-12-02T17:09:39", "Status": "queued", "Conclusion": "", "HeadSha": WANT + "534", "ExternalId": "46931211139"}],
        WANT,
    )
    assert doc["state"] == "queued"
    assert doc["install"] is False
    assert doc["run"] == "46931211139"


def test_success_on_same_commit_is_installable():
    doc = classify(
        [{"UpdatedAtUtc": "t", "Status": "completed", "Conclusion": "success", "HeadSha": WANT + "aaa", "ExternalId": "1"}],
        WANT,
    )
    assert doc["install"] is True
    assert doc["state"] == "success"


def test_git_is_ancestor_calls_merge_base(monkeypatch):
    calls: list[list[str]] = []

    def fake_run(argv, **kwargs):
        calls.append(list(argv))
        return subprocess.CompletedProcess(argv, 0, "", "")

    monkeypatch.setattr("watch_build_jeeves.subprocess.run", fake_run)
    assert _git_is_ancestor("abcdef0", "bbbbbbb0") is True
    assert calls[0][:4] == ["git", "merge-base", "--is-ancestor", "abcdef0"]


def test_success_on_descendant_is_installable(monkeypatch):
    def fake_ancestor(wanted: str, sha: str) -> bool:
        return sha == "abc" or sha.startswith(wanted)

    monkeypatch.setattr("watch_build_jeeves._git_is_ancestor", fake_ancestor)
    doc = classify(
        [{"UpdatedAtUtc": "t", "Status": "completed", "Conclusion": "success", "HeadSha": "abc", "ExternalId": "9"}],
        WANT,
    )
    assert doc["install"] is True
    assert doc["sha"] == "abc"


def test_other_commit_success_does_not_install():
    doc = classify(
        [
            {"UpdatedAtUtc": "2", "Status": "completed", "Conclusion": "success", "HeadSha": "9799f0510a94", "ExternalId": "8"},
            {"UpdatedAtUtc": "1", "Status": "queued", "Conclusion": "", "HeadSha": WANT, "ExternalId": "7"},
        ],
        WANT,
    )
    assert doc["install"] is False
    assert doc["state"] == "queued"
    assert doc["run"] == "7"


def test_failure_of_wanted_commit():
    doc = classify(
        [{"UpdatedAtUtc": "t", "Status": "completed", "Conclusion": "failure", "HeadSha": WANT, "ExternalId": "3"}],
        WANT,
    )
    assert doc["state"] == "failure"
    assert doc["install"] is False


def test_newer_failure_on_wanted_beats_older_descendant_success(monkeypatch):
    def fake_ancestor(wanted: str, sha: str) -> bool:
        return sha == "abc" or sha.startswith(wanted)

    monkeypatch.setattr("watch_build_jeeves._git_is_ancestor", fake_ancestor)
    doc = classify(
        [
            {"UpdatedAtUtc": "2", "Status": "completed", "Conclusion": "failure", "HeadSha": WANT, "ExternalId": "9"},
            {"UpdatedAtUtc": "1", "Status": "completed", "Conclusion": "success", "HeadSha": "abc", "ExternalId": "8"},
        ],
        WANT,
    )
    assert doc["state"] == "failure"
    assert doc["install"] is False
    assert doc["run"] == "9"


def test_newer_queued_on_wanted_beats_older_descendant_success(monkeypatch):
    def fake_ancestor(wanted: str, sha: str) -> bool:
        return sha == "abc" or sha.startswith(wanted)

    monkeypatch.setattr("watch_build_jeeves._git_is_ancestor", fake_ancestor)
    doc = classify(
        [
            {"UpdatedAtUtc": "2", "Status": "queued", "Conclusion": "", "HeadSha": WANT, "ExternalId": "9"},
            {"UpdatedAtUtc": "1", "Status": "completed", "Conclusion": "success", "HeadSha": "abc", "ExternalId": "8"},
        ],
        WANT,
    )
    assert doc["state"] == "queued"
    assert doc["install"] is False
    assert doc["run"] == "9"


def test_missing_commit():
    doc = classify([], WANT)
    assert doc["state"] == "missing"
    assert doc["install"] is False


def test_cli_fixture_exit_codes(tmp_path: Path):
    waiting = tmp_path / "wait.json"
    waiting.write_text(json.dumps([{"Status": "queued", "HeadSha": WANT, "ExternalId": "1"}]), encoding="utf-8")
    green = tmp_path / "green.json"
    green.write_text(
        json.dumps([{"Status": "completed", "Conclusion": "success", "HeadSha": WANT, "ExternalId": "2"}]),
        encoding="utf-8",
    )
    bad = subprocess.run([sys.executable, str(TOOL), "--sha", "ab", "--fixture", str(waiting)], capture_output=True, text=True)
    assert bad.returncode == 2
    wait = subprocess.run([sys.executable, str(TOOL), "--sha", WANT, "--fixture", str(waiting)], capture_output=True, text=True)
    assert wait.returncode == 1
    assert json.loads(wait.stdout)["state"] == "queued"
    ok = subprocess.run([sys.executable, str(TOOL), "--sha", WANT, "--fixture", str(green)], capture_output=True, text=True)
    assert ok.returncode == 0
    assert json.loads(ok.stdout)["install"] is True
