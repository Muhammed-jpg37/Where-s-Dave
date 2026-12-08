# WHERE'S DAVE? · Progress Notes

One dated note per session, newest on top. Format: done / verified / next / open problems.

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
