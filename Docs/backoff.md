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

## 1. Current state (08.12.2026, end of session 2)
- **Project:** `C:\Users\Administrator\Where is Dave`, Unity **6000.6.12f1**, URP 17.6, Input System 1.20.1, AI Navigation 2.0.17, Cinemachine 6.6, Timeline 6.6, uGUI 2.6, Test Framework 1.8, MCP for Unity 10.3.0.
- **Phase 0 built** (tracker row 0 = 🔄, waiting for the user's ✋): `_Project` folder layout, scenes `MainMenu`/`Neighborhood`/`TestRange` (Build Settings 0/1/2), asmdefs `WhereIsDave.Runtime`/`.Editor`/`.Tests.EditMode`/`.Tests.PlayMode`, `_Project/Input/IA_Player.inputactions` = project-wide actions (read actions by name via `InputSystem.actions`; names in `WhereIsDave.Core.ProjectInfo`), smoke tests EditMode 8/8 + PlayMode 3/3, console 0. Docs `PROGRESS.md`, `debug.md`, `credits.md`, `prompt_log.md` created.
- **Leftover:** template `Assets/Scenes/SampleScene.unity` (delete refused by the agent permission system; not in Build Settings; the user deletes it).
- **Git:** on `main`; Phase 0 committed locally. The user pushes.
- **MCP:** working (stdio, 127.0.0.1:6400).

## 2. Next: Phase 1 (after the user's ✋ on Phase 0)
- `SO_PlayerSettings` (walk 3.5, run 6 m/s, turn speed, interaction 2 m, camera distance 4 m, mouse sensitivity).
- `PlayerInputReader` (reads `InputSystem.actions` map `Player` by the names in `ProjectInfo`, raises C# events) + `PlayerController` (CharacterController, camera-relative move, gravity).
- `PF_Player` capsule; `CinemachineCamera` + `CinemachineOrbitalFollow` + `CinemachineRotationComposer` (verify the Cinemachine 6 API with `unity_reflect` first).
- PlayMode tests: speed after 1 s of input ≈ walk / run; no input → no movement (drive input through the Input System test fixture or a fake input source).
- After every PlayMode run: check `git diff ProjectSettings/EditorSettings.asset` (see debug.md Bug 1).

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
