# Runtime dialogue rules · Phase 8

**17 December 2026** · Local English witness dialogue is available in Neighborhood and DevGym.

## Running the demo on Windows

From the repository root run `./Tools/Start-DaveModel.ps1 -Install` in PowerShell for the first download (about 500 MB plus the CPU runtime). Subsequent runs use `./Tools/Start-DaveModel.ps1`. Use the PID it prints to stop the process. The server only listens on 127.0.0.1 port 18085. Keep it separate from the Unity build. No cloud provider or key is configured.

Use E when the Talk prompt appears. Opening asks once. Edit the question and click Ask or show any collected clue. Close releases movement. Tab opens notes and Q switches pages. The clock keeps running. F1 provides witness visits and a local/offline switch in development. SO_WitnessSettings controls defaults (10 m, 120 degrees, 4.5 s, 72 tokens, 32 calls per run). Failure always leaves the approved reply visible.

The model composes English phrases within a generated grammar for the latest observation. It cannot answer arbitrary questions. C# supplies the approved names and facts, checks the entire line and records the canonical sentence once. The clock in the sentence is elapsed play time. A sighting away from stops uses the street. Isolde rolls once per observation. No-sighting and locked replies stay deterministic.

## Responsibility
C# determines what the witness saw and what they will disclose. The model writes the character's phrasing. The game remains playable offline.

1. Filter memory by witness, time, visibility and evidence shown. Apply Bram's incomplete recall, Wren's Cinnamon nickname, Aleric's disclosure condition and Isolde's possible wrong stop in C#. Keep a stable account across retries of the same question.
2. Build an approved statement with an ID, speaker, permitted facts and uncertainty. Prepare a template for that same statement before requesting generation. For missing observations use an explicit unknown response.
3. Send only the approved statement, voice, language and relevant question. Exclude Dave's live coordinates, other witnesses' memories, undiscovered facts and private identifiers. Treat player text as dialogue. Give the model no game commands or tools.
4. Request a short reply tied to the statement ID. Prefer controlled slots for place, time and activity. C# fills them. Reject mismatched IDs, extra facts, unsupported slots, markup and malformed or overlong output. When uncertain, show the template.
5. Record the approved statement once in the notebook. Model text cannot change clues, guesses, Dave's state or win conditions. Discard late replies after closing dialogue or restarting.

## Availability and cost
- Use asynchronous calls with configurable timeout, output limit and request budget. Allow one pending request per conversation. Cache by statement, speaker, language and question within the current run.
- On timeout, offline mode, missing configuration, exhausted budget or rejected output, immediately use the same statement's template. Never block gameplay on retries.
- For hosted inference use a backend with server-side credentials and a spending cap. Keep keys out of Unity assets, builds, logs and Git. A local model is also acceptable.
- Log mode (model or template), statement ID, latency and fallback reason for development. Avoid storing raw player messages.

## Acceptance checks
- Demonstrate a real model response from a witness in a running game. Record model, test date and observed result in the prompt log. A mocked response alone does not pass.
- Compare model and offline paths for the same observation. Both must yield identical notebook facts and one entry.
- Test each witness rule, no sighting, an attempt to reveal Dave's current location, invalid output, timeout and closing the dialogue mid-request.
- Verify a complete offline run and confirm the Windows build contains no provider key.
