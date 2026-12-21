# Where's Dave?

**Team Metin Giriniz:** Muhammed Kaya (gameplay, player controls, AI), Özgür Güneş Akkuş (documents, UI, level design), İlhan Türk (writing, dialogue, audio), Hüseyin Cem Kapçık (3D art, lighting)

**Pitch:** Kaelen's cat Dave is missing again. Question the neighbors, compare what they say with the clues, and bring him home before sunset.

Final project for the course Game Studio: AI in Game Development. Windows, single player, one day lasts 8 minutes.

![A neighbor who trusts the player](Docs/Delivery/report/talk_trust.jpg)

## 1. How to run the build

You need a 64-bit Windows PC with about 8 GB of free disk space (the zip and the extracted game). Unity, an account and an internet connection are not needed.

1. Download `MetinGiriniz_Final_Build.zip`.
2. Right-click the zip, choose **Extract All** and pick a folder on your own disk. Do not start the game from inside the zip.
3. Open the folder `Game` and double-click `WhereIsDave.exe`.
4. Windows may show "Windows protected your PC", because the game is not signed. Click **More info**, then **Run anyway**.
5. Press **Play**. Kaelen explains what to do; tips follow during the first day.

| Key | Action |
| :-- | :-- |
| W A S D, mouse | Walk, look around |
| Shift, Space | Run (Dave hears it), jump |
| E | Inspect a clue, talk to a neighbor, call Dave at the bowl |
| F | Put down a food bowl |
| Tab | Notebook with clues, statements, map and guesses |
| Esc | Pause, settings, main menu, quit |

**Goal:** find Dave, wait until his sign says HUNGRY, put a bowl near him, call him with E and walk him to Kaelen's door. Three wrong guesses or the sunset end the day.

## 2. The AI feature

The five neighbors talk through a **language model that runs locally on the player's PC**. The player can type anything.

- **It changes the game.** The model judges the tone of every typed message. Two different kind messages earn a neighbor's trust: they tell a habit of Dave's, which goes into the notebook and earns a food bowl. Rude words make them fall silent for 45 seconds; an apology ends that at once.
- **The code decides.** What a neighbor saw, what they may tell and what a tone leads to is C#. The model's answers are checked for invented places and times before they are shown.
- **Model:** Qwen3-4B (Q4_K_M). Slower PCs automatically get Qwen3-1.7B, at last without the graphics card. Both are Apache 2.0 and run with llama.cpp (MIT).
- **Setup:** none. The model is in `Game/DaveDialogue` and starts with the game. It needs about 15 to 60 seconds to load, about 3 GB of memory and 3 GB of video memory. There is no key file, because no online service is used.
- **Without the model** (still loading, too slow, or the folder `DaveDialogue` deleted) the neighbors use written lines and word lists. The game can be finished either way.

Details: [Docs/LLM_RULES.md](Docs/LLM_RULES.md).

## 3. Unity version and packages

**Unity 6000.6.12f1.** Main packages (full list: [Packages/manifest.json](Packages/manifest.json)):

| Package | Version |
| :-- | :-- |
| Universal Render Pipeline | 17.6.0 |
| Input System | 1.20.1 |
| Cinemachine | 6.6.0 |
| AI Navigation | 2.0.17 |
| uGUI | 2.6.0 |
| glTFast | 6.22.0 |
| Test Framework | 1.8.0 |
| MCP for Unity (editor only) | 10.3.0 |

To open the project:

1. Install [Git LFS](https://git-lfs.com) first; the model files (3.5 GB) are stored with it. A ZIP download from GitHub does not contain them.
2. `git clone https://github.com/Muhammed-jpg37/Where-s-Dave.git`
3. Open the folder with Unity 6000.6.12f1 and start `Assets/_Project/Scenes/MainMenu.unity`.
4. If the neighbors only use written lines, run `Tools/Start-DaveModel.ps1`; it fetches missing model files.

Build: **Tools > Where's Dave > Build Windows Release**. Tests: **Window > General > Test Runner**.

## 4. Known bugs

- The neighbors sometimes answer a Turkish question partly in Turkish, although they should speak English.
- When the check removes a sentence, the rest of an answer can sound odd.
- The model can misread a tone. In our test it named 30 of 32 correctly.
- The game reacts to the first messages with written lines while the model is still loading.
- Windows shows a warning at the first start, because the game is not signed.
- Only Windows is supported, and the interface is in English only.

## More

[Game design document](Docs/GDD/gdd.md) · [Prompt log](Docs/prompt_log.md) · [Credits and licences](Docs/credits.md) · [Final report](Docs/Delivery/MetinGiriniz_Final_Report.pdf)
