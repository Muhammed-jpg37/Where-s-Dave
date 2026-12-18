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

## Bug 3: Z-fighting where walls, hedges, fences and gate posts meet
- **When I:** (user) walked the Neighborhood after Phase 3.
- **I expected:** clean joins between the garden hedge and the gate posts.
- **But:** the gate posts flickered in stripes against the hedge (screenshot from the user). Cause: greybox boxes overlapped with faces on exactly the same plane and facing the same way, so the GPU could not tell which one is in front (z-fighting). A new checker found **33 face pairs in 4 places**: Aleric's gate posts vs. the south hedge (posts were buried inside the hedge, same front/back faces), Aleric's hedge corner (Hedge_S_West inside Hedge_W), the 4 greenhouse wall corners, the 4 corners of Wren's garden fence. TestRange: 0.
- **Error from the log/console:** none (visual only).
- **My prompt:** "bazı duvar kapı birleşim yerleri iç içe geçme görüntüsü oluşturuyor onların tamamını tespit edip düzeltmeni istiyorum ... geleceğe bırakmayalım önden halledelim"
- **The fix:** new editor tool `CoplanarFaceChecker` (menu `Tools > Where's Dave > Check Coplanar Faces (open scenes)`): compares every pair of axis-aligned cube renderers, reports same-plane, same-direction faces that overlap > 5 mm on both axes (bottom faces on the ground skipped). `NeighborhoodBuilder`: pieces now butt against each other instead of overlapping (touching faces point in opposite directions, so they never fight): Hedge_S_West x 20..22 → **21..21.7**; Hedge_S_East x 25..40 → **25.3..40**; gate posts 0.2 → **0.3 m** wide and **1.2 m** deep (z 9.9..11.1, they now stand proud of the 1 m hedge): PostW x 21.7..22, PostE x 25..25.3, beam x 21.7..25.3; greenhouse W/E walls z 18..26 → **18.1..25.9**; Wren fence W/E z −38..−24 → **−37.9..−24.1**. Gate opening (x 22..25) unchanged, so NavMesh paths stay the same.
- **Did it work?** yes: new EditMode test `ZFightingTests` (Neighborhood + TestRange) failed before the rebuild with all 33 pairs and passed after; EditMode 28/28 (incl. all 15 NavMesh paths), PlayMode 11/11, console 0; close-up screenshot of the gate shows no flicker. Rule for future geometry (map scale-up, 10b): run the checker / test after every builder change.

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

## 17 December 2026 · Witness dialogue

A trail near Bram could consume E. Prefer fixed clues, then witnesses, then trails. The first live answer combined near with Behind the grocery. Render prepositional map labels directly. Late model completions must never replace a later conversation, tested with a pending task and close.

## 17 December 2026 · Park witness occlusion

The prototype stop decals were solid cylinder colliders. Bram's line of sight hit the grocery decal instead of Dave. The scene builder now disables decal colliders before baking. The park PlayMode check verifies Bram sees the grocery startup sighting.

## 18.12.2026 · Stop decal occluded Dave (Phase 14)

At the grocery stop the collision-disabled marker still rendered 0.27 m above the NavMesh, obscuring the real-size cat in a close-up. The marker position itself remained at y=0 and all route and interaction coordinates were valid. The park decal was flattened and lowered to y=0.02 with its text at y=0.045; screenshots showed the cat above the surface. This is a visual-only change. The original cat collar was also reduced to a diameter of 0.115 m to fit its neck.

## 18.12.2026 · Newly created particles stalled outside the camera

All twelve clue particle systems reported playing but zero particles and frozen simulation time because their default Automatic culling treated the initially empty renderer as invisible. AlwaysSimulate was selected for these small capped systems. At three seconds all twelve produced three particles each. The star and Z images are original procedural textures.

Greenhouse emission initially used a property block whose color read back as zero. The park now shares one runtime material instance across its seven visual panes, and the instance is destroyed on scene unload. At 93.9% of the day the final emission read (0.234, 0.157, 0.080) and the light intensity was 3.289.

## 18.12.2026 · Kaelen hint overlaps developer HUD

At narrow widths the centered hint's original y=64 in development intersected Dave's debug box (y=10–102) and the HUD (y=104–170). The hint starts at y=180 in development and y=92 in release, below the HUD with a 10 px gap. Centered width remains capped at 620 px.
The hint card is additionally hidden while the notebook, dialogue or F1 panel owns the player's controls. The final live AI screenshot confirms the panel is unobstructed.

The player still had a blue prototype capsule after the art pass. During the Phase 16 visual check, it was replaced with the same Quaternius family of animated models while preserving the 1.8 m CharacterController and 3.5/6 m/s settings. Virtual W and Shift+W input verified animation blend values 0.5833 and 1.0.
