# WHERE'S DAVE? · Debug Log

One block per hard bug, newest on top.

Template:
```
## Bug N: <short title>
- **When I:** (user|agent) <what was being done>
- **I expected:** ...
- **But:** ...
- **Error from the log/console:** ... (or none)
- **My prompt:** "<user's words>"   (agent-found bugs: say so)
- **The fix:** cause + change, with numbers
- **Did it work?** yes/no + how it was verified (tests, screenshots)
```

---

## Bug 2: Camera ignores SO_PlayerSettings (pitch looked too low)
- **When I:** (user) played TestRange after Phase 1.
- **I expected:** camera 4 m behind, pitch from `SO_PlayerSettings`.
- **But:** the camera looked too flat. Runtime read: radius 5, pitch 17.5, range -10..45, target offset 0 = Cinemachine defaults, so `PlayerCameraController` never applied the settings; its `settings` field in TestRange was `{fileID: 0}`.
- **Error from the log/console:** none (the component silently skipped a null settings asset).
- **My prompt:** "Kamera biraz aşağıya bakıyor gibi geldi bana karakteri daha tepeden görmesi lazım."
- **The fix:** cause: `PlayerRigBuilder` created `SO_PlayerSettings` and then called `EditorSceneManager.OpenScene(Single)` before `SaveAssets`; the scene switch unloaded the unsaved in-memory asset, so the reference written into the scene was null (the prefab, built before the switch, was fine). Change: save assets right after creating them and re-load settings + prefab with `LoadAssetAtPath` after `OpenScene`. Added `Debug.LogError` when `PlayerCameraController` / `PlayerController` have no settings or input, and an EditMode assertion on the camera controller's references. Camera values (user request): start pitch 15 → **32°**, pitch range -10..60 → **5..70°** (SO + class defaults).
- **Did it work?** yes: the new EditMode assertion failed before the rebuild ("PlayerCameraController has no settings asset") and passed after (11/11); PlayMode 7/7; runtime read radius 4, pitch 32, offset 1.4, camera at (0, 3.52, -3.39); screenshot shows the top-down view; console 0.

## Bug 1: PlayMode test run turns off domain reload in EditorSettings
- **When I:** (agent) ran the Phase 0 PlayMode smoke tests through MCP `run_tests`.
- **I expected:** no project settings to change.
- **But:** `ProjectSettings/EditorSettings.asset` showed `m_EnterPlayModeOptions: 0 → 1` (DisableDomainReload). With domain reload off, static fields and static events survive between Play sessions, which can hide or cause bugs in GameManager / event code later.
- **Error from the log/console:** none.
- **My prompt:** agent-found.
- **The fix:** set `EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.None` from the editor and saved; the file is back to the committed value `0`.
- **Did it work?** yes: `git diff` shows no change in the play-mode lines of `EditorSettings.asset`. Re-check after every PlayMode test run before committing.
- **Seen again:** Phase 1 PlayMode run (08.12.2026) wrote `1` again; reset the same way. It is the test run (MCP / Test Framework) saving the temporary play-mode option to disk, so the reset is a standing step after each PlayMode run.
