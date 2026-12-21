# WHERE'S DAVE? · Credits and Licenses

Every external asset, sound, music track, font and code package used in the game, recorded at import time.

| Asset | Type | Source / link | License | Used for | Added (date, by) |
| :-- | :-- | :-- | :-- | :-- | :-- |
| Universal Render Pipeline 17.6 | Unity package | Unity Package Manager | Unity Companion License | Rendering | 08.12.2026 (template) |
| Input System 1.20.1 | Unity package | Unity Package Manager | Unity Companion License | Player input | 08.12.2026 (template) |
| Cinemachine 6.6 | Unity package | Unity Package Manager | Unity Companion License | Third-person camera | 08.12.2026 |
| AI Navigation 2.0.17 | Unity package | Unity Package Manager | Unity Companion License | NavMesh for Dave / NPCs | 08.12.2026 (template) |
| uGUI 2.6 (incl. TextMeshPro) | Unity package | Unity Package Manager | Unity Companion License | HUD, notebook, menus | 08.12.2026 (template) |
| MCP for Unity 10.3.0 | Editor tool (not in builds) | https://github.com/CoplayDev/unity-mcp | MIT | AI-assisted editor automation | 08.12.2026 |

External art and sound sources are recorded below.
CC0 packs keep their license file in `Docs/third_party/`.

## Witness dialogue · 17 December 2026

Optional external runtime downloaded separately by the player. [Qwen2.5 0.5B Instruct GGUF Q4_K_M](https://huggingface.co/Qwen/Qwen2.5-0.5B-Instruct-GGUF) by Qwen, Apache 2.0. [llama.cpp b13413](https://github.com/ggml-org/llama.cpp/releases/tag/b13413) by ggml contributors, MIT. No weights or server binaries in the repository. Witness figures are Unity primitives assembled by Codex.

**Replaced 21.12.2026:** [Qwen3-4B GGUF Q4_K_M](https://huggingface.co/Qwen/Qwen3-4B-GGUF) by Qwen, Apache 2.0, with the Vulkan build of the same llama.cpp release (MIT). At first downloaded separately; since the same day part of the repository through Git LFS (see "Dialogue package").

## Phase 12 menu art

ParkArtwork.png is the park layout illustration generated in ChatGPT ImageGen from the user's approved neighborhood concept. It is cropped in the title menu.

## Phase 13 audio

All 16 temporary game audio files were synthesized for Where's Dave by Codex using Tools/Generate-PlaceholderAudio.py. They use original programmed plucks, tones and seeded noise. No samples, recorded voices, external sound libraries or existing songs were used.

**Partly replaced 21.12.2026:** steps, meow, ambience and music are recordings now (see "Recorded sounds"). Bowl, click, clue, collar, delivery, bells, paper and the losing sounds are still these synthesized files.

## Phase 14 art · 18 December 2026

| Asset | Creator | Source | License |
| --- | --- | --- | --- |
| Cat, animated | Quaternius | [Ultimate Animated Animal Pack Vol. 2](https://hydecogames.com/art/packs/quaternius-animated-animals-vol2/) | CC0 1.0 |
| Casual_2, Suit, Casual, Formal and Casual_Hoodie characters | Quaternius | [Ultimate Modular Men](https://quaternius.com/packs/ultimatemodularcharacters.html) and [FreeModels distribution](https://github.com/agentkaerf/FreeModels) | CC0 1.0 |
| Seven house and shop exterior variants | Kenney | [City Kit Suburban](https://kenney-assets.itch.io/city-kit-suburban), [CC0 mirror](https://github.com/petroulacl/fps-buildings-env-kit) | CC0 1.0 |
| glTFast 6.22.0 | Unity Technologies | Unity Package Manager | Apache 2.0 |

Source license files and the model distribution README are included alongside the imported assets. Dave's grey fur was remapped to the existing orange material and his original red collar was resized for the model. The house assets use Kenney's color atlas.

## Phase 15 effects

The two particle textures (star sparkle and Z glyph) were generated procedurally by Codex for Where's Dave. URP particle and Lit shaders supply their rendering and greenhouse glow. No external particle assets were used.

Phase 16 also uses the Casual_Hoodie model for the player, with the same CC0 character-pack attribution. Its idle, walk and run clips follow the original CharacterController speed settings.

## Kaelen · 21 December 2026

Kaelen uses the "Formal" character from Quaternius [Ultimate Modular Women](https://quaternius.com/packs/ultimatemodularwomen.html), CC0 1.0, via the [FreeModels distribution](https://github.com/agentkaerf/FreeModels). Dress and hair were recolored; bun, glasses and apron are Unity primitives added by `KaelenBuilder`.

## Dialogue package · 21 December 2026

- Qwen3-4B Q4_K_M (Qwen, split into two files) and Qwen3-1.7B Q4_K_M (Qwen, quantized by [Unsloth](https://huggingface.co/unsloth/Qwen3-1.7B-GGUF)), Apache 2.0. License text in `DaveDialogue/`.
- llama.cpp b13413 (MIT), LLVM OpenMP runtime (license file included), Microsoft Visual C++ runtime (redistributable files).

## Park props · 21 December 2026

Fences, flowers, grass, lamps, benches, mailboxes, crates, name boards, bicycle, tea table, kittens and the neighbors' aprons, mustaches and sleeves are built from Unity primitives by our own editor scripts (`ParkDecor`, `ParkKittens`, `NeighborLooks`, written with Claude). No external asset was added.

## Recorded sounds · 21 December 2026

All CC0 1.0, from OpenGameArt.org. Details in `Docs/third_party/OpenGameArt-CC0-Sounds.txt`.

| File | Work | Author |
| --- | --- | --- |
| GrassStep*, PavedStep* | [Fantozzi's Footsteps](https://opengameart.org/content/fantozzis-footsteps-grasssand-stone) | Fantozzi (submitted by qubodup) |
| Meow, Meow2, Purr | [Cat Purr & Meow](https://opengameart.org/content/cat-purr-meow) | Kerzoven |
| Meow3 | [Kitten Mew](https://opengameart.org/content/kitten-mew) | AntumDeluge |
| ParkAmbience | [Forest Ambience](https://opengameart.org/content/forest-ambience) | TinyWorlds |
| Morning (also menu) | [Etirwer](https://opengameart.org/content/etirwer) | Kistol |
| Evening | [Just You and Me (Guitar)](https://opengameart.org/content/just-you-and-me-guitar) | Pro Sensory |
| FinalMinute | [Sunset Plains](https://opengameart.org/content/sunset-plains) | Yoiyami |
