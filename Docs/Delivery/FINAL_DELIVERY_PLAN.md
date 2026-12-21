# WHERE'S DAVE? · Final delivery: work plan for the next agent

Written 21.12.2026 by Claude (Opus 5.5). It assumes you know nothing about the earlier sessions.
**None of the steps below has been started.** Nothing in the game or the documents was changed for this request yet; only this file was written.

## 0. The task

İlhan (the user) asked on 21.12.2026, about the course PDF
`C:\Users\Administrator\Downloads\Game Studio AI in Game Development — Final Project Guide.pdf`:

> Bu pdfdeki "Deliverables" kısmını incele ve şuan hazır olmayıp henüz yapmadığımız her şeyi tamamla, tamamlarken hocanın tüm kriterlerini karşıladığından emin ol. Ardından tüm deliverables'leri tek bir rar'da birleştirip masaüstüne koy.

So: finish every missing deliverable, meet all of the instructor's criteria, then put everything in one `.rar` on the Desktop.
Dates in the guide: demo day and feature freeze **22.12.2026**, final upload on Uzem **25.12.2026**. After the freeze only fixes and polish are allowed.

### Working rules the user has set
- Talk to the user in **Turkish only**. Docs, code, asset names and in-game text are in English.
- Read `CLAUDE.md` (Codex: `AGENTS.md`) and `Docs/backoff.md` first. Plan first, report each step.
- Commit to `main` from the command line after each working step. **Never push; the user pushes.**
- No full-screen desktop control for routine work (git, editor clicks).
- No API keys in the repository. The dialogue must keep its offline written fallback.
- Values live in ScriptableObjects, not in code. A design change goes into `Docs/GDD/gdd.md` (now v1.10) in the same task: change the section, mark it, add a change-log row.
- Every AI-assisted script says so in its first line; prompts go to `Docs/prompt_log.md`; external assets go to `Docs/credits.md` with source and licence.
- **A new Windows build needs the user's approval before it starts.** They approved release 1.0.0, and were told they would be asked again if the game changes. Steps 1 and 2 below change the game, so a new build is needed.
- User information is private; never send it to outside services.

## 1. What exists and what is missing

| # | Deliverable (guide) | State on 21.12.2026 |
| :-- | :-- | :-- |
| 1 | `MetinGiriniz_Final_Build.zip`: Windows build with .exe and model | Exists: `C:\Users\Administrator\Downloads\MetinGiriniz_Final_Build.zip` (3,686,879,119 bytes, release 1.0.0; extracted copy beside it). **Has no credits screen (G9)**, so it must be replaced |
| 2 | GitHub link with README and commits from every member | Repo exists, everything is pushed. **No `README.md` in the root. Hüseyin Cem Kapçık has 0 commits.** An anonymous request to the repo returns 404 (it looks private): the instructor needs access |
| 3 | `MetinGiriniz_Final_Report.pdf`, max 10 pages | Exists, 7 pages: Desktop and `Docs/Delivery/`. Needs updates (step 7) |
| 4 | Gameplay video, `.mp4` or link, 2–3 min | **Missing** |
| 5 | Prompt log, link to a shared sheet or doc | `Docs/prompt_log.md` exists but is **incomplete** (step 6), and it is not shared |
| 6 | `MetinGiriniz_Trailer.mp4`, 30–60 s, 1080p | **Missing** |

Commits per member (origin/main): İlhan 23, Özgür Güneş 23, Muhammed 2, Hüseyin Cem 0.
Commits must come from the people themselves. Do not create commits in another member's name.

### All criteria to check at the end
- G1 exe starts on a PC without Unity · G2 menu → play → ending → menu or quit · G3 midterm core loop complete · G4 a first-time player gets 5–10 minutes · G5 controls taught in the game · G6 feedback on key actions · G7 no blockers · G8 pause and quit from inside the game · **G9 credits screen: team names and roles, AI tools used, third-party assets with licences**
- A1 model called at runtime, triggered by the player · **A2 its result changes what the player can do, see or decide, not just flavour text** · A3 fallback without internet or model, or on a bad reply · A4 code checks the output · A5 asynchronous with a visible waiting state · A6 no keys · A7 response time and memory in the report
- Script headers name the tool **and what it did** (guide example: `// Written with Claude; edited by Ayşe: added the fallback`)
- No `[`, `TO DO`, `FILL` or `confirm` placeholders in report, README or game text
- Report: six sections, at least 3 outside playtesters, changes made because of them, cuts explained, no JSON or raw dumps
- Every file name starts with `MetinGiriniz_`

## 2. Technical background

- Unity **6000.6.12f1**, project folder `C:\Users\Administrator\Where is Dave`. On 21.12 the editor was closed. If it is open, use Unity MCP; if it is closed, use batch mode:

```bash
U="/c/Program Files/Unity/Hub/Editor/6000.6.12f1/Editor/Unity.exe"
"$U" -batchmode -projectPath "C:/Users/Administrator/Where is Dave" -runTests -testPlatform EditMode -testResults Logs/edit.xml -logFile Logs/edit.log
"$U" -batchmode -quit -projectPath "C:/Users/Administrator/Where is Dave" -executeMethod WhereIsDave.EditorTools.ReleaseBuilder.Build -logFile Logs/build.log
```

- Do not add `-quit` to a test run. Unity deletes the project's `Temp/` when it starts and exits: keep files in `Logs/` (git-ignored).
- Tests: EditMode 62; PlayMode 45, plus 2 that only run by name (`BalanceSimulation.PlayDays`, `DialogueMeasurement.AskEverybody`).
- After a PlayMode run check `git diff ProjectSettings` (`m_EnterPlayModeOptions` must be 0) and that no `Assets/InitTestScene*` is left.
- `ProjectSettings/ProjectSettings.asset` may show as modified with line-ending differences only. Leave it out of commits.
- Release scenes: `MainMenu` and `ParkNeighborhoodPrototype`. The build goes to `Builds/WheresDave/Game/WhereIsDave.exe`; `DialogueBuildStep` copies `DaveDialogue/` (3.5 GB) next to it.
- Self test of a build (plays a whole day with a virtual keyboard, about 65 s, writes `report.txt` and 7 pictures):

```powershell
.\Builds\WheresDave\Game\WhereIsDave.exe -screen-fullscreen 0 -screen-width 1600 -screen-height 900 -autoplay "C:/some/empty/folder"
```

- Dialogue: `LocalDialogue.cs` starts a llama.cpp server on 127.0.0.1:18085 with Qwen3-4B (slower PCs get Qwen3-1.7B, then CPU). `WitnessTalk.cs` builds the prompt and decides what may be told; `SpeechGuard.cs` filters the answer; `TalkProfiles` (`Resources/SO_TalkProfiles.asset`) holds personas and written lines.
- Tools: WinRAR `C:\Program Files\WinRAR\Rar.exe` (creates .rar). No ffmpeg on the PATH. A Python venv with reportlab, pillow, pymupdf, openpyxl and imageio-ffmpeg is at `C:\Users\Administrator\AppData\Local\Temp\claude\s\407667899602\scratchpad\venv`; ffmpeg is `venv\Lib\site-packages\imageio_ffmpeg\binaries\ffmpeg-win-x86_64-v9.0.2.exe`. This is a temp folder; if it is gone, make a new venv and `pip install` the same packages.

## 3. The steps

Steps 1–5 and the choices in them are Claude's design, **not yet seen by the user**. The mood system (step 2) is a new mechanic. Tell the user about it before or while building it.

### Step 1 · Credits screen and quit button (G9, G8)
File: `Assets/_Project/Scripts/UI/GameMenus.cs` (IMGUI, helpers in `FieldUI.cs`).
1. Add credits text as data: a field `credits` in `StoryLines.cs`, filled in `Resources/SO_Story.asset`. An existing asset does not pick up new code defaults reliably, so write the value into the asset.
2. Title menu: a **Credits** button beside Settings/Quit. It opens a readable, scrollable page with a Back button. Check it at 1280x720, 1600x900 and 1920x1080.
3. Content:
   - Team "Metin Giriniz" and roles: Muhammed Kaya (gameplay, player controls, AI), Özgür Güneş Akkuş (documents, UI, level design), İlhan Türk (writing, dialogue, audio), Hüseyin Cem Kapçık (3D art, lighting).
   - AI tools: Claude Code (Opus 5.5), Codex, ChatGPT image generation (menu picture); model in the game: Qwen3-4B and Qwen3-1.7B, Apache 2.0, run by llama.cpp, MIT.
   - Third-party assets with licence, from `Docs/credits.md` and the asset table in `Docs/Delivery/report/build_report.py`: Quaternius (cat, characters), Kenney (houses), glTFast, the seven OpenGameArt sound works, Unity packages.
   - Playtesters: Mahmut, İsmail, Özgür Temür.
4. Pause menu: add **Quit game** next to Main menu, using the existing confirm dialog (`DrawConfirm(…, quit: true)`).
5. Test: credits text names all four members, each AI tool and each asset author, and contains no placeholder.

### Step 2 · The model's result changes play (A2)
Problem: the model only rewords facts that C# has chosen. That is close to the "flavour text" the guide excludes. The guide itself lists "a small model that reads what the player types (friendly, threat, lie) and decides how the world reacts". Proposed design:
1. When the player **types** something (not the automatic first question, not "Show clue"), a short extra request asks the model to label the message with one word: `friendly`, `neutral` or `rude`. Use a few examples in the prompt and about 3 output tokens.
2. Code accepts only those three words; anything else, a timeout or an error counts as neutral. Without a model, word lists in the settings asset decide (A3, A4).
3. Effects, decided by C#, values in `WitnessSettings` and texts in `TalkProfiles`:
   - Two friendly messages: the neighbor trusts you and tells one habit of Dave's, once per neighbor and day. It goes in the notebook through `Book.AddWitness`, which also earns a food bowl.
   - Rude: the neighbor is upset and does not talk about Dave for about 45 s of game time. A friendly message (an apology) ends it at once. It must never block the game for good.
4. Show the mood in the header of the dialogue box (for example "Grocer Bram · friendly / upset") and give a hint in the first-day tip and under the text field, so the player understands that tone matters.
5. Keep it asynchronous with "Thinking…". `llama-server` runs with one slot, so the two requests go one after the other.
6. While there: add `chatbot` to the forbidden role words in `SpeechGuard.Filter` (Isolde once called herself "a friendly chatbot").
7. Tests with a fake `Provider`: friendly twice gives exactly one habit note and one bowl; rude withholds the sighting; an apology ends it; the time limit ends it; a bad label counts as neutral; offline uses the word lists. The fake `Provider` in `WitnessFlowTests` would also receive the label request, so expect to adapt that test.
8. Measure with the real model: extend `DialogueMeasurement` with about 30 labelled messages (friendly, neutral, rude; include Turkish and tricky ones), report the hit rate, and measure response times again, because there is one more request. Config: `Logs/Dialogue/dialogue.txt` = `name,step`; result: `Logs/Dialogue/dialogue_name.tsv`.
9. Update `Docs/GDD/gdd.md` to v1.11 with a change-log row.

### Step 3 · Tests and the new build
1. Run all EditMode and PlayMode tests. Run the balance bot only if the changes touch Dave or the number of bowls the bot gets.
2. Raise the version to 1.1.0. **Ask the user for the build approval**, then build.
3. Run the self test normally, once in a folder with Turkish letters and spaces, and once without `DaveDialogue` (only the two model checks may fail there, and the day must still be won). Make sure no `llama-server` process is left.
4. Build the delivery folder like the one in the old zip: `Game/`, `README.txt` (from `Docs/Delivery/README.txt`, UTF-8 with BOM, CRLF), `prompt_log.md`, `credits.md`, `licenses/`, `GameDesignDocument/`. Leave out `WhereIsDave_BackUpThisFolder_ButDontShipItWithYourGame`. `README.txt` still names 22.12.2026 and version 1.0.0; correct both.
5. Zip as `MetinGiriniz_Final_Build.zip`, check the CRCs, extract it once and start the game from the extracted copy. The prompt log inside must be the finished one, so zip last. Keep the user's old zip in Downloads.

### Step 4 · Gameplay video, `MetinGiriniz_Gameplay_Video.mp4` (2–3 min)
One full session from main menu to the end screen, AI feature clearly visible at least twice, 1080p, with game sound.
1. A person playing and recording with OBS gives the most natural result; offer that to the user. Otherwise record automatically as follows.
2. Put capture code behind a scripting define (for example `WID_CAPTURE`) and build it to a separate folder with `extraScriptingDefines`, so the release stays clean.
   - Picture: at the end of each frame `ScreenCapture.CaptureScreenshotIntoRenderTexture`, then `AsyncGPUReadback`, then raw frames to ffmpeg's input at a constant 30 fps by real time. The image arrives upside down on Direct3D (`vflip`). This includes the IMGUI screens and does not need the window in front.
   - Sound: copy the samples in `OnAudioFilterRead` on the AudioListener to a WAV, then silence the output so the user hears nothing. `AutoPlay` sets `AudioListener.volume = 0`: change that for the capture.
   - Do not use `Time.captureFramerate`: it breaks the timing of the model and the sound.
3. Base the run on `AutoPlay.cs`, but make it look like a player: the camera turns with the walking direction, questions appear letter by letter, pauses long enough to read. `AutoPlay` frees the cursor every frame, and `PlayerCameraController` ignores look input while the cursor is free.
4. Content: menu, Kaelen's request, first clue, notebook map, a friendly free question (AI 1, mood rises, habit unlocked), a rude one or a second neighbor (AI 2, visible effect), search, HUNGRY sign, bowl, follow, ending, back to menu. Small captions may name the AI moments. If the search is too long, speed it up and say so on screen.
5. Watch frames of the finished file and check length, resolution and that the sound track is not silent.

### Step 5 · Trailer, `MetinGiriniz_Trailer.mp4` (30–60 s, 1920x1080)
Separate from the gameplay video. Real in-game footage, music or sound.
- 0–5 s hook, for example Kaelen's line about the missing cat over a shot of Dave slipping through a hedge, or a neighbor lying about feeding him.
- Core loop: clue, notebook, search, bowl, walk home.
- AI feature in action: the player types a question, the neighbor answers, the mood changes.
- End card: game title and "Metin Giriniz".
- Music: one of the CC0 tracks already in the project (credits exist). Titles with ffmpeg `drawtext` or Pillow. Show nothing the game does not have.
- The tools used for the videos go into the prompt log and the credits.

### Step 6 · README, prompt log, script headers
**`README.md` in the repository root**, five sections in this order: 1 title, team, one-line pitch; 2 how to run the build step by step from a clean Windows PC (including the SmartScreen "More info > Run anyway"); 3 the AI feature: local, Qwen3-4B / 1.7B with llama.cpp, nothing to install, 15–60 s to load, about 3 GB RAM and 3 GB video memory; 4 Unity version and packages (`Packages/manifest.json`), and that cloning needs Git LFS; 5 known bugs, stated honestly.

**Prompt log.** One table with date, tool, prompt, result, what we changed; the last column is never empty and never invented.
- 08–09.12 rows are fine. 16–17.12 (Codex) rows exist. The Codex entries for phases 8–16 and all of 21.12 are prose without a "what we changed" entry: turn them into rows.
- Prompts must be exactly as written. The 21.12 entries are shortened; the originals are in Appendix A. The Codex prompts of phases 8–16 are not on this PC: ask Özgür Güneş for them, and until then say in the row that only a summary exists.
- Add rows for this work, the videos and any AI use by other members.
- Also make `MetinGiriniz_Prompt_Log.xlsx`, so the user can upload it to a shared sheet. The midterm GDD already links a sheet (`https://docs.google.com/spreadsheets/d/1uYFs6YMY_fFpw1NdhHSLNVlm9vuHrmT-rmw-PoUeR10/edit`); its first tab is the task board. Creating or sharing an online sheet is the user's step.

**Script headers.** About 115 files start with a generic AI line. Extend each one with what the tool did in that file, for example `// AI-assisted: written with Codex; Claude (Opus 5.5) added the clue picker and the mood. See Docs/prompt_log.md.` Take the facts from `git log --follow` for each file; do not claim edits by a person without evidence. Some files start with a byte order mark: keep it.

### Step 7 · Report
Source: `Docs/Delivery/report/build_report.py` (needs reportlab): `python build_report.py out.pdf`. Copy the result to `Docs/Delivery/` and the Desktop.
- Section 1: say which cuts were made and why (scope control). Only list what the repository supports; the planned order is in GDD section 10 and `Docs/production_pipeline.md`.
- Section 2: mood feature, its prompt, checks and fallback, and the new measurements. Replace the old numbers if they changed.
- Section 4: video and trailer work. Section 5: credits screen, any new asset. Section 6: new commit counts, and Hüseyin Cem's commit once it exists.
- Playtests came before these changes; do not suggest the testers tried the mood system.
- Still at most 10 pages; look at every page as an image.

### Step 8 · Final check and the archive
1. Go through every criterion in section 1 and note how it was verified. Search report, README, prompt log and game text for `[`, `TO DO`, `FILL` and `confirm`. Search the repository and the build folder for keys.
2. Create the archive (the zip and the videos are already compressed, so store them):

```bash
"/c/Program Files/WinRAR/Rar.exe" a -m0 -ep1 "C:/Users/Administrator/Desktop/MetinGiriniz_Final_Submission.rar" "<staging folder>/*"
"/c/Program Files/WinRAR/Rar.exe" t "C:/Users/Administrator/Desktop/MetinGiriniz_Final_Submission.rar"
```

   Contents: `MetinGiriniz_Final_Build.zip`, `MetinGiriniz_Final_Report.pdf`, `MetinGiriniz_Gameplay_Video.mp4`, `MetinGiriniz_Trailer.mp4`, `MetinGiriniz_Prompt_Log.xlsx`, and `MetinGiriniz_Links.txt` (GitHub repository, prompt log).
3. Update `Docs/PROGRESS.md`, `Docs/backoff.md`, `Docs/credits.md` and `Docs/prompt_log.md`, commit, and report to the user in Turkish: done, verified, not verified, how to test, known issues.

## 4. What only the team can do (tell the user)
- Hüseyin Cem makes at least one real commit from their own account; Muhammed's share is small too (2 commits).
- Push. Give the instructor access to the repository, or make it public.
- Share the prompt log as an online sheet or document and put its link in `MetinGiriniz_Links.txt`.
- Update the task board (first tab of the sheet above): nearly every task still says "To do", and one says "owner to confirm".
- Start the final zip on another PC without Unity, and play it once with sound. Neither has been done.
- Check Uzem's upload limit: the archive will be about 3.7 GB.
- Be present on demo day, 22.12.2026.

## Appendix A · Original prompts of 21.12.2026 (İlhan, to Claude Code, Opus 5.5)
Copied from the session transcript. Continue the prompt log with these texts.

1. `Uzun bir aradan sonra Where is Dave oyununa devam edicez. Özgür arkadaşım baya bir çalıştı üzerine o yüzden senden ricam projeyi aç githubdan pushlanmış her şeyi pull yap. Ardından oyuna genel geniş bir analiz çak özgür neler eklemiş neler tamamlanmış ne olmuş oyunun son hali nedir diye bana bir rapor sun sonrasına bakıcaz`
2. `Öncelikle oyunu baştan aşağıya en ince kısmına kadar inceleyip analiz etmeni istersen bir sürü kez simüle etmeni istiyorum. Oyunda bulduğun tüm eksikleri tüm olası geliştirilebilir ve iyileştirilebilir noktaları belirlemeni ve hepsi için çözüm üretmeni istiyorum. Ayrıca kendim farkettim Kaelen yazıo Kaelenin kendi modeli yok sanırım onu bir kontrol edip sorun varsa düzelt. Bir de sanırım npclerle konuşurken kafana göre cevap alamıyorsun her şeye yanıt vermiyorlar gibi gerekirse yapay zeka modeli indirip kur onu da hallet. Tüm analiz ve incelemenin ardından kapsamlı bir rapor yazıp bana ulaştır onayımın ardından çözümleri uygulamaya başlarsın`
3. `Önerilerini beğendim tüm önerilerinin çözümünü sırayla uygula. Teslim boyutu sorunu yok modeli depoya da ekle ve oyuna göm mutlaka her pcde çalışsın direkt. Her paketten sonra bir tur bekleyip rapor verirsin ve sıradaki paket için onay alıp devam edersin`
4. `Paket B'ye başla`
5. `Hedefin olan %35'i tutturmanı istiyorum. Paket C yok muydu arada varsa eğer onu da yap atlama yapma`
6. `Paket D'ye başla`
7. `buildi zipleyip masaüstüne kopyala ve orjinal buildi sil`
8. `Yap abi` (with two screenshots of the guide's report section)
9. `A7 gereksinimi bu. Team contribution konusunda Muhammed Kaya temel kodlama ve player controls gibi mekaniklerde destek verdi yazabilirsin. Hüseyin Cem Kapçık ise 3D alanda oyunun modellenmesi kısmında yardımcı oldu yazabilirsin.` (followed by the notes on the three playtesters; they are in section 3 of the report)
10. The request in section 0, then: `Şuan yapacağın her şeyin adımlarını bir md dosyasının içerisine yaz farklı bir agent'ın sıfırdan okuyup anlayıp yapabileceği şekilde hazırla` → this file.
