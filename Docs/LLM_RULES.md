# Runtime dialogue rules

**Rewritten 21.12.2026 (GDD v1.7).** The player can say anything to the four witnesses and Kaelen, and they answer in character. The earlier version (17.12.2026) could only pick one of a dozen fixed sentences.

## Running it
- `DaveDialogue/` (3.5 GB, Git LFS) is part of the repository. If a clone only has pointers: `./Tools/Start-DaveModel.ps1` (runs `git lfs pull`). A GitHub ZIP download does not contain the models. `DialogueBuildStep` copies the folder next to the exe after every build.
- The game finds that folder next to the exe (in the editor: the project root), starts the server hidden and stops it on quit. It listens on 127.0.0.1:18085 only. No cloud, no key, no cost.
- Models: Qwen3-4B Q4_K_M in two parts, and Qwen3-1.7B Q4_K_M (Apache 2.0). Server: llama.cpp b13413 with Vulkan (falls back to the CPU) and the Visual C++ runtime files.
- The game picks the model: 4B first; less than 7 GB memory, a crash, or a test answer slower than 7 s means 1.7B, at last without the GPU. Measured with 4 CPU threads and no GPU: 4B 3-7 s, 1.7B 1-3 s per answer.
- Windows x64 only. Without the folder everything still works: written lines from `Resources/SO_TalkProfiles`.

## Who decides what
| Part | Decided by |
| :-- | :-- |
| What a witness saw, whether they tell it, Isolde's wrong stops, Aleric's lock | C# (`WitnessMemory`) |
| What goes into the notebook | C#: always the approved sentence, once |
| Tone of a typed message (friendly, neutral, rude) | The local model, or the word lists in `SO_WitnessSettings` |
| What a tone leads to: trust, silence, forgiveness | C# (`NeighborMood`) |
| Wording, small talk, character | The local model, or the written lines |
| Personas, rules text, written small talk | Data: `SO_TalkProfiles` (edit in the Inspector) |

1. `SpeechGuard.AboutCat` sorts the player's text. Questions about Dave go to the witness memory. Everything else is small talk, and the model is not given the sighting at all.
2. The prompt holds the persona, the setting, the approved sighting and the last three turns. Never Dave's real position or other witnesses' memories.
3. `SpeechGuard.Filter` drops every sentence that places the cat somewhere C# did not approve (denials too), every time that was not approved, and talk about being an AI. At most 3 sentences / 260 characters.
4. If the reply does not pass on the approved sighting, C# puts the approved sentence in front.
5. Before the answer, `LocalDialogue.Classify` asks for the tone of what the player typed (one word, temperature 0). Any other word counts as neutral; on a timeout or error the word lists decide and the written line is used. Showing a clue or an empty question is never judged.
6. Nothing usable, timeout (12 s), no model, or a closed dialogue: the written line is used, or the late reply is dropped.

## Limits
- The filter works on English place words. The characters answer in English even if the player writes Turkish.
- The filter reads words, not meaning: a vague hint without a place word can still pass.
