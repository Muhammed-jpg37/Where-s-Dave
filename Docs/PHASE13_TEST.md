# Phase 13 audio and park playtest

## Audio in the build

Sixteen original temporary WAVs cover the three music loops, park ambience, footsteps on grass and pavement, paper, clue pickup, bowl placement, wrong guess, last-minute bell, sunset, delivery, menu click, and Dave's spatial collar and meow. The master volume is shared with the settings menu. Music crossfades at the middle of the day and at 60 seconds remaining. The pavilion paths use approximate footstep zones. The sounds are synthesized placeholders for playtesting.

## End-to-end result

The automated PlayMode scenario entered the park from MainMenu, walked to Kaelen's photo, inspected it, opened and closed the notebook, and placed the bowl. The game clock ran for the full 480 in-game seconds at accelerated time scale. No clock jumps were used. The score passed through Morning, Evening and FinalMinute. The last-minute event fired once. The day ended with Sunset. A second day restarted with the photo still in the notebook and the Morning loop selected. The existing park delivery test also completed successfully.

41 EditMode and 35 PlayMode tests passed. The full-day test checks clip availability, sound-source configuration and game transitions. It does not measure perceived loudness or model a first-time human search. Use normal speed on headphones or speakers to assess rhythm, volume balance, repeated sounds and the clarity of Dave's location.

## Player checks

- Hear grass and paved steps at their respective park locations. Listen for paper, clue and bowl cues.
- Approach Dave during a stop activity, then move away. Check that the meow and collar fall off with distance.
- Pause the day and confirm music softens. Check that one sunset bell plays in the last minute.
- Win by walking Dave to Kaelen. Check the delivery jingle and that music fades on the outcome screen.

## Live capture notes

A second accelerated Unity run began at the title and reached Sunset. Captures show the midpoint, final minute and sunset panel. In the narrower Game view, the hint card can overlap the development HUD. Record this for the polish pass. The attached listening reel is assembled from the source WAVs, separate from the Unity mix.
