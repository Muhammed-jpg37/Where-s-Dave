# Phase 11 recovery and restart

## Player checks

- In ParkNeighborhoodPrototype, start a fresh day and reach 04:00 remaining without a new clue, sighting or track. Kaelen offers a lead based on the notebook without disclosing Dave's current position.
- Collect a clue and speak to a witness. Lose or end the day and choose Try another day. Check Day 2, the saved clue, the witness name and any previous testimony. The timer, guess allowance, daily guess list and latest trail reset.
- Listen to the same witness on a later day. New sightings can be added beside earlier entries, labeled by day. Profile discovery and notebook carry-over are scoped to a day restart in the current level. This is session memory.
- If the preferred path disappears, check the F1 Dave pane for the fixed-route message. The fallback starts near Dave and skips unavailable or unreachable destinations. The existing random choice for utility scores below 0.2 still applies.
- After 60 seconds without meaningful movement, Dave sleeps briefly and then retries navigation. Intentional hiding and waiting at the bowl are excluded from the watchdog.

## Verification

Automated scenarios cover no-path recovery, sleeping after forced lack of movement, a midday lead, and keeping notes while clearing daily state after a real scene reload. The stuck test uses shorter timers. Park coverage also checks that a decorative stop decal does not block Bram's sighting.
