# WHERE'S DAVE? · Session Handoff (backoff.md)

Written 08.12.2026 at the end of the setup session. The next chat starts here: read this file, then `CLAUDE.md`, `Docs/production_pipeline.md`, `Docs/CALISMA_PLANI.md`, and load the user-level skill `game-dev-workflow`.

## 0. Hard rules (user + skill + CLAUDE.md)
1. **Turkish only towards the user**, including short status lines between tool calls. English only in docs, code, asset names, logs.
2. Announce the step plan first; report each step. End report: done / verified (how) / NOT verified / files changed / how to test / known issues / next step.
3. One pipeline phase at a time; never change things outside the current phase. After each phase's Verification Gate the user plays and confirms ✋ before the next phase.
4. **Git:** commit directly to `main` from the shell after every working step (message file UTF-8 without BOM, `git commit -F`, attribution lines from the session reminder). **Never push** — the user pushes. Say "push sende" in the report.
5. **No desktop takeover** (computer use) for routine work. Use the shell + Unity MCP. If something needs a UI click (e.g. accepting a dialog), ask the user.
6. We (İlhan + Claude) build the **whole game**, all GDD roles. Özgür may make some UIs later → at the UI phase (9) prepare a list of the UI pieces he needs.
7. Data-driven: every tunable number in a ScriptableObject (`SO_*`). No magic numbers in DaveBrain, NpcWitness, Notebook.
8. **Course AI disclosure:** every AI-assisted C# file starts with a comment saying so (e.g. `// AI-assisted: written with Claude (Opus 5.5), reviewed by the team.`); prompts / results go into `Docs/prompt_log.md`; every line must be explainable by a team member.
9. Before handing over: test runners off, debug-only values restored, scene saved, Play mode stopped, console 0 errors.
10. Docs stay in sync: any change to something built or decided updates `CALISMA_PLANI.md` / pipeline / other MD docs in the same task. Fill docs COMPLETELY.

## 0b. Deadline
**Final submission 22.12.2026** (user, 08.12.2026). Day-by-day plan and the MUST / OPTIONAL cut list: `production_pipeline.md` → DEADLINE SCHEDULE. Cut OPTIONAL first, never MUST.

## 1. Current state (09.12.2026, session 3)
- **Project:** `C:\Users\Administrator\Where is Dave`, Unity **6000.6.12f1**, URP 17.6, Input System 1.20.1, AI Navigation 2.0.17, Cinemachine 6.6, Test Framework 1.8, MCP for Unity 10.3.0.
- **Phases 0, 1, 2 ✅.** Jump added (Space, 1 m). Living GDD: `Docs/GDD/gdd.md` (update it with every design change; change log at the top).
- **Phase 3 ✅** (user ✋ 09.12): `SO_DaveSettings`, `DaveBrain` (Decide / Walk / Activity; Hide + GoToBowl stubs), `IStopSelector` + `RandomStopSelector`, `DaveDebugOverlay`, `PF_Dave` in Neighborhood. Z-fighting at all greybox joins fixed (debug.md Bug 3); `ZFightingTests` + menu `Tools > Where's Dave > Check Coplanar Faces` guard every future builder change. EditMode 28/28, PlayMode 11/11, console 0.
- **Phase 4 built** (tracker row 4 = 🔄, waiting for the user's ✋): `SO_GameSettings`, `DayTimer`, `DayClock`, `DaySunLight`, `GameManager` (Esc pause, wrong guesses, win/lose, restart), `GameDebugOverlay`; object `GameSystems` in Neighborhood (menu Phase 4). EditMode 35/35, PlayMode 16/16.
- **Postponed by the user:** map scale-up → pipeline row 10b (after Phase 10; ask for the size).
- **Git:** on `main`; committed locally. The user pushes.
- **MCP:** stdio, 127.0.0.1:6400. After a recompile the bridge can be away for a few seconds ("No Unity Editor instances found"): read `mcpforunity://editor/state` and retry.

## 2. Next: Phase 5 (target 09.–10.12), Phase 6 gate (10.12)
- **Phase 5:** `Interactor` (2 m sphere check from `SO_PlayerSettings.interactionRange`, prompt event), `IInteractable`, `ClueObject`, `SO_Clue` × 12 (texts from the GDD clue list as placeholders until İlhan writes them), `Notebook` data model (clues with time + place, statements, guesses; no duplicates); tests. Clue timestamps come from `GameManager.Current.Clock`.
- Wrong guesses / win are reported to `GameManager.RegisterWrongGuess()` / `Win()` (Phase 10). The UI (Phase 9) listens only to GameManager events; `GameDebugOverlay` is the stand-in until then.
- Dave's `DaveBrain.SetStopSelector()` is where the Phase 7 Utility AI plugs in; `StartHide()` / `StartGoToBowl()` are the Phase 10 entry points.
- After every PlayMode run: reset `EditorSettings.enterPlayModeOptions` (debug.md Bug 1).

## 3. Open points to remember
- GDD inconsistencies (CALISMA_PLANI.md section 6): greenhouse finale vs. dynamic Utility AI; how "he is here" guesses work; Isolde knows two stops; the GDD still says 6000.4.1f1. Bring them up when the matching phase starts (finale → phase 10/11, guesses → 9/10).
- İlhan writes the 12 clue texts and dialogue templates (GDD section 7 has sample lines); use placeholders until then.
- Unity dialog boxes (terms, upgrade prompts, Safe Mode) block MCP: ask the user to click them.
- GitHub Desktop still lists two missing "SignalBlackout" entries (folders deleted on purpose); harmless.

## 4. Tooling notes
- Shell: PowerShell 5.1 (no `&&`), Git Bash available. Python 3.12 (pymupdf installed). `uv` / `uvx` installed (WinGet).
- Unity editor: `C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe`. Batch mode needs the editor CLOSED for that project.
- MCP for Unity tools to use: `manage_script` / `create_script` (then `read_console` + wait `mcpforunity://editor/state` → `data.advice.ready_for_tools`), `manage_scene`, `manage_gameobject`, `manage_components`, `manage_scriptable_object`, `manage_prefabs`, `manage_probuilder` (needs the ProBuilder package — add it in Phase 2), `manage_camera` (screenshots), `run_tests` / `get_test_job`, `manage_packages`, `unity_reflect` / `unity_docs` to verify APIs (Cinemachine 6 / Input System 1.20 APIs differ from old tutorials).
- GDD text extract (for quick lookup) can be regenerated from `C:\Users\Administrator\Desktop\MetinGiriniz_Midterm_GDD.pdf` with pymupdf.
