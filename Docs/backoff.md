# WHERE'S DAVE? · Session Handoff (backoff.md)

Last update **09.12.2026, end of session 3**. The next chat starts here: read this file, then `CLAUDE.md`, `Docs/production_pipeline.md`, `Docs/CALISMA_PLANI.md`, the living GDD `Docs/GDD/gdd.md`, and load the user-level skill `game-dev-workflow`.

**First thing to do in the next session:** ask the user (in Turkish) for two answers before writing code:
1. Phase 4 ✋: did the day clock / Esc pause / sunset loss feel right in play?
2. The **Dave evasion proposal** (`Docs/research/dave_evasion_report.md`, section 7 questions): layer A into Phases 7 + 10? layer B with the map scale-up (10b)? layer C only if time remains? map size for 10b?
Then continue with Phase 5 (unchanged by the proposal).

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

## 1b. Pending design proposal: "reverse xenomorph" Dave (09.12.2026, NOT yet approved)
- **User feedback:** Dave walks the obvious way, down the middle of the street, so he is too easy to find. The user asked for research on the Alien: Isolation xenomorph AI (director + alien, menace gauge, behaviour tree with unlockable behaviours, senses, vents/backstage) turned into an **evasion** system for Dave, which matters more once the map grows.
- **Report:** `Docs/research/dave_evasion_report.md` (Turkish, for the user; sources at the end). Summary of the proposal:
  - **A (MUST, ~1.75 d, fits inside existing phases):** A1 NavMesh area types + costs for the Dave agent (`Street` 6, `Sidewalk` 3, `Cover` 1, `CatPath` 0.8, values in `SO_DaveSettings`, `agent.SetAreaCost`) so he takes cover routes, plus a PlayMode "exposure" test (share of route time visible from the street < 30 %) → **Phase 7**. A2 `DaveSenses` (normal cone 12 m / 100°, peripheral 5 m / 220°, close 1.5 m / 360°, hearing run 10 m / walk 3 m / jump landing 5 m, raycast occlusion, awareness 0..1 with decay ≈ 0.2/s, states Unaware < 0.3 / Suspicious / Alert ≥ 0.6 / Spooked = 1, `SO_DaveSenses`) replacing the "run within 4 m → hide" rule; a Spooked Dave ignores the bowl → **Phase 10**. A3 `HideSpot` markers + scoring (far from player, out of sight, reachable first) + "peek" before leaving → **Phase 10**.
  - **B (SHOULD, ~1.5–2 d):** B1 `DaveDirector` (knows both positions but never tells Dave the player's position; "closeness gauge" rises when the player is near / sees Dave / follows fresh tracks; at the peak early in the day Dave slips into a cat shortcut, cooldown 25–40 s, max 2 escapes per stop visit; when the gauge stays low Dave stays longer, meows, shows himself, drops a track; Kaelen's minute-4 hint becomes a director job; day curve: energetic morning → tired Dave in the last 60 s, greenhouse rest score up for the finale; `SO_DaveDirector`). B2 cat shortcuts = Dave's "vents": `NavMeshLink` + `CatPath` area only for the Dave agent (under fences, wall tops, under balconies); invisible while inside, but bell / rustle sounds play from his real position and paw prints mark entries / exits → design the **10b** big map around this network (suggest ≥ 140 × 140 m).
  - **C (COULD, ~0.5–1 d, Phase 16):** learning Dave, unlocked only by the player's *successes*, never by failures (xenomorph fairness rule): more shortcuts vs. players who chase, ring-shaped avoidance of a camped stop for 60 s, bowl hunger threshold 0.5 → 0.6 vs. bowl spam. Cut right after the LLM dialogue.
  - Principles to keep: Dave never teleports and never "knows" the player's position; there is always something fair to follow (sounds, tracks, a visible tail); cozy = earned, not impossible (target first-try win rate ≈ 60–70 %).
- **Until the user approves:** do NOT change the GDD or the code for this. On approval: write the changes into `Docs/GDD/gdd.md` as [v1.1] + change-log rows (report section 4 lists exactly which GDD rows change), add the layers to the pipeline rows 7 / 10 / 10b / 16, add `SO_DaveSenses` / `SO_DaveDirector` to CALISMA_PLANI's SO list, and log the prompt.
- The current `RandomStopSelector` + shortest path is the Phase 3 placeholder; explain to the user that this is expected until Phase 7.

## 2. Next: Phase 5 (target 09.–10.12), Phase 6 gate (10.12)
- **Phase 5:** `Interactor` (2 m sphere check from `SO_PlayerSettings.interactionRange`, prompt event), `IInteractable`, `ClueObject`, `SO_Clue` × 12 (texts from the GDD clue list as placeholders until İlhan writes them), `Notebook` data model (clues with time + place, statements, guesses; no duplicates); tests. Clue timestamps come from `GameManager.Current.Clock`.
- Pipeline day plan: Phase 5 was due 09.12 with Phase 4; we are about half a day behind (the z-fighting fix and the research report were extra). Phase 6 gate target stays 10.12; if needed, keep Phase 5 lean (data model + tests, placeholder texts).
- Wrong guesses / win are reported to `GameManager.RegisterWrongGuess()` / `Win()` (Phase 10). The UI (Phase 9) listens only to GameManager events; `GameDebugOverlay` is the stand-in until then.
- Dave's `DaveBrain.SetStopSelector()` is where the Phase 7 Utility AI plugs in; `StartHide()` / `StartGoToBowl()` are the Phase 10 entry points.
- After every PlayMode run: reset `EditorSettings.enterPlayModeOptions` (debug.md Bug 1).

## 3. Open points to remember
- Phase 4 details worth knowing: `GameManager.Current` (static), `Clock.Advance(s)` for debug/tests, Esc only pauses where a GameManager exists (TestRange keeps the cursor toggle), the Phase 2 builder calls `GameSystemsBuilder.RewireIfPresent` after replacing the player, `RenderSettings.ambientIntensity` is driven by `DaySunLight` at runtime.
- GDD inconsistencies (CALISMA_PLANI.md section 6): greenhouse finale vs. dynamic Utility AI; how "he is here" guesses work; Isolde knows two stops; the GDD still says 6000.4.1f1. Bring them up when the matching phase starts (finale → phase 10/11, guesses → 9/10).
- İlhan writes the 12 clue texts and dialogue templates (GDD section 7 has sample lines); use placeholders until then.
- Unity dialog boxes (terms, upgrade prompts, Safe Mode) block MCP: ask the user to click them.
- GitHub Desktop still lists two missing "SignalBlackout" entries (folders deleted on purpose); harmless.

## 4. Tooling notes
- Shell: PowerShell 5.1 (no `&&`), Git Bash available. Python 3.12 (pymupdf installed). `uv` / `uvx` installed (WinGet).
- Unity editor: `C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe`. Batch mode needs the editor CLOSED for that project.
- MCP for Unity tools to use: `manage_script` / `create_script` (then `read_console` + wait `mcpforunity://editor/state` → `data.advice.ready_for_tools`), `manage_scene`, `manage_gameobject`, `manage_components`, `manage_scriptable_object`, `manage_prefabs`, `manage_probuilder` (needs the ProBuilder package — add it in Phase 2), `manage_camera` (screenshots), `run_tests` / `get_test_job`, `manage_packages`, `unity_reflect` / `unity_docs` to verify APIs (Cinemachine 6 / Input System 1.20 APIs differ from old tutorials).
- GDD text extract (for quick lookup) can be regenerated from `C:\Users\Administrator\Desktop\MetinGiriniz_Midterm_GDD.pdf` with pymupdf.
