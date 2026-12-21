# WHERE'S DAVE? · Session Handoff (backoff.md)

> **NEXT TASK (21.12.2026):** final submission. Follow `Docs/Delivery/FINAL_DELIVERY_PLAN.md`: what is missing, all steps, all criteria. Steps 1 (credits, Quit game) and 2 (neighbor mood, GDD v1.11) are done, and so are the documents of steps 6 and 7. The 1.1.0 build exists but its whole-day self test is open (step 3); then videos, zip and final check.

> **LATEST (21.12.2026):** `Docs/research/oyun_inceleme_raporu.md` lists every known problem with its fix. The user approved A, B and D, **one package per turn: report after each and wait for approval**. Packages A (GDD v1.8), B (GDD v1.9) and C (GDD v1.10) are done; D (delivery) is done too: release 1.0.0 was zipped to the user's Desktop (`WheresDave.zip`) and removed from `Builds/`; made with `Tools > Where's Dave > Build Windows Release`; check a build with `WhereIsDave.exe -screen-fullscreen 0 -autoplay <folder>` (report.txt, pictures). Remaining: a person plays and listens to the exe once, then submission. Balance bot: run `BalanceSimulation.PlayDays` by name, config `Temp/Sim/config.txt` (`name,honest,days,0.3,first seed`); keep the average `visibleShare` at or under 0.35. Park props: `Tools > Where's Dave > Build Park Decor` (also rebuilds hedges and NavMesh). F1 shows the developer overlays. `DaveDialogue/` is in Git LFS (3.5 GB). Commit to `main`, never push (the user pushes), no new build without approval.

## 18.12.2026 - Phase 17 Windows build delivered

- User approved deleting the previous Phase17 build and building into D:\Builds\UnityBuilds. The prior build was removed; the Windows release build succeeded at D:\Builds\UnityBuilds\WhereIsDave.exe (0 errors, 6 warnings). Title, Play transition, OTS and advancing clock verified in standalone. Standalone keyboard controls remain pending manual verification. See PHASE17_TEST.md.

## 18.12.2026 - OTS camera follow-up (archived)

- User requested a closer third-person over-the-shoulder camera and explicitly requires approval before starting any new build. The Windows build in Builds/Phase17 completed before cancellation and predates the OTS camera changes. The next build requires explicit user authorization.
- Camera settings and GDD v1.6 now describe a 3.2 m orbit, 54° vertical FOV, 0.65 m right shoulder offset and 12° starting pitch. Live Unity framing verified.

## 18.12.2026 - Phase 16 complete (archived)

- All 84 final automated tests passed and live console had zero errors. Evasion C is implemented and documented in GDD v1.5. The player visual now uses a Quaternius animated character. Kaelen hint no longer overlaps HUD or open panels. Twelve seeded route samples complete; human win-rate target remains pending.
- Build Windows release from MainMenu and ParkNeighborhoodPrototype, test real input and fullscreen transition, then package executable, living GDD, prompt log, credits and optional local LLM setup. Do not commit generated build binaries or unrelated ProjectSettings changes.
- User authorized per-phase commit and push without waiting.

## 18.12.2026 - Phase 15 complete, Phase 16 next (archived)

- Phase 15 verified all 76 tests, day lighting, greenhouse glow, twelve clue sparkle systems and Dave sleep Z particles. See PHASE15_TEST.md. Play Mode stopped. Existing local ProjectSettings changes are outside these commits.
- Next: Phase 16 balance and bug fixes, including approved optional evasion layer C if feasible; narrow development HUD hint overlap remains. Then Phase 17 Windows build and submission package.
- Per user instruction, commit and push completed phases to main without waiting, with screenshots and reports.

## 18.12.2026 - Phase 14 complete, Phase 15 next (archived)

- Active scene ParkNeighborhoodPrototype. The 2 animated Dave clips, 4 witness models, and 7 building exteriors passed all 76 tests. See PHASE14_TEST.md. Two external CC0 asset creators and glTFast were recorded in credits.md. Keep the original colliders and marker locations; the low-poly models are visual only.
- User authorized direct commits and pushes after each verified phase, then continue without waiting for approval while they are at school. Capture and report each phase.
- Next: Phase 15 day-cycle lighting, greenhouse glow, sleep Z particles and clue sparkle. Preserve the existing 480-second clock. Then Phase 16 balance and Phase 17 Windows build.

## 17.12.2026 - Phase 13 complete, Phase 14 next (archived)

### Where to resume

- Gameplay, menus and temporary audio are on GitHub main at `84acfeb`. Check git status and the active scene before editing. EditorSettings.asset and ProjectSettings.asset already showed local changes at handoff. Keep unrelated settings out of the next commit.
- Start at `Assets/_Project/Scenes/MainMenu.unity`, then Play opens `Assets/_Project/Scenes/ParkNeighborhoodPrototype.unity`. The park scene is the current playable layout. Neighborhood remains available for regression tests and DevGym for isolated checks.
- The approved park layout has six houses, the market, the greenhouse and a large central park. It has five stops, twelve clues, four witnesses and Kaelen's west-side door. Preserve the gameplay markers, NavMesh routes, cat passages and clue collision when swapping art. If a rebake is needed, use Tools / Where's Dave / Build Park Prototype Gameplay.
- Gameplay audio lives in `Assets/_Project/Resources/Audio` and is wired through `Assets/_Project/Scripts/Core/ParkAudio.cs`. The repeatable generator is `Tools/Generate-PlaceholderAudio.py`. The witness model is optional. `Tools/Start-DaveModel.ps1` starts the local service if installed, and offline dialogue still works without it.

### Verification and open checks

- Phase 13 passed 41 EditMode and 35 PlayMode tests. The accelerated park day started from MainMenu, walked to the photo, collected it, used the notebook and bowl, reached sunset after the full 480 in-game seconds, and restarted with the photo retained. Morning, evening and final-minute music were observed. A second live run supplied the sunset capture. The existing delivery test also passed.
- The user tried 32 checks before Phase 13 and reported no problems in the ones tried. The exact rows were not identified. Do not mark the remaining player checks as passed.
- Normal-speed sound balance, realism and pacing still need a human listen and playthrough. Phase 13 sources are synthesized placeholders. Kaelen's hint can overlap the debug HUD in a narrow Game view. The standalone fullscreen transition from Phase 12 also remains to be checked.
- Play Mode was stopped after verification. If Unity asks to reload a scene changed on disk, inspect whether there are unsaved editor edits before accepting. For a Unity Rendering Debugger overlay, focus Game and toggle it with left Ctrl + Backspace.

### Phase 14 starting point

Start with a shortlist of licensed low-poly assets for Dave, the neighbors and the park buildings. Favor a single coherent art family and record the source, license and attribution in `Docs/credits.md`. The user deferred model research until the art phase. Integrate Dave first and check scale, locomotion, visibility and interactions in the park and DevGym before replacing the rest. Leave Phase 15 lighting and particles, Phase 16 balance and fixes, and Phase 17 Windows submission build to their own phases.

Use Unity MCP for editor work. Ask before using desktop controls if MCP is unavailable. The user's workflow is direct main commits and pushes at completed phase boundaries, with screenshots and a test report.

[Phase 13 test report](PHASE13_TEST.md) · [Progress](PROGRESS.md) · [Production pipeline](production_pipeline.md) · [Credits](credits.md)

## Archived Phase 7 checkpoint

On main. Phase 6 verified and Phase 7 implemented. Test Runner passed 37 EditMode and 25 PlayMode cases after separating the flat speed test from level geometry, synchronizing physics and testing trails on a trip longer than the first one-metre walk. The 12-clue collision route still passes via the new gaps. Three fixed seeds produced three repeatable decision sequences.

Neighborhood street exposure is a distance-weighted constant-speed estimate across all 20 directed routes, not actual player sightings. Worst of five fixed street observers 22.66%, nearest street-axis point 27.30%. F1 > AI shows needs, scores, selected destination and low-score fallback. Debug camera shots were taken in Play Mode. Track inspection writes only the most recent observation separately from the twelve clues. Ask for player feedback on finding Dave and readability. Next is Phase 8 witness memory and LLM dialogue. Confirm model choice and budget before any paid usage.

## Archived Phase 5 implementation

Continue on main after the Phase 5 merge. The user prefers direct main development in subsequent phases. Send screenshots, results and a short hands-on checklist after each phase. Ask before using desktop controls if Unity MCP is unavailable.

All 36 EditMode and 22 PlayMode tests passed, including a collision-checked route through all twelve Neighborhood clues. Domain reload restored. Check prompt readability, bell volume, notebook and reset with the player. Next is Phase 6 prototype review, pending player feedback. Do not repeat the setup from earlier notes.

## Archived Phase 5 checkpoint

Resume on feature/interaction-clues, based on devpanel-gym at 9147b01. No push. Check git status and the active scene before work. Neighborhood had unsaved edits before this session. Do not overwrite them or stage unrelated ProjectSettings. The older handoff below is historical.

- Runtime Interactor installs on the player in DevGym, TestRange and Neighborhood. Twelve definitions in Resources/DaveClues use eight temporary prefabs. E inspects the nearest visible clue within the player setting (2 m). Tab shows temporary notes. Entries store ID, location, position and elapsed time. Statements and guesses have data APIs only.
- DevGym station 02 and F1 > Clues support range, radius, teleport, moving an existing clue to the player, collect all and reset. Reset restores original placements. Final journal UI and carry-over are later work.
- Verified via Unity MCP by invoking NotebookTests and driving ClueTests in all three scenes and DevPanelTests in both supported scenes. Virtual E input gave zero entries far away and one nearby. Tab, panel and radius reviewed. Play stopped, input focus policy restored, no final console errors. Full Test Runner regression suite was not run.
- Next: manual user playthrough in DevGym and TestRange, walk the Neighborhood route to check actual reachability, inspect prompt visibility and review placeholder text, models and bell cue. Run regression suite when safe, check domain reload settings, update living GDD and remove duplicated 16 Dec change-log rows in unrelated tables. Get user sign-off before Phase 6.

## Archived handoff - 09.12.2026

Last update **09.12.2026, end of session 3**. The next chat starts here: read this file, then `CLAUDE.md`, `Docs/production_pipeline.md`, `Docs/CALISMA_PLANI.md`, the living GDD `Docs/GDD/gdd.md`, and load the user-level skill `game-dev-workflow`.

**First thing to do in the next session:** start **Phase 5** (interaction + clues + notebook data), then the Phase 6 prototype gate. The user approved Phase 4 and decided the Dave evasion proposal on 09.12.2026 (section 1b). Nothing is waiting for an answer.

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
- **Phase 4 ✅** (user ✋ 09.12: "iyi gibi duruyor"): `SO_GameSettings`, `DayTimer`, `DayClock`, `DaySunLight`, `GameManager` (Esc pause, wrong guesses, win/lose, restart), `GameDebugOverlay`; object `GameSystems` in Neighborhood (menu Phase 4). EditMode 35/35, PlayMode 16/16.
- **Map scale-up (10b):** size decided **140 × 140 m** (user 09.12), done right after Phase 10 together with evasion layer B.
- **Git:** on `main`; committed locally. The user pushes.
- **MCP:** stdio, 127.0.0.1:6400. After a recompile the bridge can be away for a few seconds ("No Unity Editor instances found"): read `mcpforunity://editor/state` and retry.

## 1b. Approved design: "reverse xenomorph" Dave evasion (user decision 09.12.2026)
- **User feedback:** Dave walks the obvious way, down the middle of the street, so he is too easy to find. The user asked for research on the Alien: Isolation xenomorph AI (director + alien, menace gauge, behaviour tree with unlockable behaviours, senses, vents/backstage) turned into an **evasion** system for Dave, which matters more once the map grows.
- **Report:** `Docs/research/dave_evasion_report.md` (Turkish, for the user; sources at the end). Summary of the proposal:
  - **A (MUST, ~1.75 d, fits inside existing phases):** A1 NavMesh area types + costs for the Dave agent (`Street` 6, `Sidewalk` 3, `Cover` 1, `CatPath` 0.8, values in `SO_DaveSettings`, `agent.SetAreaCost`) so he takes cover routes, plus a PlayMode "exposure" test (share of route time visible from the street < 30 %) → **Phase 7**. A2 `DaveSenses` (normal cone 12 m / 100°, peripheral 5 m / 220°, close 1.5 m / 360°, hearing run 10 m / walk 3 m / jump landing 5 m, raycast occlusion, awareness 0..1 with decay ≈ 0.2/s, states Unaware < 0.3 / Suspicious / Alert ≥ 0.6 / Spooked = 1, `SO_DaveSenses`) replacing the "run within 4 m → hide" rule; a Spooked Dave ignores the bowl → **Phase 10**. A3 `HideSpot` markers + scoring (far from player, out of sight, reachable first) + "peek" before leaving → **Phase 10**.
  - **B (SHOULD, ~1.5–2 d):** B1 `DaveDirector` (knows both positions but never tells Dave the player's position; "closeness gauge" rises when the player is near / sees Dave / follows fresh tracks; at the peak early in the day Dave slips into a cat shortcut, cooldown 25–40 s, max 2 escapes per stop visit; when the gauge stays low Dave stays longer, meows, shows himself, drops a track; Kaelen's minute-4 hint becomes a director job; day curve: energetic morning → tired Dave in the last 60 s, greenhouse rest score up for the finale; `SO_DaveDirector`). B2 cat shortcuts = Dave's "vents": `NavMeshLink` + `CatPath` area only for the Dave agent (under fences, wall tops, under balconies); invisible while inside, but bell / rustle sounds play from his real position and paw prints mark entries / exits → design the **10b** big map around this network (suggest ≥ 140 × 140 m).
  - **C (COULD, ~0.5–1 d, Phase 16):** learning Dave, unlocked only by the player's *successes*, never by failures (xenomorph fairness rule): more shortcuts vs. players who chase, ring-shaped avoidance of a camped stop for 60 s, bowl hunger threshold 0.5 → 0.6 vs. bowl spam. Cut right after the LLM dialogue.
  - Principles to keep: Dave never teleports and never "knows" the player's position; there is always something fair to follow (sounds, tracks, a visible tail); cozy = earned, not impossible (target first-try win rate ≈ 60–70 %).
- **User decisions (09.12.2026):** (1) layer **A** goes into the phases: A1 in **Phase 7**, A2 + A3 in **Phase 10** (MUST). (2) layer **B** is built **together with the big map in Phase 10b** (planned, part of 10b). (3) layer **C** stays "if time remains" but with **high priority**: it is the **last** item on the OPTIONAL cut list (cut only if everything else is already cut), slot = Phase 16. (4) map size **140 × 140 m** (≥ the report's suggestion).
- **Already written into the docs (09.12):** living GDD `Docs/GDD/gdd.md` (new section 5.1b, rows Run / Jump / Food bowl / Hide / Walk / fallbacks / world size / MoSCoW / cut order, change log), pipeline rows 7 / 10 / 10b / 16 + cut list + day schedule (shifted, see below), CALISMA_PLANI SO list (`SO_DaveSenses`, `SO_DaveDirector`), report status "approved".
- **How to build it (keep this order):** A1 when writing the Utility AI (area types are a NavMesh bake setting: add them in `NeighborhoodBuilder` + `EnsureDaveAgentType`, costs applied on the Dave agent from `SO_DaveSettings`; the exposure test samples Dave's route against rays from the street axis). A2 / A3 replace the `StartHide()` stub in Phase 10 (`DaveSenses` updates every 0.1–0.2 s, not every frame). B in 10b: build the new layout and the cat-shortcut network in the same builder pass, then `DaveDirector` (never passes the player position to `DaveBrain`).
- The current `RandomStopSelector` + shortest path is the Phase 3 placeholder; explain to the user that this is expected until Phase 7.

## 2. Next: Phase 5 (target 09.–10.12), Phase 6 gate (10.12)
- **Phase 5:** `Interactor` (2 m sphere check from `SO_PlayerSettings.interactionRange`, prompt event), `IInteractable`, `ClueObject`, `SO_Clue` × 12 (texts from the GDD clue list as placeholders until İlhan writes them), `Notebook` data model (clues with time + place, statements, guesses; no duplicates); tests. Clue timestamps come from `GameManager.Current.Clock`.
- Pipeline day plan (updated 09.12): 10.12 Phase 5 + 6 gate → 11–12.12 Phase 7 (+A1) → 13.12 Phase 8 → 14–15.12 Phase 9 → 16.12 Phase 10 (+A2, A3) → **17.12 Phase 10b (140 × 140 m) + layer B** → 18.12 Phases 11 + 12 → 19.12 Phases 13 + 14 → 20.12 Phases 15 + 16 (+C if time) → 21.12 Phase 17 build → 22.12 buffer. We are ~half a day behind; keep Phase 5 lean if needed (data model + tests, placeholder texts).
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
