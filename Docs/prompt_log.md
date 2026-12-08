# WHERE'S DAVE? · AI Prompt Log (course AI disclosure)

Every AI-assisted step: date, tool, prompt (user's words), what the AI produced, what the team changed or checked.
Every AI-assisted C# file starts with the comment `// AI-assisted: written with Claude (Opus 5.5), reviewed by the team. See Docs/prompt_log.md.`

| Date | Tool | Prompt | Result | Changes / review |
| :-- | :-- | :-- | :-- | :-- |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Unity projesini 6000.6.12f1'e yükselt, GDD'den çalışma planı çıkar" (setup session) | Upgraded project, `Docs/CALISMA_PLANI.md`, `Docs/production_pipeline.md`, `Docs/backoff.md` | Plan reviewed and approved by İlhan |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Kaldığımız yerden devam et" (Phase 0) | Folder layout, 3 scenes, 4 assembly definitions, `IA_Player.inputactions`, `ProjectInfo.cs`, smoke tests `ProjectSkeletonTests.cs` (EditMode, 8 cases) and `SceneSmokeTests.cs` (PlayMode, 3 cases), Docs files | Tests green via MCP; İlhan checks the structure in the editor (gate ✋) |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Faz 1'e geç" | `PlayerSettings.cs` (+ asset `SO_PlayerSettings`), `IPlayerInputSource.cs`, `PlayerInputReader.cs`, `PlayerController.cs`, `PlayerCameraController.cs`, editor `PlayerRigBuilder.cs`, `PF_Player`, TestRange rig, tests `PlayerSetupTests.cs` (3) and `PlayerMovementTests.cs` (4) | Cinemachine 6 API checked with reflection first; `PlayerSettings` name clashed with `UnityEditor.PlayerSettings` → `using` alias in editor-side files. Tests green; İlhan tests the feel (gate ✋) |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Kamera biraz aşağıya bakıyor gibi geldi bana karakteri daha tepeden görmesi lazım. Onu düzeltelim ve ss ile kontrol sağlayalım" | Found null settings reference in TestRange (builder bug, debug.md Bug 2); fixed `PlayerRigBuilder`, added error logs + EditMode check; pitch 32°, range 5–70° | Verified by failing-then-passing test, runtime values and screenshot |
