# Phase 16 · Balance, learning and polish

## Balance sample

Twelve seeded, 480-second utility simulations used the park's actual NavMesh path lengths, configured walk speed, decision delay and randomized activity durations. The sample produced 7–9 stop visits per day (mean 8.0), covered 4–5 distinct stops (10 of 12 covered all five), and spent 196–254 seconds at stops (mean 229.7 s, 47.9% of the day). The initial grocery arrival is intentional, while subsequent routes differ. No direct human first-attempt win rate can be inferred from this model. Base movement, clock, guess, bowl and activity timings remain at the approved GDD values because the route sample and existing recovery checks support them. The 60–70% human first-attempt win-rate target still needs team playtests.

| Run-local successful tactic | Adaptation |
| --- | --- |
| Two fresh paw-print or fur observations inspected while running | One extra escape per stop and 0.8 × normal escape cooldown. Existing final-minute restriction remains. |
| Correct guess after dwelling within 3 m of a stop for 10 s | That stop is excluded from utility selection for 60 s while an alternative exists. |
| Two food bowls that Dave actually reaches | Hunger threshold rises from 0.5 to 0.6. Failed bowls and wrong guesses do not count. |

A restart creates fresh learning state while preserving notebook evidence under the existing day rules. The F1 AI readout exposes successes, active avoidance and extra escape budget for inspection. The Kaelen hint has a ten-pixel separation beneath the HUD and is hidden while notebook, dialogue or developer controls are active.

The final visual check also replaced the remaining player capsule with Quaternius Casual_Hoodie. A speed blend tree uses the existing 3.5 m/s walk and 6 m/s run. The 1.8 m CharacterController and camera rig are unchanged. Virtual Unity keyboard W and Shift+W produced exact speeds 3.5 and 6.0 and matching blend values 0.5833 and 1.0. The virtual keyboard was removed and the temporary run-in-background flag restored.

## Verification

The final complete suite passed 46 EditMode and 38 PlayMode tests (84 total, 0 failed, 0 skipped), and the final live console returned zero errors. The learning tests cover thresholds, capped counters, disabled learning, restart, candidate fallback, fresh track/walking/old-track distinctions, unsuccessful and arrived bowls, and failed versus correct camp guesses. Live controlled F1 screenshots verified two successful pursuits, two successful bowls, one extra escape and active camp avoidance. The screenshot state was set for demonstration only; actual event wiring was exercised by the new PlayMode tests.
