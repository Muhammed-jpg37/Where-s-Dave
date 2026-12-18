# Phase 15 · Lighting and effects verification

## Implementation

The original 480-second DayClock drives the existing DaySunLight, with a 65-degree midday elevation, neutral midday sunlight and warm sunset. Ambient sky, equator and ground colors blend from morning to evening with a 0.005 normalized-time threshold; realtime lighting uses no lightmaps. The procedural sky uses the existing sun reference. Park greenhouse has one shadow-free warm point light and one runtime material instance across seven existing visual panes; 3.5 maximum light intensity, 0.25 maximum emission, eight-metre light range. Twelve clues receive a capped original star sparkle system. Dave emits original Z glyph particles while at a Sleep stop or in RecoverySleep. The two original particle textures and shader materials are in Art/Effects; all tuning is in SO_Atmosphere and SO_GameSettings.

## Verification

- All 41 EditMode and 35 PlayMode tests passed, 0 failed and 0 skipped. The existing 480-second accelerated full-day test exercised normal menu entry and sunset/restart.
- Live morning sun angle 50.0 degrees and light 0.15; midday at t=0.503 reached 64.66 degrees and intensity 1.247, near-white sunlight; evening at t=0.945 reached 12.54 degrees, warm RGB (0.981, 0.812, 0.691). At t=0.939 the final greenhouse light was 3.289 and pane emission RGB (0.234, 0.157, 0.080).
- All 12 clue systems emitted three particles each after three seconds even outside the camera, using AlwaysSimulate. Live close-up showed warm sparkles. The controlled greenhouse sleep-state shot showed three Z particles above Dave. The cat has no dedicated sleep animation in the two-clip source, so the state signal is visual particles. No gameplay collision or date/time rules changed.
- The controlled visual shots advanced the debug clock and temporarily placed Dave at the sleep stop; these changes were confined to Play Mode. Run-in-background was temporarily enabled, restored to false, and Play Mode stopped. Console: zero errors.

The source art remains minimalistic. A normal-speed human playthrough of the light cycle, clue readability and audio is still pending. Next is Phase 16 balance and bug fixes.