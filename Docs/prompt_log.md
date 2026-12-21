# WHERE'S DAVE? · AI Prompt Log (course AI disclosure)

Every AI-assisted step: date, tool, prompt (user's words), what the AI produced, what the team changed or checked.
Every AI-assisted C# file starts with the comment `// AI-assisted: written with Claude (Opus 5.5), reviewed by the team. See Docs/prompt_log.md.`

| Date | Tool | Prompt | Result | Changes / review |
| :-- | :-- | :-- | :-- | :-- |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Unity projesini 6000.6.12f1'e yükselt, GDD'den çalışma planı çıkar" (setup session) | Upgraded project, `Docs/CALISMA_PLANI.md`, `Docs/production_pipeline.md`, `Docs/backoff.md` | Plan reviewed and approved by İlhan |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Kaldığımız yerden devam et" (Phase 0) | Folder layout, 3 scenes, 4 assembly definitions, `IA_Player.inputactions`, `ProjectInfo.cs`, smoke tests `ProjectSkeletonTests.cs` (EditMode, 8 cases) and `SceneSmokeTests.cs` (PlayMode, 3 cases), Docs files | Tests green via MCP; İlhan checks the structure in the editor (gate ✋) |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Faz 1'e geç" | `PlayerSettings.cs` (+ asset `SO_PlayerSettings`), `IPlayerInputSource.cs`, `PlayerInputReader.cs`, `PlayerController.cs`, `PlayerCameraController.cs`, editor `PlayerRigBuilder.cs`, `PF_Player`, TestRange rig, tests `PlayerSetupTests.cs` (3) and `PlayerMovementTests.cs` (4) | Cinemachine 6 API checked with reflection first; `PlayerSettings` name clashed with `UnityEditor.PlayerSettings` → `using` alias in editor-side files. Tests green; İlhan tests the feel (gate ✋) |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Kamera biraz aşağıya bakıyor gibi geldi bana karakteri daha tepeden görmesi lazım. Onu düzeltelim ve ss ile kontrol sağlayalım" | Found null settings reference in TestRange (builder bug, debug.md Bug 2); fixed `PlayerRigBuilder`, added error logs + EditMode check; pitch 32°, range 5–70° | Verified by failing-then-passing test, runtime values and screenshot |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "... ardından faz 2'ye geçebilirsin. Bu arada son teslim tarihi 22 aralık ona göre kendini ayarla." | Deadline schedule; `NeedWeights.cs`, `StopDefinition.cs`, `StopMarker.cs`, `LevelAnchor.cs`, editor `NeighborhoodBuilder.cs`, `PlayerRigBuilder.PlaceRig`, 5 `SO_Stop_*`, Neighborhood greybox + NavMesh, `NeighborhoodTests.cs` (9), `Docs/level-design.md` | Layout read from the GDD sketch (page 8); greenhouse placement decision documented; tests + screenshots checked |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Oyuna zıplama eklemeyi düşünüyorum onu ayarla." | Jump action (Space / gamepad South; gamepad Interact moved to North), `PlayerSettings` jumpHeight 1.0 m, coyote 0.12 s, buffer 0.12 s, `PlayerController.UpdateJump` (v = sqrt(2·h·|g|)), `Jumped` event, tests: apex ≈ 1 m + landing, no double jump | EditMode 21/21, PlayMode 9/9; GDD change log entry (Docs/GDD/gdd.md) |
| 08.12.2026 | Claude Code (Opus 5.5) | "gddnin dışına çıkmaya karar verip yeni şeyler eklediğimizde gddyi de ona göre güncelleyip proje dosyalarına ekle" | `Docs/GDD/gdd.md`: full midterm GDD as Markdown (all sections, AI Tool Plan, technical plan) with v1.1 changes marked and a change log; 6 diagrams extracted from the PDF to `Docs/GDD/images/`; original PDF copied as `MetinGiriniz_Midterm_GDD_v1.0.pdf`; rule added to CLAUDE.md | Text taken from the PDF (pymupdf), checked section by section |
| 08.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Faz 3'e de geçebilirsin temel mekanikleri oturt" | `DaveSettings.cs` (+ SO_DaveSettings), `StopSelectors.cs` (IStopSelector, RandomStopSelector, StopChoiceContext), `DaveBrain.cs`, `DaveDebugOverlay.cs`, editor `DaveBuilder.cs`, `PF_Dave`, tests `DaveSetupTests.cs` (5) + `DaveBrainTests.cs` (2) | Tests green; real-value run checked by runtime reads + screenshots; GDD v1.1 change log updated |
| 09.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "bazı duvar kapı birleşim yerleri iç içe geçme görüntüsü oluşturuyor onların tamamını tespit edip düzeltmeni istiyorum" | Editor `CoplanarFaceChecker.cs` (+ menu), EditMode `ZFightingTests.cs` (2 cases), coordinate fixes in `NeighborhoodBuilder.cs` (gate posts, hedge, greenhouse and fence corners) | Test red (33 pairs) before the rebuild, green after; all tests green; gate close-up screenshot checked (debug.md Bug 3) |
| 09.12.2026 | Claude Code (Opus 5.5) + MCP for Unity | "Devam edebilirsin" (Phase 4) | `GameSettings.cs` (+ SO_GameSettings), `DayTimer.cs`, `DayClock.cs`, `DaySunLight.cs`, `GameManager.cs`, `GameDebugOverlay.cs`, editor `GameSystemsBuilder.cs`, Esc change in `PlayerCameraController.cs`, tests `DayClockTests.cs` (7) + `GameManagerTests.cs` (5) | One test had a wrong expected value (my arithmetic), fixed in the test; light tint raised 0.35 → 0.6 and sky dimming added after evening screenshots; GDD v1.1 change log updated |
| 09.12.2026 | Claude Code (Opus 5.5) + web research | "Alien isolation oyunundaki xenomorph'un map içerisinde nasıl çalıştığı ve oyuncuyu takip sistemini internet üzerinden araştırmanı ve bunu takip değil tam tersi kaçma olarak bizim oyunumuza nasıl entegre edebileceğini düşünüp bana bir rapor oluşturmanı istiyorum" | `Docs/research/dave_evasion_report.md` (research summary + evasion design in layers A/B/C), `Docs/backoff.md` handoff | Sources listed in the report; all numbers are our own starting proposals (the articles give no thresholds); waiting for the team decision before any GDD/code change |
| 09.12.2026 | Claude Code (Opus 5.5) | "1. A katmanı fazlara girsin 2. B katmanı büyük haritayla birlikte yapılsın 3. C katmanı vakit kalırsa olarak kalsın ama yüksek öncelikli olsun 4. Önerin uygundur ... Cevaplarıma göre başta backoff olmak üzere dokümanları güncelle" | Docs only: backoff, living GDD 5.1b + change log, pipeline rows / schedule / cut list, CALISMA_PLANI SO list, level-design, report status, PROGRESS | Decisions written as the user gave them; no code changed |
| 16.12.2026 | Codex | “oluşturalım ayrıca bi de llm kuralları için md oluştursana” | Codex guide, runtime LLM rules and Phase 8 scope update | Documentation only, runtime verification pending |
| 16.12.2026 | Codex + Unity MCP | f1'e basınca mouse ile kontrol edilebilen bi panel ui çıksın | Added DevGym, separate UI Toolkit panel and documentation | Verified in Play Mode with existing overlays intact |
| 17.12.2026 | Codex + Unity MCP | oke bunları da ekleyebilirsin | Added free camera, NavMesh, route, distance, panel styling and PlayMode tests | Both scene cases passed via MCP coroutine execution |
| 17.12.2026 | Codex + Unity MCP | oke doke oluştur branchi ardından hallet | Phase 5 checkpoint, clue assets, notebook, tools and tests | Paused at user request pending playthrough |
| 17.12.2026 | Codex + Unity MCP | faz 5i kendi dalında bitir,bitirince merge et ve pushla | Improved prompt, added collision-checked route test and updated GDD | All 58 tests passed. Bell volume awaits human review. |
| 17.12.2026 | Codex and Unity MCP | Faz 6 ve ardından Faz 7 | Verified prototype in Neighborhood with accelerated clock | Sunset, movement, pause and restart passed |
| 17.12.2026 | Codex and Unity MCP | Faz 7’ye geç, her faz sonunda ss ve rapor at bana | Implemented utility, navigation, tracks, activity and debug tools | 62 tests passed. Player review pending. |

## 17 December 2026 · Phase 8

User requested Phase 8. Codex authored the runtime, witness primitives, dialogue layout, tests, local setup and docs. No human review claimed. Qwen2.5-0.5B-Instruct Q4_K_M via llama.cpp b13413 in Neighborhood Play Mode. System instruction asks for the named speaker, English, an observation ID and a short variation of one approved account. No tools. First model response Bram2 in 689 ms, grocery only. A request for live coordinates also returned only the grocery sighting in 652 ms. Offline repeat kept one canonical note. Pre-review wording had a redundant preposition, corrected in the formatter.

## 17 December 2026 · Phase 9

User requested Phase 9. Codex authored the gameplay HUD, field notes tabs and map, dialogue presentation and UI handoff. Unity MCP verified live HUD, map and Qwen dialogue. Human UI review pending.

## 17 December 2026 · Phase 10

Codex implemented the recovery loop, senses, notebook guesses, outcome feedback and regression tests. The live verification uses a reproducible hungry Dave setup near Kaelen and the normal follow logic. Human playtest pending.

## 17 December 2026 · Phase 10b

Codex used the approved park illustration as a blockout reference, wired the scene and implemented the cat passages, director and regression tests. Human playtest pending.

## 17 December 2026 · Phase 11

Codex implemented day-scoped notebook carry-over, Kaelen's midday hint, fixed-route fallback and timed recovery sleep. Codex reproduced and removed park decal occlusion and added regression coverage. Human playtest pending.

## 17 December 2026 · Phase 12

Codex implemented the title, pause, settings and outcome menus, preference storage and tests. The title uses the previously generated park illustration. Menu and outcome layouts were visually checked in Unity. Human review pending.

## 17 December 2026 · Phase 13

Codex generated the placeholder score and sound effects, routed events to their scene audio sources and wrote an accelerated full-day playtest. The meow and ambient sounds are synthesized placeholders. Human volume and sound-quality review pending.

## 18.12.2026 · Phase 14 (Codex)

User asked for autonomous phase-by-phase progress, automated tests, screenshots, direct main commits and pushes without waiting for approval. Selected CC0 Quaternius cat and character models, and Kenney suburban exteriors after the first Quaternius building download returned a quota error. Imported assets through Unity MCP, connected Idle and Walk to actual NavMesh velocity, and added the four witness prefabs. Kept the house physics colliders and NavMesh in place. Live screenshots exposed raised stop decals and an oversized collar; adjusted visual transforms only. Automated regression and live DevGym/park checks are recorded in PHASE14_TEST.md.

## 18.12.2026 · Phase 15 (Codex)

Implemented improved day color and midday peak, sky and ambient gradient driven by the existing clock, greenhouse warm point light and emission, procedural Z and star particles. Live Unity verification found that automatic culling prevented newly created off-screen particle systems from producing particles; switched the small effect systems to AlwaysSimulate. Greenhouse emission is driven by a scene-only runtime material instance. The normal full-day test and controlled screenshots are described in PHASE15_TEST.md.

## 18.12.2026 · Phase 16 (Codex)

Implemented the pre-approved optional Layer C for successful tactics, configured SO_DaveDirector, added focused learning tests and F1 AI readout, and moved the hint card beneath the HUD. Evaluated twelve seeded utility routes with park NavMesh path lengths and existing timings. The sample models route opportunity, not human first-attempt win rate. Details in PHASE16_TEST.md.
A visual review also exposed the remaining prototype player capsule. Codex integrated the existing licensed model family and a speed-driven idle/walk/run controller. Real input bindings were exercised via a virtual Unity keyboard; both target speeds and normalized blends matched the original player settings.

## 18.12.2026 - OTS camera follow-up (Codex)

User requested an improved third-person over-the-shoulder camera and asked to stop before starting any further build. Implemented a camera-relative right shoulder offset, tighter FOV and composition using the existing orbit and collision components. The previous build completed before cancellation and predates the camera changes. All further build work awaits explicit user approval.

## 21.12.2026 · Review, Kaelen, free conversation (Claude, Opus 5.5)

User prompt (short): "oyunu baştan aşağıya incele, bir sürü kez simüle et, tüm eksikleri bul ve çözüm üret; Kaelen'in kendi modeli yok sanırım, kontrol edip düzelt; NPC'ler her şeye yanıt vermiyor, gerekirse model indirip kur; kapsamlı rapor yaz, onayımdan sonra uygula". Claude wrote the simulation bot, the report, KaelenBuilder, WorldLabel and its shader, LocalDialogue, SpeechGuard, TalkProfiles (all character texts) and the tests, and rewrote WitnessTalk.Ask. Qwen3-4B was tested live with trick questions; places it invented led to the filter rules. Human review pending.

## 21.12.2026 · Package A and the shipped model (Claude, Opus 5.5)

User prompt (short): "tüm önerilerinin çözümünü sırayla uygula; modeli depoya da ekle ve oyuna göm, her pc'de çalışsın; her paketten sonra rapor ver ve onay al". Claude wrote the bowl rules, hunger tuning (checked with the simulation bot), ParkHedges, DialogueBuildStep, model selection in LocalDialogue and the tests. Human review pending.

## 21.12.2026 · Package B, look and story (Claude, Opus 5.5)

User prompt (short): "Paket B'ye başla". Claude wrote the story texts from the GDD (opening, tips, ending, loss texts), the intro, tips, kitten and reunion scripts, the day clock, the shared UI style, and the editor builders for the park props and the neighbors' looks, and turned Kaelen's house. Human review pending.

## 21.12.2026 · Visibility target and package C (Claude, Opus 5.5)

User prompt (short): "%35 hedefini tutturmanı istiyorum; Paket C'yi de yap, atlama". Claude measured with the simulation bot when Dave is in view, wrote the rule that a full Dave leaves when watched, the clue picker and the neighbors' lines about clues, the contradiction and map pages, the coded poses and the sound player, chose the CC0 recordings and cut and levelled them with a script. Human review and a listening test pending.

## 21.12.2026 · Package D, delivery (Claude, Opus 5.5)

User prompt (short): "Paket D'ye başla". Claude wrote the release build menu, the self test that plays the finished exe with a virtual keyboard, the README of the delivery folder, and made and tested the Windows build. A playthrough by a person is pending.

## 21.12.2026 · Final report (Claude, Opus 5.5)

User prompt: the course's list of report sections, "Yap abi". Claude measured the dialogue (`DialogueMeasurement`, 122 questions to the large model, 41 to the small one) and wrote the report from the repository (`Docs/Delivery/report/build_report.py`). The outside playtest and two team rows were left open, because no record of them exists. Team review pending.

## 21.12.2026 · Credits, Quit game, neighbor mood (Claude, Opus 5.5)

| Date | Tool | Prompt | Result | What we changed |
| :-- | :-- | :-- | :-- | :-- |
| 21.12.2026 | Claude Code (Opus 5.5) | Muhammed pasted the first two items of the proposed plan (credits page and Quit game; neighbor mood) and wrote: "Sonucu oyunu değişterecek şekilde yap aga sana güveniyorum" | Credits page, Quit game, `NeighborMood.cs`, tone request in `LocalDialogue` and `WitnessTalk`, mood lines for five characters, tests `MoodAndCreditsTests`, `MoodFlowTests`, `DialogueMeasurement.LabelTones` | The design was approved as proposed. No edits by a team member yet |
