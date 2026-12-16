# DevGym and the F1 panel

Open Assets/_Project/Scenes/DevGym.unity on its own, press Play and focus the Game view. F1 toggles the panel in DevGym and Neighborhood in the Editor and development builds. X closes it. Escape still uses the existing pause controls. Closing while paused leaves the pointer free.

The 40 by 36 metre grid has a ramp, stairs, jump blocks and five marked stations. World jumps to a station. Each uses an existing stop definition for Dave, so the old debug overlay still reports neighborhood stop names. The gym has its own baked NavMesh. Bake it again after changing geometry.

- General and Time control the simulation, clock, pause and scene restart. Restart discards runtime changes.
- Player adjusts a runtime copy of movement settings. Reset player returns to spawn.
- Dave can be called to the player or put into the existing temporary hide state.
- Game triggers a wrong guess, win or sunset. The original debug buttons remain available.
- AI shows current Dave state. Utility AI, Clues, NPC and LLM tools await their gameplay phases.

For new tools, extend DevPanel.Select and bind to scene-local services. Keep controls below the existing overlays. Test opening and closing during both play and pause. Never save runtime tuning to project assets.
