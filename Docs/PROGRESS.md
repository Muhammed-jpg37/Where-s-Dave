# WHERE'S DAVE? · Progress Notes

One dated note per session, newest on top. Format: done / verified / next / open problems.

---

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
