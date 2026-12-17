# Phase 10b park neighborhood

Open Assets/_Project/Scenes/ParkNeighborhoodPrototype.unity and press Play. The original Neighborhood remains available. The approved compact layout sits within a 140 × 140 m ground boundary. The additional outer ground does not represent extra housing or playable streets. Buildings and character art are greyboxes.

The scene has five stops, twelve clues, four witnesses, and Kaelen's door at the west cottage. Three cat-only NavMesh links cross short hedges. Dave's renderer is hidden while crossing. Both ends leave paw prints and play a spatial bell. The director uses proximity, sight and fresh tracks with a cooldown and per-stop escape limit. The end of the day limits escapes and favors the greenhouse. When the player loses the trail, the director can drop a paw print and surface a Kaelen hint.

## Verification

- 40 EditMode and 30 PlayMode tests passed.
- All 20 directed stop routes are complete in the park NavMesh.
- The automated park test crosses a cat passage and checks its tracks. Live Play Mode also reported one passage traversal.
- The park recovery test delivers Dave to Kaelen with hunger and initial positions controlled. The live capture used the same setup and reached Won.
- A full unassisted playtest remains the place to judge search difficulty, clue readability and distance between stops.

Use Tools / Where's Dave / Build Park Prototype Gameplay to rebake and wire the scene from the edited blockout. The baker excludes decorative lawn and foliage colliders.
