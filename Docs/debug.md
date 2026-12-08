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

## Bug 1: PlayMode test run turns off domain reload in EditorSettings
- **When I:** (agent) ran the Phase 0 PlayMode smoke tests through MCP `run_tests`.
- **I expected:** no project settings to change.
- **But:** `ProjectSettings/EditorSettings.asset` showed `m_EnterPlayModeOptions: 0 → 1` (DisableDomainReload). With domain reload off, static fields and static events survive between Play sessions, which can hide or cause bugs in GameManager / event code later.
- **Error from the log/console:** none.
- **My prompt:** agent-found.
- **The fix:** set `EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.None` from the editor and saved; the file is back to the committed value `0`.
- **Did it work?** yes: `git diff` shows no change in the play-mode lines of `EditorSettings.asset`. Re-check after every PlayMode test run before committing.
- **Seen again:** Phase 1 PlayMode run (08.12.2026) wrote `1` again; reset the same way. It is the test run (MCP / Test Framework) saving the temporary play-mode option to disk, so the reset is a standing step after each PlayMode run.
