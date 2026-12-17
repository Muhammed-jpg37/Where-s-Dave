# WHERE'S DAVE? · Production Pipeline (State Machine)

**Canonical design source:** the midterm GDD (`MetinGiriniz_Midterm_GDD.pdf`) and its summary `Docs/CALISMA_PLANI.md`. This file is the **order of operations**: small phases, in order, each with a hard check before the next one starts.

**How to use this file:** each Phase is a node in a state machine. A phase may not start until its `Depends on` phases are `DONE`. Every phase ends with a **Verification Gate**: automated tests (Unity Test Framework, run through MCP `run_tests`) + a console check (0 errors) + a screenshot where the result is visual, then the user plays it and confirms ✋. Never build UI before the gameplay it shows. Never build the real level before its mechanics work in the test scene.

**Legend:** `[C#]` script · `[SO]` ScriptableObject data · `[SCENE]` scene / prefab work · `[UI]` interface · `[ART]` assets · `[AUDIO]` sound · `[TEST]` automated test · `⚠️` risk / decision

---

## MACRO-STAGE MAP
```
STAGE 1: PROTOTYPE          STAGE 2: FULL GAME              STAGE 3: POLISH
(core loop, greybox)        (all systems + content)         (art, feel, build)
Phases 0-6                  Phases 7-13                     Phases 14-17
      |                            |                              |
 [PROTOTYPE GATE] ----> [AI GATE: Week 11] ----> [CONTENT GATE] ----> [FINAL BUILD: Week 14]
```
- **Stage 1 goal:** in a greybox neighborhood the player walks with a third-person camera, a capsule Dave walks between the 5 stops on the NavMesh, the day timer runs out, clues can be inspected into a notebook data list.
- **Stage 2 goal:** full Utility AI, witness memory + templated dialogue, notebook / HUD / dialogue UI, guesses, food bowl, hiding, follow-to-Kaelen win, all fallbacks, menus, sound.
- **Stage 3 goal:** licensed low-poly art, day-light cycle and effects, balance from playtests, packaged Windows build.

---

## DEADLINE SCHEDULE (user decision 08.12.2026: final submission **22.12.2026**)
14 days for phases 2–17. Two small phases per day in Stage 1; one day = one gate where possible. If a day slips, cut from the OPTIONAL list below, never from MUST.

| Date | Target | Gate |
| :-- | :-- | :-- |
| 08.12 (Tue) | Phase 1 camera fix, **Phase 2** greybox + NavMesh | ✋ walk the map |
| 09.12 (Wed) | **Phase 3** Dave placeholder FSM, **Phase 4** GameManager + DayClock | ✋ Dave walks, day ends |
| 10.12 (Thu) | **Phase 5** interaction + clues + notebook data, **Phase 6** 🏁 prototype gate | ✋ prototype sign-off |
| 11.12–12.12 | **Phase 7** Utility AI (needs, scoring, tracks, signals) + **evasion A1** cover routes (NavMesh area costs) | ✋ AI gate |
| 13.12 (Sun) | **Phase 8** witness memory + templated dialogue | ✋ |
| 14.12–15.12 | **Phase 9** HUD, notebook UI, dialogue UI (+ UI list for Özgür) | ✋ |
| 16.12 (Wed) | **Phase 10** guesses, bowl, follow, win / lose + **evasion A2/A3** (senses, awareness, hide spots) | ✋ full loop |
| 17.12 (Thu) | **Phase 10b** map scale-up to **140 × 140 m** + **evasion layer B** (DaveDirector, cat shortcuts) | ✋ Dave hard to spot, still winnable |
| 18.12 (Fri) | **Phase 11** fallbacks + Kaelen hints + restart, **Phase 12** menus | ✋ |
| 19.12 (Sat) | **Phase 13** 🏁 content gate (placeholder sound/music, first playtest), **Phase 14** art (one low-poly pack family) | ✋ playtest notes |
| 20.12 (Sun) | **Phase 15** light + minimal FX, **Phase 16** balance (SO values) + bug fixing (+ **evasion C** if time) | ✋ playtest 2 |
| 21.12 (Mon) | **Phase 17** 🏁 Windows build + submission package (build, prompt log, credits, GDD) | ✋ exe tested |
| 22.12 (Tue) | Buffer + submission | |

**MUST (never cut):** player + camera; neighborhood with 5 stops + NavMesh; Dave Utility AI (needs, scoring, activity) with debug view; runtime LLM dialogue with offline fallback, 4 neighbors with witness memory + reliability rules + templated dialogue; clues + notebook (clues, statements, guesses); HUD (sun clock, paws, prompt); guesses (3 wrong = lose), day timer loss, food bowl, follow to Kaelen = win; fallbacks (no path, low scores, stuck); restart keeping notebook; main / pause / game over / win screens; **Dave evasion layer A** (cover routes, senses + awareness, hide spots; decided 09.12.2026); Windows build; `prompt_log.md`, `credits.md`, AI comments in every script.
**OPTIONAL (cut in this order):** Effekseer FX (use Particle System) → material-maker textures → meshoptimizer LOD → 4 Dave animations (keep 2) → gamepad polish → settings menu extras (keep volume + mouse) → Kaelen minute-4 hint polish → tracks aging visuals → day-cycle color polish → **learning Dave (evasion layer C, high priority: cut last)**. Evasion layer B is part of Phase 10b, not on this list.

Development workflow · Use [DevGym and the F1 panel](DEV_PANEL.md) to test new features before Neighborhood integration.

## PROGRESS TRACKER
Status: `⬜ NOT STARTED` · `🔄 IN PROGRESS` · `✅ DONE` · `⏸️ BLOCKED`. When resuming, start from the first row that is not `✅`.

| # | Phase | Stage | Status | Last update | Notes |
| :-- | :-- | :-- | :-- | :-- | :-- |
| 0 | Project skeleton, test scene, docs, test framework | 1 | ✅ DONE | 08.12.2026 | EditMode 8/8, PlayMode 3/3, console 0. User ✋ ("Faz 1'e geç"); SampleScene deleted by the user. |
| 1 | Player movement + third-person camera | 1 | ✅ DONE | 08.12.2026 | EditMode 11/11, PlayMode 7/7 (walk 3.50, run 6.00 m/s). Camera pitch 32° after user feedback (debug.md Bug 2). |
| 2 | Greybox neighborhood + NavMesh | 1 | ✅ DONE | 08.12.2026 | Built (primitives, no ProBuilder); 5 SO_Stop, Dave agent, NavMesh: 15/15 paths complete; EditMode 20/20, PlayMode 7/7, console 0; top-down + player screenshots. User ✋ 08.12.2026: OK for testing mechanics, but too small → Phase 10b. |
| 3 | Dave placeholder: stops + NavMesh walking + simple FSM | 1 | ✅ DONE | 09.12.2026 | Built: SO_DaveSettings, DaveBrain (Decide/Walk/Activity; Hide/GoToBowl stubs), IStopSelector + RandomStopSelector, DaveDebugOverlay, PF_Dave in Neighborhood. User ✋ 09.12 (Dave roams correctly, jump feels good). Also fixed z-fighting at all greybox joins (debug.md Bug 3, `ZFightingTests`). EditMode 28/28, PlayMode 11/11. |
| 4 | GameManager + DayClock (480 s, sun, warnings, lose by time) | 1 | ✅ DONE | 09.12.2026 | Built: SO_GameSettings, DayTimer (pure C#), DayClock, DaySunLight, GameManager (Playing/Paused/Won/Lost, Esc pause, wrong guesses, win/lose events, restart), GameDebugOverlay (+60 s / wrong guess / win buttons in pause), menu Phase 4. EditMode 35/35, PlayMode 16/16, screenshots morning / evening / sunset. User ✋ 09.12 ("iyi gibi duruyor"). |
| 5 | Interaction + clues + notebook data | 1 | IMPLEMENTED | 17.12.2026 | 36 EditMode + 22 PlayMode passed. Player review pending. |
| 6 | 🏁 Prototype gate | 1 | VERIFIED | 17.12.2026 | MCP gameplay check. User authorised Phase 7. |
| 7 | Dave Utility AI (needs, scoring, tracks, activity signals) + evasion A1 | 2 | VERIFIED | 17.12.2026 | **+ Evasion A1 (decided 09.12):** NavMesh area types Street / Sidewalk / Cover / CatPath, Dave area costs 6 / 3 / 1 / 0.8 from `SO_DaveSettings`; PlayMode exposure test (Dave visible from the street < 30 % of travel time). Spec: GDD 5.1b, `Docs/research/dave_evasion_report.md` 3.1. |
| 8 | Neighbor witness memory + [LLM dialogue and offline templates](LLM_RULES.md) | 2 | VERIFIED | 17.12.2026 | Live local model, offline parity and 66 passing tests. |
| 9 | HUD, notebook UI, dialogue UI | 2 | VERIFIED | 17.12.2026 | Live UI captures, 66 passing tests and UI handoff. |
| 10 | Guesses, food bowl, hiding, follow, win / lose flow + evasion A2/A3 | 2 | VERIFIED | 17.12.2026 | **+ Evasion A2/A3 (decided 09.12):** `DaveSenses` + `SO_DaveSenses` (3 cones, hearing, awareness build / fade, 4 levels) replace the "run within 4 m" hide rule; spooked Dave ignores the bowl; `HideSpot` markers + scoring + peek. Spec: GDD 5.1b, report 3.2–3.3. |
| 10b | Map scale-up to **140 × 140 m** + evasion layer B | 2 | ⬜ NOT STARTED | | Postponed by the user 08.12.2026: "first set up the core mechanics on the current map, then enlarge". **Size decided 09.12: 140 × 140 m.** Do it right after Phase 10. New layout in `NeighborhoodBuilder` + `level-design.md` with back alleys, garden chains, hedge corridors; **evasion B (decided 09.12):** cat shortcuts (`NavMeshLink`, `CatPath` area, Dave only, sounds + paw prints at entries / exits) and `DaveDirector` + `SO_DaveDirector` (closeness gauge, cooldown 25–40 s, max 2 escapes per stop visit, help when the player is lost, tired Dave in the last 60 s). Re-bake, re-run all tests incl. `ZFightingTests`, re-check balance (distance term 0.02/m, day 480 s). Spec: GDD 5.1b, report 3.4–3.5. |
| 11 | Fallbacks + Kaelen hints + day restart with kept notebook | 2 | ⬜ NOT STARTED | | |
| 12 | Menus, pause, settings, game over / win screens | 2 | ⬜ NOT STARTED | | |
| 13 | 🏁 Content gate (sound + music placeholders, first playtest) | 2 | ⬜ NOT STARTED | | |
| 14 | Art integration (licensed low-poly packs, Dave/NPC models, animations) | 3 | ⬜ NOT STARTED | | |
| 15 | Light & effects (day cycle colors, z-particles, clue sparkle) | 3 | ⬜ NOT STARTED | | |
| 16 | Balance from playtests (SO values only) + bug fixing (+ evasion C if time) | 3 | ⬜ NOT STARTED | | Target first-try win rate ≈ 60–70 %. **Evasion C (optional, high priority, decided 09.12):** learning Dave from the player's successful tactics only (report 3.6). |
| 17 | 🏁 Final build (Windows), submission package | 3 | ⬜ NOT STARTED | | |

---

# STAGE 1: PROTOTYPE

## PHASE 0: Project Skeleton, Test Scene, Docs, Test Framework
**Objective:** a clean, team-friendly structure that every later phase builds on.
**Depends on:** —
**Tasks:**
- [SCENE] Folders `Assets/_Project/{Scripts/{Core,Player,AI,NPC,UI},ScriptableObjects,Scenes,Prefabs,Art,Audio}`, `Assets/ThirdParty/`; scenes `TestRange`, `Neighborhood`, `MainMenu` (template `SampleScene` and `TutorialInfo` removed).
- [C#] Assembly definitions: `WhereIsDave.Runtime`, `WhereIsDave.Editor`, `WhereIsDave.Tests.EditMode`, `WhereIsDave.Tests.PlayMode` (fast compiles, tests can reference game code).
- [C#] Input actions asset `IA_Player`: Move (WASD), Look (mouse), Run (Shift), Interact (E), Notebook (Tab), Bowl (F), Pause (Esc).
- [TEST] One smoke test per test assembly, run via MCP `run_tests`.
- Docs: `PROGRESS.md`, `debug.md`, `credits.md`, `prompt_log.md` (course rule: AI disclosure).
**Deliverable:** empty but structured project; tests run green.
**Verification Gate:** `run_tests` all pass, console 0 errors, folder tree screenshot. ✋ User checks the structure.

## PHASE 1: Player Movement + Third-Person Camera
**Objective:** the player walks (3.5 m/s) and runs (6 m/s) with a Cinemachine camera 4 m behind.
**Depends on:** 0
**Tasks:**
- [SO] `SO_PlayerSettings` (walk, run, turn speed, interaction range 2 m, camera distance 4 m, mouse sensitivity).
- [C#] `PlayerController` (CharacterController, camera-relative movement, gravity), `PlayerInputReader` (Input System → C# events).
- [SCENE] `PF_Player` (capsule placeholder), `CinemachineCamera` + `CinemachineOrbitalFollow` + `CinemachineRotationComposer`.
- [TEST] PlayMode: speed after 1 s of input ≈ walk / run speed; no movement without input.
**Verification Gate:** tests pass; screenshot from the game view. ✋ User walks around in TestRange (feel of camera and speed).

## PHASE 2: Greybox Neighborhood + NavMesh
**Objective:** the 80 × 80 m layout from the GDD sketch, walkable and baked.
**Depends on:** 1
**Tasks:**
- [SCENE] Greybox with ProBuilder / primitives: street, Kaelen's house (start S), grocery, Wren's house + garden, Isolde's house + balcony, Sir Aleric's greenhouse, park with bench, back-garden gate.
- [SO] `SO_Stop` × 5 (name, needs weights from GDD 5.1, activity type, who knows it) + `StopMarker` components in the scene.
- [SCENE] `NavMeshSurface` (AI Navigation) baked for a cat-sized agent; Dave agent type.
**Verification Gate:** top-down screenshot matching the GDD sketch; NavMesh path exists between all 5 stops (EditMode test with `NavMesh.CalculatePath`). ✋ User walks the map.

## PHASE 3: Dave Placeholder
**Objective:** an orange capsule Dave that goes stop → stop on the NavMesh.
**Depends on:** 2
**Tasks:**
- [C#] `DaveBrain` state machine skeleton: Decide (2 s) → Walk → Activity (20–40 s) (Hide / GoToBowl stubbed). Decide picks the next stop randomly for now.
- [SO] `SO_DaveSettings` (timings, speeds, hide distance, stuck timeout).
- [C#] Debug overlay (editor/dev build only): current state, target stop, needs.
- [TEST] PlayMode with a sped-up time scale: Dave reaches a stop and changes state.
**Verification Gate:** tests pass; screenshot of Dave at a stop with the debug overlay. ✋ User watches him walk.

## PHASE 4: GameManager + DayClock
**Objective:** the 480 s day with sun movement, warnings and "the sun has set" loss.
**Depends on:** 1
**Tasks:**
- [C#] `GameManager` (states: Playing, Paused, Won, Lost; C# events), `DayClock` (480 s, warning at 240 s and at last 60 s, continues with notebook open, stops on pause).
- [SO] `SO_GameSettings` (day length, warnings, max wrong guesses 3).
- [SCENE] Directional light rotates + color from morning #8EC5FC to evening #F6A56B.
- [TEST] EditMode: clock events fire at the right times with a fake time source.
**Verification Gate:** tests pass; screenshots morning / evening. ✋ User checks the day length feel (can be shortened in the SO for testing).

## PHASE 5: Interaction + Clues + Notebook Data
**Objective:** E inspects a clue within 2 m and adds it once to the notebook with time and place.
**Depends on:** 1, 4
**Tasks:**
- [C#] `Interactor` (player, sphere check + prompt event), `IInteractable`, `ClueObject`.
- [SO] `SO_Clue` × 12 (texts come from İlhan's clue list; placeholders until then).
- [C#] `Notebook` data model (clues, statements, guesses) with events; temporary Tab notes and F1 Clues panel.
- [TEST] EditMode: same clue never twice; PlayMode: E in range adds, out of range doesn't.
**Verification Gate:** tests pass. ✋ User picks up clues in TestRange.

## PHASE 6: 🏁 Prototype Gate
Full manual run in `Neighborhood`: walk, find clues, watch Dave move, day ends. User sign-off; then Stage 2.

---

# STAGE 2: FULL GAME (short form, detailed when the stage starts)
- **7 Utility AI:** 4 needs (0–1), random start 0.2–0.6, growth 0.002–0.004/s, drop 0.02/s during activity, `score = Σ(need × weight) − 0.02 × distance + rand(0..0.1)`, tracks (fur, paw prints, "old" after 90 s), activity signals. Tests: scoring with fixed seeds; 3 seeds → 3 different routes.
- **8 Witness memory:** Verify live model and offline parity per [LLM rules](LLM_RULES.md). 10 m / 120° view, entries (time, stop, activity), reliability rules (Bram half entry, Wren "Cinnamon", Aleric second ask + clue, Isolde 50 % wrong stop), templated sentences + fallbacks.
- **9 UI (uGUI + TextMeshPro, tokens from GDD colors):** HUD (sun clock, 3 paws, prompt, notebook icon), notebook (clues, statements on one line, 5 stops map, "he is here"), dialogue panel with show-clue button.
- **10 Flow:** guesses (buzz, paws), food bowl (F, 6 m, 20 s, hunger > 0.5), hide when running within 4 m (15 s), follow at 1.5 m to Kaelen, win.
- **11 Fallbacks + Kaelen:** no-path fixed route, all scores < 0.2 → random, stuck 60 s → sleep, minute-4 hint, restart keeps notebook + neighbor profiles.
- **12 Menus:** main, pause, settings (volume, mouse sensitivity), game over, win (time, clues found).
- **13 Content gate:** placeholder CC0 sounds + music per day phase, first playtest notes.

# STAGE 3: POLISH (short form)
- **14 Art:** one licensed low-poly pack family (recorded in `credits.md`), Dave/NPC models, 4 Dave animations (fallback 2).
- **15 Light & FX:** day-cycle lighting, greenhouse glow, "z" particles, clue sparkle (Particle System or Effekseer).
- **16 Balance:** only SO values; playtest 2.
- **17 Build:** Windows build into `Builds/`, tested with real input; submission package (build, prompt log, credits, GDD).
