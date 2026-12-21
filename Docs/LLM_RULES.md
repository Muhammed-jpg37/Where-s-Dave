# Runtime dialogue rules

**Rewritten 21.12.2026 (GDD v1.7).** The player can say anything to the four witnesses and Kaelen, and they answer in character. The earlier version (17.12.2026) could only pick one of a dozen fixed sentences.

## Running it
- `./Tools/Start-DaveModel.ps1` downloads the model once (about 2.5 GB) into `DaveDialogue/` (git-ignored). For a build: `./Tools/Start-DaveModel.ps1 -Target "<folder of the exe>"`.
- The game finds that folder next to the exe (in the editor: the project root), starts the server hidden and stops it on quit. It listens on 127.0.0.1:18085 only. No cloud, no key, no cost.
- Model: Qwen3-4B Q4_K_M (Apache 2.0). Server: llama.cpp b13413, Vulkan build (any modern GPU, falls back to the CPU).
- Without the folder everything still works: written lines from `Resources/SO_TalkProfiles`.

## Who decides what
| Part | Decided by |
| :-- | :-- |
| What a witness saw, whether they tell it, Isolde's wrong stops, Aleric's lock | C# (`WitnessMemory`) |
| What goes into the notebook | C#: always the approved sentence, once |
| Wording, small talk, character | The local model, or the written lines |
| Personas, rules text, written small talk | Data: `SO_TalkProfiles` (edit in the Inspector) |

1. `SpeechGuard.AboutCat` sorts the player's text. Questions about Dave go to the witness memory. Everything else is small talk, and the model is not given the sighting at all.
2. The prompt holds the persona, the setting, the approved sighting and the last three turns. Never Dave's real position or other witnesses' memories.
3. `SpeechGuard.Filter` drops every sentence that places the cat somewhere C# did not approve (denials too), every time that was not approved, and talk about being an AI. At most 3 sentences / 260 characters.
4. If the reply does not pass on the approved sighting, C# puts the approved sentence in front.
5. Nothing usable, timeout (12 s), no model, or a closed dialogue: the written line is used, or the late reply is dropped.

## Limits
- The filter works on English place words. The characters answer in English even if the player writes Turkish.
- The filter reads words, not meaning: a vague hint without a place word can still pass.
