# Phase 17 Windows build — 18.12.2026

- User approved deleting the previous Builds/Phase17 and rebuilding at D:\Builds\UnityBuilds\WhereIsDave.exe.
- Old target verified and removed. Windows 64-bit release build succeeded in 26.23 s, reported 110.99 MB, 0 errors and 6 warnings.
- Standalone fullscreen title menu opened and mouse Play successfully loaded the park. OTS framing and mouse orbit visibly verified. Sunset clock advanced. Development HUD absent.
- Standalone keyboard movement and Escape could not be verified using remote key injection. Existing 84 automated tests passed on the camera source commit. Manual keyboard and full human playthrough remain pending.
- Build binaries are outside the repository. Any further build needs the user's approval.

# Release 1.0.0 — 21.12.2026 (replaces the build above)

- Approved by the user ("Paket D'ye başla"). Windows 64-bit, Mono, menu + park only: 0 errors, 6 warnings, 140 s, 148 MB + 3.5 GB dialogue model. Folder `Builds/WheresDave/Game`.
- `AutoPlay` checks with virtual key presses: menu, music in the build, two scenes, opening talk (Space), pause (Esc), jump, WASD walking, E for clue and talk, notebook (Tab), a free question, food bowl (F), calling Dave (E), walking him home, the ending, another day, no errors in the log.

| Run | Window | Result |
| --- | --- | --- |
| Delivery folder | 1600x900 | All checks passed, model ready after 27 s, Dave home at 10:38 |
| Folder "Özgür Ğüneş İş" | 1280x720 | All checks passed, model ready after 36 s, Dave home at 10:39 |
| Without `DaveDialogue` | 1024x768 | Only the two model checks failed, as expected; written lines were used and the day was won |

- The server process ends with the game. Not tested: a second computer, 4K, fullscreen by eye, sound by ear, a person playing.
