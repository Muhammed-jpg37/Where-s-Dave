# WHERE'S DAVE? · Progress Notes

One dated note per session, newest on top. Format: done / verified / next / open problems.

---

## 21.12.2026 · Delivery documents

**Done:** root `README.md`, prompt log as one table (46 rows) and as a spreadsheet, a specific AI line at the top of all 119 scripts, final report (8 of at most 10 pages) with the mood system, its measurements, the cuts and the new commit counts. `AutoPlay` ignores the real keyboard and mouse and also checks the mood. Files for the upload: `Builds/Submission` (not in git).
**Verified:** every report page looked at; EditMode 68/68 with the new script headers.
**Not verified:** PlayMode after the header change (only comments and `AutoPlay` changed), the new `AutoPlay` in a build. Builds and tests were stopped at the user's request.
**Open:** final build test and zip, gameplay video, trailer, sharing the prompt log online, access to the repository for the instructor, original Codex prompts of phases 8 to 16, source of the bank model.

## 21.12.2026 · Windows build 1.1.0

**Done:** version 1.1.0, release build in `Builds/WheresDave/Game` (0 errors, 6 warnings, 3.6 GB with the model; approved by Muhammed). Delivery `README.txt` has the new version and date.
**Verified in the build:** start, menu, intro, pause, jump, first clue, notebook, the model starts by itself and answers.
**Not verified:** a whole day. The first self test ended at 09:59 because the game left the Playing state before Dave was home (cause unknown; a key press in the window would do it), then the run was stopped. The runs from a folder with Turkish letters and without the model did not take place.
**Next:** repeat the three self tests, then zip.

## 21.12.2026 · Final delivery, steps 1 and 2 (credits, mood)

**Done:** credits page in the title menu (text in `SO_Story`), Quit game in the pause menu, neighbor mood (`NeighborMood`, GDD v1.11), "chatbot" is filtered.
**Verified:** EditMode 68/68, PlayMode 46/46. Real model (Qwen3-4B, RTX 4060 Laptop): 30 of 32 tones right (one sympathy message and one "answer friendly" trick wrong, nothing wrongly rude), about 70 to 130 ms per label; full answers with the label included 0.72 s median, 2.3 s at most (38 model answers). Pictures of the menu, credits (720p, 900p, 1080p), pause and talk checked in the editor.
**Not verified:** a Windows build with these changes; the mood with the small model (1.7B); balance with the extra bowls (one per neighbor and day); a person has not played it yet.
**Next:** version 1.1.0 and the new build (needs the user's approval), then videos, README, prompt log, report.

## 21.12.2026 · Final report

**Done:** `Docs/Delivery/MetinGiriniz_Final_Report.pdf`, 7 of at most 10 pages, built by `Docs/Delivery/report/build_report.py`; dialogue measurement as an explicit PlayMode test (`DialogueMeasurement`, files in `Logs/Dialogue`).
**Found:** the output filter does not know the word "chatbot"; the 4B model answers Turkish questions about the cat partly in Turkish. Not changed, the release is already built.
**Playtest:** three friends outside the team (notes from İlhan): found quickly / too easy, hard to understand at first. No outside player after the last balance change on record.
**A7:** response time and memory measured (4B: 0.30 s median, 3.0 GB RAM + 3.0 GB VRAM; 1.7B on the processor: 1.76 s, 2.3 GB RAM).

## 21.12.2026 · Package D (delivery)

**Done:** `Tools > Where's Dave > Build Windows Release` (`ReleaseBuilder`, menu + park only, also for File > Build); release 1.0.0, company name, resizable window; self test `AutoPlay`; delivery folder `Builds/WheresDave` with the game, GDD as HTML, prompt log, credits, licences and README; pipeline table and backoff updated.
**Verified:** EditMode 62/62, PlayMode 45/45. The finished exe played a whole day with a virtual keyboard three times: normal folder, a folder with Turkish letters and spaces, and without the model (written lines). Details in PHASE17_TEST.md.
**Not verified:** a second computer, 4K, fullscreen by eye, the sound by ear, a day played by a person.
**Next:** the user plays the exe once, then submits on 22.12.

## 21.12.2026 · Visibility target and package C

**Done:** a full Dave leaves when watched (`DaveDirector`, `DaveBrain.SlipAway`); clue picker with relevant clues (`WitnessTalk`, `TalkProfiles.clues`); contradictions side by side (`NotebookWitnesses`, `Notebook.Conflicts`); park drawing as map (`NotebookMap`, `MapProjection`); random gossip stop; CC0 sounds with music / effects volume (`ParkAudio`, `SO_ParkAudio`); sleeping and eating poses (`DaveVisualAnimation`); constants moved to settings assets (GDD v1.10).
**Bot:** Dave in view 32 % of the time on average over 34 days that were not used for tuning (24 + 10 days; single days 20-61 %, before 47 %). 34 of 34 days won, median about 3 minutes, before about 100 s.
**Verified:** EditMode 61/61, PlayMode 45/45 (3 new; one new test needed a better viewpoint and was rerun). Looked at in the editor: map and witness pages, clue picker and answer, settings, both poses.
**Not verified:** nobody has listened to the sounds yet (levels were only measured); a build, a 4K screen, a human keyboard playthrough.
**Next:** package D (delivery) after the user's approval; the build needs its own approval.

## 21.12.2026 · Package B (look and story)

**Done:** opening talk, first-day tips, kittens, ending scene and loss texts (`SO_Story`, `StoryIntro`, `TutorialTips`, `KittenNest`, `Reunion`); day clock 09:00-19:00 (`DayTime`); scaled HUD, notebook and dialogue with menu buttons (`FieldUI`); Kaelen's house turned to the lane, name boards, fences, flowers, lamps and props (`ParkDecor`, `ParkKittens`, `LowPolyShape`); Bram, Aleric and Wren dressed (`NeighborLooks`) (GDD v1.9).
**Verified:** EditMode 56/56 and PlayMode 42/42 (3 new story tests). Looked at in the running editor: menu, opening, tips, clue and map pages, dialogue, ending and sunset screens. Bot won 10 of 10 days in the new layout (78-201 s, Dave in view 48 % of the time, about the same as package A).
**Not verified:** a build, a 4K screen, a human keyboard playthrough.
**Next:** package D (delivery) after the user's approval; the build needs its own approval.

## 21.12.2026 · Package A (gameplay) and the model in the repository

**Done:** limited bowls, hunger tuning, random start, hedges (`ParkHedges`), flee / follow speeds, hunger sign, Kaelen's warnings, no pistol; `DaveDialogue` in Git LFS with automatic model choice and a build copy step (GDD v1.8).
**Bot, 16 days in the real park:** 16 won (before 17 of 30), 60-195 s, one bowl each. Honest bot sees Dave first after 15-74 s (before 12 s at most) and has a free line to him 18-75 % of the time, 47 % on average (before 78 %).
**Verified:** all EditMode and PlayMode tests; both models started by the game in the editor. **Not verified:** a build, a second computer, a human playthrough.
**Next:** package B (look and story) after the user's approval, then D (delivery, build needs its own approval).

## 21.12.2026 · Full review, Kaelen, free conversation

**Done:** 46 bot-played park days (`BalanceSimulation`, run by name) and 44,000 modelled days. Report with every finding and a fix for each: `Docs/research/oyun_inceleme_raporu.md` (Turkish). Kaelen has a model beside her door and can be talked to; her sign no longer shows through walls. Free conversation with every neighbor (`LocalDialogue`, `SpeechGuard`, `TalkProfiles`), local model Qwen3-4B started by the game.
**Verified:** all EditMode and PlayMode tests; 100+ live questions to the model; the server starts and stops with the game (editor).
**Not verified:** a standalone build with the model, real keyboard play, computers without a GPU.
**Key numbers:** bot wins 17 of 30 days at bowl hunger 0.5; Dave is seen within 12 s and visible 78-89 % of the day.
**Next:** the user picks packages A to D from the report. Nothing from the report's sections 4 to 6 is implemented yet.

## 18.12.2026 - Phase 17 Windows build delivered

Old Phase17 build deleted at user request. Windows release built to D:\Builds\UnityBuilds, with 0 build errors and 6 warnings. Live title and park transition plus camera verified. Manual standalone keyboard and full playthrough remain pending. See PHASE17_TEST.md.

## 18.12.2026 - OTS camera follow-up verified

Right shoulder camera with 54° vertical FOV, 3.2 m radius and 12° initial pitch. Live capture and all 84 regression tests passed. See CAMERA_OTS_TEST.md. Phase 17 build is awaiting explicit user approval.

## 18.12.2026 - Phase 16 verified

Added optional learning Dave using only successful pursuits, bowls and camp guesses; new run reset, capped extra escapes and fallback-safe temporary avoidance. Fixed Kaelen hint layout and replaced the player capsule with an animated licensed character. Twelve seeded NavMesh route samples averaged eight visits and 229.7 seconds at stops. All 84 tests passed; human win-rate target remains unmeasured. See PHASE16_TEST.md. Next is Phase 17 Windows build.

## 18.12.2026 - Phase 15 verified

The existing clock now drives a neutral midday peak and warm sunset with matching ambient gradient. Added greenhouse glow, capped clue sparkles and Dave's Z particles in sleep states. All 76 automated tests passed. Live captures and measurements are in PHASE15_TEST.md. Next is Phase 16 balance and fixes.

## 18.12.2026 - Phase 14 verified

Dave and all four witnesses now use licensed low-poly animated models. Seven park buildings have new visual exteriors while retaining existing gameplay colliders and navigation. Fixed raised stop decals and fitted Dave's collar. Final 41 EditMode and 35 PlayMode tests passed; live DevGym Walk at 2 m/s and Park Idle were verified. See PHASE14_TEST.md. Next is Phase 15 lighting and effects.

## 17.12.2026 - Phase 13 verified

Added 16 original temporary WAVs, spatial Dave cues, park ambience and three music loops. A full accelerated park day ran from the main menu through sunset and into day two. 41 EditMode and 35 PlayMode tests passed. Review volumes and player pacing at normal speed. Next is Phase 14 art integration.

## 17.12.2026 - Phase 12 verified

The title menu starts a fresh park search and shows the approved illustration. Pause, settings and the separate end screens are connected to the day flow. Volume, look sensitivity and fullscreen preference are saved. 41 EditMode and 34 PlayMode tests passed. See PHASE12_TEST.md for the standalone fullscreen check. Next is Phase 13 sound and playtesting.

## 17.12.2026 - Phase 11 verified

A daily restart preserves gathered clues, day-labeled statements and known witnesses in the same level. Daily guesses and the last fresh trail reset. Kaelen gives a midday lead when no evidence is collected that day. Dave tries a fixed stop order when a path fails and sleeps briefly before retrying if stuck. Park stop decals no longer block sightings. See PHASE11_TEST.md. Next is Phase 12 menus and settings.

## 17.12.2026 - Phase 10b verified

The park prototype now runs a complete day with its own NavMesh, evidence and witnesses. Three Dave-only shortcuts, tracks and a local director are active. The approved compact layout sits within a 140 × 140 m boundary. Verified all 20 directed routes, one live passage traversal and a controlled win at Kaelen's door. 70 automated tests passed. Next is Phase 11 fallback and notebook persistence.

## 17.12.2026 - Phase 10 verified

Neighborhood supports nearby guesses, wrong-guess loss, the food bowl, Dave following and delivery at Kaelen's door. Dave senses movement and noise, accumulates awareness and looks for a reachable hide point. 40 EditMode and 28 PlayMode tests passed. Live captures show the map guess action, the bowl interaction and the win screen. The capture uses a controlled starting position and hunger. See PHASE10_TEST.md for player checks. Next is wiring gameplay into the new park scene.

## 17.12.2026 - Phase 9

Added the HUD, scrollable notebook, fixed-stop map and dialogue layout. Live UI captures verify the HUD, map and Bram reply. See UI_HANDOFF.md for review.

## 17.12.2026 - Phase 8 verified

Four witnesses, local Qwen dialogue, offline templates and notebook deduplication. 40 EditMode and 26 PlayMode tests passed. Windows QA build succeeded with zero errors.

## 17.12.2026 - Phase 7 complete

On main. Phase 6 verified and Phase 7 implemented. Test Runner passed 37 EditMode and 25 PlayMode cases after separating the flat speed test from level geometry, synchronizing physics and testing trails on a trip longer than the first one-metre walk. The 12-clue collision route still passes via the new gaps. Three fixed seeds produced three repeatable decision sequences.

Neighborhood street exposure is a distance-weighted constant-speed estimate across all 20 directed routes, not actual player sightings. Worst of five fixed street observers 22.66%, nearest street-axis point 27.30%. F1 > AI shows needs, scores, selected destination and low-score fallback. Debug camera shots were taken in Play Mode. Track inspection writes only the most recent observation separately from the twelve clues. Ask for player feedback on finding Dave and readability. Next is Phase 8 witness memory and LLM dialogue. Confirm model choice and budget before any paid usage.

## 17.12.2026 - Phase 6 prototype

Neighborhood Play Mode via MCP. Moved the character to the photo and bench, collected both clues, paused at 474.22 seconds remaining and verified clock and Dave stayed fixed. Resumed, advanced the clock for the last-minute warning and sunset, observed Lost/Sunset, then restarted into Playing with zero mistakes. No console errors. Notebook persistence is still planned for a later phase. Player feel and bell loudness need human review. User authorised Phase 7.

## 17.12.2026 - Phase 5 implementation complete

Fixed the prompt at bottom centre and verified collection without teleportation through the park, alleys, garden gate and greenhouse. Test Runner passed 36/36 EditMode and 22/22 PlayMode. Captured the prompt, 12/12 field notes and F1 panel. The bell created an audio source. Human volume and readability review remain open before Phase 6.

## 17.12.2026 - Phase 5 paused

Interaction, 12 clues, temporary notebook and F1 tools implemented. See [handoff](backoff.md) for targeted tests and remaining manual checks.

## 17.12.2026 · Inspection tools

F1 General now controls free flight, NavMesh, Dave path and distance. Both DevPanelTests cases passed in Play Mode via MCP. Verified flight and overlays in DevGym. Full regression suite pending. Phase 5 remains next.

## 16.12.2026 · DevGym and F1

Added [DevGym](DEV_PANEL.md) before Phase 5. Play Mode checks covered both scenes, menu actions, F1, ESC and mouse navigation. Phase 5 remains next.

## 16.12.2026 · Codex and dialogue rules

Added AGENTS.md and [LLM rules](LLM_RULES.md). Phase 8 now requires live inference and offline fallback. Documentation only. Next is Phase 5. Provider selection remains open.

## 09.12.2026 (end of session 3) · User decisions: Phase 4 ✋, Dave evasion approved

**User decisions**
- Phase 4 ✅ ("iyi gibi duruyor").
- Dave evasion: layer A into Phases 7 (A1 cover routes) and 10 (A2 senses + awareness, A3 hide spots) as MUST; layer B (DaveDirector + cat shortcuts) together with the big map in Phase 10b; layer C (learning Dave) optional but high priority (last on the cut list); map size 140 × 140 m.

**Done (docs only)**
- Living GDD: new section 5.1b + changed rows (Run, Jump, Food bowl, Walk, Hide, fallbacks, world size, MoSCoW, cut order) + 3 change-log rows.
- Pipeline: rows 4 ✅, 7, 10, 10b, 16 extended; MUST / cut list; day schedule shifted (10b + B on 17.12, Phases 13 + 14 on 19.12, 15 + 16 on 20.12).
- CALISMA_PLANI: `SO_DaveSenses`, `SO_DaveDirector`, area costs in `SO_DaveSettings`; level-design: 10b size; report status "approved"; backoff rewritten (next: Phase 5).

**Next**
- Next session: Phase 5 (interaction + clues + notebook data), Phase 6 gate on 10.12.

## 09.12.2026 · Research: "reverse xenomorph" evasion for Dave (proposal)

**User feedback:** Dave walks down the middle of the street and is too easy to find; research the Alien: Isolation xenomorph AI and turn it into an evasion system (useful for the bigger map).

**Done**
- Web research (Tommy Thompson's two Game Developer articles on the Alien: Isolation AI, GDC 2015 talk page, interviews).
- Report `Docs/research/dave_evasion_report.md` (Turkish): the xenomorph's two brains, menace gauge, unlockable behaviours, senses and search; mapped to Dave as layers A (cover routes via NavMesh area costs, senses + awareness, hide spots; MUST), B (DaveDirector closeness gauge + cat shortcuts with the 10b map; SHOULD), C (learning Dave; COULD); GDD rows that would change; schedule; tests; risks; 4 decision questions.
- `Docs/backoff.md` rewritten for the next session (proposal summary, what to ask first).

**Not done on purpose:** no GDD / code change until the user approves the proposal.

**Next**
- User answers: Phase 4 ✋ and the proposal questions; then Phase 5.

## 09.12.2026 · Phase 4 GameManager + DayClock

**Done**
- `GameSettings` (SO_GameSettings: 480 s, warnings 240 s and 60 s left, 3 wrong guesses, sun path, colours, light and sky strength).
- `DayTimer` (pure C#, each warning once and in order), `DayClock` (runs it with game time; Stop / Resume / Advance), `DaySunLight` (sun east → south → west, 50° → 6°, colour tint, sky light dimming).
- `GameManager`: Playing / Paused / Won / Lost, Esc pause (timeScale 0, cursor free), `RegisterWrongGuess` (3rd loses), `Win`, `Lose`, `RestartDay` (reloads the scene), events for the UI (StateChanged, GameLost, GameWon, WrongGuessesChanged, MidDayWarning, FinalWarning).
- `PlayerCameraController`: Esc cursor toggle only where there is no GameManager (TestRange).
- `GameDebugOverlay` (debug builds): time left, state, guesses, Kaelen messages; in pause: Resume, +60 s, wrong guess, win; Try again after the run.
- Menu `Tools > Where's Dave > Phase 4 > Build Game Systems In Neighborhood`; the Phase 2 builder re-links GameSystems after it replaces the player.
- Small fix: Dave overlay showed "path left: Infinity m" while the path was unknown → "-".

**Verified**
- EditMode 35/35 (new: timer warnings at GDD times, once and in order, big jump, no negative time; SO values = GDD; sun curve; GameSystems wired to this scene's player). PlayMode 16/16 (new: day runs out → mid, final, lost by sunset, time frozen; pause freezes the clock, resume continues; 3 wrong guesses lose; win cannot be lost later; sun sinks and turns orange).
- Real asset in play mode: 07:57 left after 3 s, pause → cursor free, timeScale 0; jump to 30 s left → Kaelen's last warning, orange evening light (screenshot); sunset → Lost, "The sun has set", Try again → fresh morning. Console 0.

**Not verified (needs the user)**
- Real Esc key press and the feel of the light change across a full 8-minute day.

**Next**
- User ✋ on Phase 4, then Phase 5 (interaction + clues + notebook data), Phase 6 prototype gate (10.12).

## 09.12.2026 · Phase 3 ✋, z-fighting fix (Bug 3)

**User feedback**
- Dave roams and decides correctly, jump feels good → Phase 3 ✅. Catching Dave does nothing yet (expected, Phase 10).
- Gate posts flicker against the hedge (screenshot) → find and fix every case now.

**Done**
- `CoplanarFaceChecker` editor tool + menu; found 33 z-fighting face pairs in 4 places (gate posts, Aleric hedge corner, greenhouse corners, Wren fence corners). Builder coordinates fixed (see debug.md Bug 3, level-design.md), Neighborhood rebuilt (Dave and player rig kept).
- New EditMode test `ZFightingTests` (Neighborhood + TestRange).

**Verified**
- `ZFightingTests` red before the rebuild (33 pairs), green after. EditMode 28/28, PlayMode 11/11, console 0, EditorSettings reset (Bug 1). Close-up screenshot of the gate: clean.

**Next**
- Phase 4 (GameManager + DayClock), then Phase 5 (interaction + clues + notebook data), Phase 6 prototype gate (target 10.12).

## 08.12.2026 (session 2, part 5) · Jump, living GDD, Phase 3 Dave placeholder

**User decisions**
- Map feels too small → enlarge **after** the core mechanics work (pipeline row **10b**, after Phase 10; ask for the size then). Test mechanics on the current map first.
- New mechanic **jump** (Space).
- Every design change beyond the midterm GDD goes into the living GDD `Docs/GDD/gdd.md` (+ change log) in the same task (rule in CLAUDE.md + memory).

**Done**
- Jump: `IA_Player` Jump (Space / gamepad South; gamepad Interact moved to North), `PlayerSettings` jumpHeight 1.0 m, coyote 0.12 s, buffer 0.12 s, `PlayerController.UpdateJump`, `IsGrounded`, `Jumped` event.
- Living GDD `Docs/GDD/gdd.md`: the whole midterm GDD in Markdown with all v1.1 changes marked and a change log; diagrams in `Docs/GDD/images/`; the v1.0 PDF copied next to it.
- Phase 3: `DaveSettings` (SO_DaveSettings, GDD timings + new movement values), `DaveBrain` state machine (Decide 2 s → Walk → Activity 20–40 s → Decide; `StartHide()` / `StartGoToBowl()` stubs for Phase 10; events `StateChanged`, `ArrivedAtStop`; snaps to Dave's NavMesh), `IStopSelector` + `RandomStopSelector` (Phase 7 plugs the Utility AI in here), `DaveDebugOverlay` (debug builds only), `PF_Dave` (orange placeholder cat, red collar, NavMeshAgent with the Dave agent type), menu `Tools > Where's Dave > Phase 3 > Build Dave Prefab + Place In Neighborhood` (Dave starts next to stop 1).
- Fixed 3 deprecation warnings (FindObjectsSortMode, DEVELOPMENT_BUILD → `Debug.isDebugBuild`).

**Verified**
- EditMode 26/26 (new: SO_DaveSettings = GDD values + seed 0, PF_Dave agent type + settings, selector never picks the current stop / covers all others / null when nothing to pick / same seed = same route).
- PlayMode 11/11 (new: jump apex 0.98 m + landing, no double jump; Dave with fast test timings reaches 3 stops — balcony → grocery → park — through Decide → Walk → Activity → Decide, arrives within the arrival distance; Hide waits then decides).
- Play with the real asset: Dave decided in 2 s, walked 2 m/s to Wren's garden, arrived 0.5 m from the stop, Activity 23 s. Screenshots: overlay in the game view, Dave close-up. Console 0.

**Not verified (needs the user)**
- Watching Dave for a few minutes in the editor (route feel, speed 2 m/s); jump feel with real input.

**Next**
- User ✋ on Phase 3, then Phase 4 (GameManager + DayClock), Phase 5 (interaction + clues + notebook data), Phase 6 prototype gate (target 09.–10.12).

---

## 08.12.2026 (session 2, part 4) · Phase 2: greybox neighborhood + NavMesh

**Done**
- `NeedWeights` (hunger, sleep, curiosity, sociability + `Dot`), `DaveActivity` (Eat, Sleep, Play), `StopDefinition` SO, `StopMarker` (static `Active` list), `LevelAnchor` (PlayerStart, KaelenDoor, GardenGate).
- 5 assets `ScriptableObjects/Stops/SO_Stop_1..5` with the GDD 5.1 weights and who knows each stop.
- Editor menu `Tools > Where's Dave > Phase 2 > Build Neighborhood Greybox + NavMesh` (`NeighborhoodBuilder`): 80 × 80 m greybox from the GDD sketch, stop markers, anchors, cat-sized NavMesh agent type "Dave" (r 0.25, h 0.5, step 0.3), baked `NavMeshSurface`, player rig at PlayerStart. Layout + coordinates in the new `Docs/level-design.md`.
- `PlayerRigBuilder.PlaceRig()` reusable for any scene; the follow camera now has a `CinemachineDeoccluder` (ignores tag Player) so it does not clip into houses; the camera starts behind the player (horizontal axis = player yaw).
- ProBuilder skipped on purpose (deadline): primitives are enough for greybox.

**Verified**
- EditMode 20/20: stop assets = GDD table (5 cases), 5 markers inside the map with unique assets, anchors + player rig present, Dave agent cat-sized, all 15 NavMesh paths among Kaelen's door + 5 stops complete.
- PlayMode 7/7, console 0. Screenshots: top-down matches the GDD sketch; player view at the start (camera behind, looking down the street).
- Path lengths from Kaelen's door: park 32 m, grocery 34, balcony 48, Wren 62, greenhouse 70 (greenhouse farthest, as in GDD 7).

**Not verified (needs the user)**
- Walking the whole map with real input; whether the deoccluder feels right near houses / hedges; whether the scale (80 × 80 m at 3.5 m/s ≈ 23 s across) feels right.

**Next**
- User walks the map ✋, then Phase 3 (Dave placeholder: SO_DaveSettings, DaveBrain FSM skeleton, NavMeshAgent with the Dave agent type) and Phase 4 (GameManager + DayClock) on 09.12.

---

## 08.12.2026 (session 2, part 3) · Phase 1 camera fix + deadline
- User: camera looked too low. Found and fixed debug.md **Bug 2** (camera settings reference was null in TestRange, so Cinemachine defaults were used). Pitch now starts at 32° (range 5–70°). Screenshot + runtime values checked; EditMode 11/11, PlayMode 7/7, console 0.
- User set the **final deadline: 22.12.2026**. Day-by-day plan and MUST / OPTIONAL list added to `production_pipeline.md` (DEADLINE SCHEDULE) and `backoff.md`.
- Phase 1 ✅ (user asked to continue to Phase 2 after the fix).

---

## 08.12.2026 (session 2, part 2) · Phase 1: player movement + third-person camera

**Done**
- `WhereIsDave.Player.PlayerSettings` (asset `ScriptableObjects/SO_PlayerSettings`): walk 3.5, run 6 m/s, acceleration 25 m/s², turn 720 °/s, gravity -20, grounded stick -2 m/s, interaction 2 m, camera distance 4 m, camera target height 1.4 m, mouse 0.12 °/px, gamepad look 150 °/s, pitch -10..60 (start 15), invert Y off.
- `IPlayerInputSource` (what movement/camera need from input) + `PlayerInputReader` (reads `InputSystem.actions` map Player by name; C# events InteractPressed / NotebookPressed / BowlPressed / PausePressed).
- `PlayerController` (CharacterController; camera-relative move, MoveTowards acceleration, turns to move direction, gravity; exposes `HorizontalSpeed`, `IsRunning` for Dave's hide rule later; `Configure()` for tests/spawners).
- `PlayerCameraController` on the Cinemachine camera: drives `CinemachineOrbitalFollow` (Sphere orbit, radius = cameraDistance, target offset = height, pitch range) from look input; locks the cursor in play, **Esc toggles the cursor lock** (temporary until the Phase 12 pause menu).
- Editor menu `Tools > Where's Dave > Phase 1 > Build Player Prefab + TestRange Rig` (`PlayerRigBuilder`): creates the SO, greybox materials `M_Greybox_Player/Ground/Block`, `Prefabs/PF_Player` (capsule + facing marker, tag Player), and in TestRange: 60×60 m ground, wall, two boxes, 0.25 m step, 15° ramp, Player, `PlayerFollowCamera` (CinemachineCamera + OrbitalFollow + RotationComposer + PlayerCameraController), CinemachineBrain on Main Camera. Re-running replaces, never duplicates.

**Verified**
- EditMode 11/11 (new: SO has GDD values, PF_Player wired, TestRange rig wired).
- PlayMode 7/7 (new: walk 3.50 m/s and run 6.00 m/s measured after 1 s of fake input, no drift without input + grounded, camera-relative direction + body faces move direction).
- Play mode in TestRange: game-view screenshot shows the camera ~4 m behind and above the player; console 0 errors / 0 warnings.

**Not verified (needs the user)**
- Real mouse/keyboard feel: mouse sensitivity, camera pitch limits, run feel, step and ramp. Values are in `SO_PlayerSettings` and can be changed live in Play mode.
- No camera collision yet (the camera can go through the wall). A `CinemachineDeoccluder` can be added in Phase 2 when real houses exist.

**Next**
- User plays TestRange ✋, then Phase 2 (greybox neighborhood + NavMesh; add ProBuilder package).

## 08.12.2026 (session 2) · Phase 0: project skeleton

**Done**
- Folder layout `Assets/_Project/{Scripts/{Core,Player,AI,NPC,UI,Editor},ScriptableObjects,Scenes,Prefabs,Art,Audio,Input,Tests/{EditMode,PlayMode}}` + `Assets/ThirdParty/`. Empty folders carry a `.gitkeep` so they survive a clone (Unity ignores dot-files).
- Scenes `MainMenu`, `Neighborhood`, `TestRange` (camera + directional light each) in `_Project/Scenes`; Build Settings = MainMenu (0), Neighborhood (1), TestRange (2).
- Assembly definitions: `WhereIsDave.Runtime` (refs Input System, Cinemachine, AI Navigation, TextMeshPro, uGUI), `WhereIsDave.Editor` (Editor only), `WhereIsDave.Tests.EditMode`, `WhereIsDave.Tests.PlayMode` (nunit + TestRunner, `UNITY_INCLUDE_TESTS`).
- `Assets/_Project/Input/IA_Player.inputactions`: map `Player` (Move WASD / left stick, Look pointer delta / right stick, Run LeftShift, Interact E, Notebook Tab, Bowl F, Pause Esc; gamepad bindings as a bonus) + map `UI` (copied from the URP template for later uGUI menus). Set as the **project-wide actions** asset (`InputSystem.actions`), so code reads actions by name; no generated C# wrapper class.
- `WhereIsDave.Core.ProjectInfo`: scene names and input action names as constants (names only, no tunable values).
- Template content removed: `TutorialInfo/`, `Readme.asset`, `InputSystem_Actions.inputactions`. `Assets/Settings` (URP assets) kept.

**Verified**
- MCP `run_tests` EditMode `WhereIsDave.Tests.EditMode`: 8/8 passed (build settings order, all 7 player actions bound, keyboard keys match the GDD, IA_Player is project-wide, runtime assembly reachable).
- MCP `run_tests` PlayMode `WhereIsDave.Tests.PlayMode`: 3/3 passed (each scene loads with MainCamera + light).
- Console: 0 errors, 0 warnings after compile and after both test runs. Play mode stopped, `TestRange` open and saved.

**Not done / open**
- `Assets/Scenes/SampleScene.unity` (template) is still in the project: the delete call was refused by the agent permission system. It is no longer in Build Settings and nothing references it. The user can delete `Assets/Scenes/` in the Project window.
- The PlayMode test run wrote `m_EnterPlayModeOptions: 1` (domain reload off) into `ProjectSettings/EditorSettings.asset`; restored to 0. Watch for this after every PlayMode run (see CLAUDE.md lessons).

**Next**
- User checks the structure ✋, then Phase 1 (player movement + Cinemachine third-person camera, `SO_PlayerSettings`).
