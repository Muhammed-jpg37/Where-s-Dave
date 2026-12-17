# Phase 9 UI handoff for Özgür

| Screen | Current behavior | Review in Unity |
| --- | --- | --- |
| HUD | Remaining guess paws, sunset clock and progress, interaction prompt and clue count | Check readability against bright walls, last-minute red bar and paws after a wrong guess. |
| Field notes | Tab opens a mouse-driven notebook. Q cycles Clues, Witnesses and Map. Each list scrolls. | Check all 12 clues, long testimony, the latest trail, and the five stops in Neighborhood and DevGym. |
| Dialogue | Speaker, answer, optional question, Ask, Show clue and Close. Enter submits a focused question. | Check keyboard focus, mouse lock on close, pending and offline replies, and the evidence button. |
| Developer overlays | Original game and Dave overlays still occupy the top corners. The HUD sits below them in development. | Open F1 and confirm the notebook closes and mouse control stays with the dev panel. |

The screens use cream paper, brown text and dark green headers. The map plots fixed stops from scene markers. Phase 10 owns submitting guesses, so the map currently shows locations. The clock continues while the notebook or a conversation is open. The HUD and panels fit the current game view. Check other window sizes and send feedback on font sizes and map readability before polishing.

Code entry points are FieldUI, Interactor and WitnessTalk. Interactor reads the current notebook and clock. WitnessTalk owns conversation input and uses the existing Phase 8 reply path.
