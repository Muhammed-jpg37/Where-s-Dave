# DevGym and the F1 panel

Open Assets/_Project/Scenes/DevGym.unity on its own, press Play and focus the Game view. F1 toggles the panel in DevGym and Neighborhood in the Editor and development builds. X closes it. Escape still uses the existing pause controls. Closing while paused leaves the pointer free.

The 40 by 36 metre grid has a ramp, stairs, jump blocks and five marked stations. World jumps to a station. Each uses an existing stop definition for Dave, so the old debug overlay still reports neighborhood stop names. The gym has its own baked NavMesh. Bake it again after changing geometry.

- General and Time control the simulation, clock, pause and scene restart. Restart discards runtime changes.
- Player adjusts a runtime copy of movement settings. Reset player returns to spawn.
- Dave can be called to the player or put into the existing temporary hide state.
- Game triggers a wrong guess, win or sunset. The original debug buttons remain available.
- AI shows current Dave state. NPC and LLM tools await their gameplay phases.

For new tools, extend DevPanel.Select and bind to scene-local services. Keep controls below the existing overlays. Test opening and closing during both play and pause. Never save runtime tuning to project assets.

## Inspection tools

In F1 > General, select Free camera, close the panel, then use WASD and the mouse. Q descends, E rises, left Shift boosts speed. Turn Free camera off in the panel to return to the player. Escape pauses flight and gameplay.

NavMesh snapshots the loaded navigation triangles in teal. Toggle it again after a rebake. Dave route draws the remaining agent path in orange at 10 Hz and clears when idle. Distance shows straight-line metres between the player and Dave even while flying. Route and distance are also available under Dave.

Run DevPanelTests.InspectionTools in PlayMode for DevGym and Neighborhood.

## Clues

F1 > Clues adjusts reach and toggles the radius. Go to clue moves the player. Spawn here moves one uncollected clue. Collect all fills the notebook. Reset clues clears entries and restores placements. Default range restores the player setting. Close F1 before interacting. Tab opens the temporary notebook.

## AI

F1 > AI shows current needs and scores from the last decision. The current stop is excluded. The greater-than marker indicates the selected destination. Low scores trigger the fallback shown on screen. Use Dave route and NavMesh separately or together. Close F1 and press E near a track, then Tab for the latest trail entry.
