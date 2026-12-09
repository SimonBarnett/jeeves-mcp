# FR #106 — fold `test-agent-skills.yml` without cloud-seat `workflow` scope

Cursor cloud shop seats (`{machine}-cloud1` / `{machine}-cloud2`) use the fleet
`config/github.token` OAuth credential. Without GitHub **`workflow`** scope, `git push` and
`gh api` **PUT** on `.github/workflows/**` return **403** (refusing OAuth App without workflow scope).

FR implementers **omit** workflow YAML from the PR tip. An operator credential with `workflow`
scope, or the GitHub **web editor** on the PR branch, lands the YAML before merge.

## File

`.github/workflows/test-agent-skills.yml`

## Typical fold (example: FR #93 / PR #96)

1. Add `.cursor/**` to both `paths` filters (`push` and `pull_request`).
2. Change the pytest step from:

   `python -m pytest tests/test_fr5_monitor_skills.py -q`

   to include new pins on the FR branch, e.g.:

   `python -m pytest tests/test_fr5_monitor_skills.py tests/test_fr93_cursor_skill_dag_mcp.py tests/test_fr93_ci_test_agent_skills_cursor_scope.py -q`

   FR #106 adds `tests/test_fr106_cloud_agents_workflow_scope.py`; extend the same line:

   `python -m pytest tests/test_fr5_monitor_skills.py tests/test_fr93_cursor_skill_dag_mcp.py tests/test_fr93_ci_test_agent_skills_cursor_scope.py tests/test_fr106_cloud_agents_workflow_scope.py -q`

   FR #172 adds `apps/mcp-host/**` and `tools/mcp_host_ui_pytest_pins.py` to both `paths` filters and extends the pytest step:

   `python -m pytest tests/test_fr5_monitor_skills.py tests/test_fr93_cursor_skill_dag_mcp.py tests/test_fr93_ci_test_agent_skills_cursor_scope.py tests/test_fr172_ci_test_agent_skills_mcp_host_scope.py $(python tools/mcp_host_ui_pytest_pins.py | tr '\n' ' ') -q`

3. Commit on the **same PR branch** (not from a cloud seat if push is blocked).

## Until the workflow runs full `tests/`

Keep `tests/test_fr76_ci_test_agent_skills_pytest_scope.py` and the
`JEEVES_MCP_FR76_CHILD` subprocess guard in `test_fr5_monitor_skills.py` (FR #76 / #97).

## References

- `AGENTS.md` — Cloud shop seats section (FR #106)
- `.grok/skills/bobiverse-jeeves-agent-fr-filing/SKILL.md` — filing playbook (FR #97)
- `SimonBarnett/bobiverse` `bob/docs/bob-ear.md` — fleet-wide cloud OAuth class (FR #11436)