# Where's Dave? · Codex project guide

Work in Turkish with the user. Explain the plan, report meaningful progress and distinguish tested behavior from design goals. Keep code and new technical documents in English.

## Start each session
1. Read Docs/backoff.md, Docs/production_pipeline.md, Docs/CALISMA_PLANI.md and Docs/GDD/gdd.md. Check Docs/PROGRESS.md and git status before editing.
2. For dialogue work read [LLM rules](Docs/LLM_RULES.md). Phase 8 includes runtime LLM dialogue with an offline fallback. This supersedes the optional scope in the original PDF.
3. Check the active project and scene through Unity MCP. Use the shell and MCP for routine tasks. Ask before taking control of the desktop.
4. Work one phase at a time. Run its verification checks and get player feedback before advancing. Track changes in Docs/PROGRESS.md and the pipeline. Record design changes in the living GDD and its change log. Preserve the submitted PDF.

## Implementation
- Unity 6000.6.12f1, URP, Input System, Cinemachine and AI Navigation. The gameplay scene is Assets/_Project/Scenes/Neighborhood.unity.
- Keep project assets under Assets/_Project and imported packages under Assets/ThirdParty. Use PascalCase, PF_ prefabs and SO_ assets. Store tunable values in ScriptableObjects.
- Read InputSystem.actions using ProjectInfo names. Use WhereIsDave.EditorTools for editor code. Qualify WhereIsDave.Player.PlayerSettings when UnityEditor is imported.
- UIManager listens to GameManager events. Prepare a UI handoff list for Özgür during Phase 9.
- Run relevant EditMode and PlayMode tests. Check the console and ProjectSettings/EditorSettings.asset after PlayMode for unintended domain reload changes. Leave Play Mode stopped. Keep captures in Temp/Captures.
- Document bugs in Docs/debug.md, attribution in Docs/credits.md and AI assistance in Docs/prompt_log.md. Start assisted scripts with an accurate AI disclosure. Never claim human review before it happens.
- Review diffs and commit only the intended files on main after a verified step. Preserve unrelated changes. The user handles pushes. Never commit secrets or embed provider keys in builds.
