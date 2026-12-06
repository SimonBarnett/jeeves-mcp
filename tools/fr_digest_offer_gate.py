"""FR #133 / FR #9304: fr-digest parents are go-gate charts, not implement seat jobs.

Mirrors ``common/scripts/gitclaim.py`` ``issue_skip_fr_reason`` for label ``fr-digest``
and line-anchored ``Kind: fr-digest``. Also treats ``Digest:`` titles and explicit
"not a job" digest bodies (jeeves-mcp #123 class) as non-offerable parents.
"""
from __future__ import annotations

import re
from typing import Iterable, Sequence

SKIP_FR_DIGEST_LABEL = "fr-digest"

FR_DIGEST_KIND_BODY_RE = re.compile(
    r"(?im)^\s*(?:\*\*)?Kind\s*:\s*fr-digest(?:\*\*)?\s*$"
)

DIGEST_TITLE_RE = re.compile(r"(?i)^digest:\s")

NOT_A_JOB_RE = re.compile(
    r"\bdo not implement this digest issue\b"
    r"|^\s*what:\s*parent chart\b.*\bnot a job\b",
    re.IGNORECASE | re.MULTILINE,
)


def issue_skip_fr_reason(
    *,
    title: str = "",
    body: str = "",
    labels: Sequence[str] | None = None,
) -> str | None:
    """Return a skip reason when the row must not offer as an implement FR."""
    labels_l = {str(x).strip().lower() for x in (labels or ()) if str(x).strip()}
    if SKIP_FR_DIGEST_LABEL in labels_l:
        return f"label:{SKIP_FR_DIGEST_LABEL}"

    title_s = (title or "").strip()
    body_s = body or ""

    if FR_DIGEST_KIND_BODY_RE.search(body_s):
        return "fr_digest_kind"

    if DIGEST_TITLE_RE.match(title_s) and (
        "not a job" in body_s.lower() or NOT_A_JOB_RE.search(body_s)
    ):
        return "digest_title_not_a_job"

    return None


def is_fr_digest_parent(
    *,
    title: str = "",
    body: str = "",
    labels: Iterable[str] | None = None,
) -> bool:
    return issue_skip_fr_reason(title=title, body=body, labels=tuple(labels or ())) is not None