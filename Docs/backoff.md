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

## 1. Current state (08.12.2026, end of session 2)
- **Project:** `C:\Users\Administrator\Where is Dave`, Unity **6000.6.12f1**, URP 17.6, Input System 1.20.1, AI Navigation 2.0.17, Cinemachine 6.6, Test Framework 1.8, MCP for Unity 10.3.0.
- **Phase 0 ✅, Phase 1 ✅** (player + camera; pitch 32° after user feedback, debug.md Bug 2).
- **Phase 2 built** (tracker row 2 = 🔄, waiting for the user's ✋ walking the map): Neighborhood greybox from the GDD sketch, 5 `SO_Stop`, `StopMarker`, `LevelAnchor`, Dave NavMesh agent type + baked NavMesh, player rig with deoccluder. Rebuild with `Tools > Where's Dave > Phase 2 > Build Neighborhood Greybox + NavMesh`. Coordinates: `Docs/level-design.md`. EditMode 20/20, PlayMode 7/7, console 0.
- **Git:** on `main`; committed locally. The user pushes.
- **MCP:** stdio, 127.0.0.1:6400. After a recompile the bridge can be away for a few seconds ("No Unity Editor instances found"): read `mcpforunity://editor/state` and retry.

## 2. Next: Phase 3 + Phase 4 (target 09.12.2026)
- **Phase 3 Dave placeholder:** `SO_DaveSettings` (decide 2 s, activity 20–40 s, walk/run speeds, hide distance 4 m / 15 s, stuck 60 s, arrival radius), `DaveBrain` FSM skeleton (Decide → Walk → Activity; Hide / GoToBowl stubs) using `NavMeshAgent` with agent type "Dave" (`NeighborhoodBuilder.FindDaveAgentTypeId()`), random stop for now from `StopMarker.Active`; orange capsule `PF_Dave`; debug overlay (state, target, needs); PlayMode test with a short-timing SO instance.
- **Phase 4:** `GameManager` (Playing / Paused / Won / Lost, C# events), `DayClock` (480 s, warnings 240 s and last 60 s, stops on pause), `SO_GameSettings`, sun rotation + colour #8EC5FC → #F6A56B; EditMode test with a fake time source.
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
