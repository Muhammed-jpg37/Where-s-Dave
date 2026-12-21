# Where's Dave? – Game Design Document (living version)

**Version 1.11 (living) · last update 21.12.2026** · Team: Metin Giriniz
Master copy of the midterm: [`MetinGiriniz_Midterm_GDD_v1.0.pdf`](MetinGiriniz_Midterm_GDD_v1.0.pdf) (3 November 2026, submitted 07.11.2026).
This file is the **living GDD**: every time the team decides to leave or extend the midterm design, the change is written here in the same task, with a line in the change log below. Places that differ from v1.0 are marked **[v1.1]** or later version tags.

---

## Change log (vs. midterm GDD v1.0)
| Date | Section | Change | Why / decided by |
| :-- | :-- | :-- | :-- |
| 21.12.2026 | 4, 5.2, AI plan | [v1.11] **Neighbors have a mood.** The local model labels the tone of every typed message (friendly, neutral, rude) and C# decides the effect. Two different friendly messages: the neighbor trusts the player and tells a habit of Dave's, once a day (note and food bowl). Rude: silent for 45 s of game time, an apology ends it at once. Without a model, word lists decide. Values in `SO_WitnessSettings`, lines in `SO_TalkProfiles` | The model only reworded facts; the course asks that its result changes play (A2) |
| 21.12.2026 | 9 | [v1.11] **Credits page** in the main menu; **Quit game** in the pause menu | Course requirements G9 and G8 |
| 21.12.2026 | Production | [v1.10] The Windows release holds only the menu and the park. The finished game checks itself: `WhereIsDave.exe -autoplay <folder>` plays a day with a virtual keyboard and writes a report with pictures | Test scenes do not belong in the release; the final build must be tested as a program, not only in the editor (I12) |
| 21.12.2026 | 5.1 | [v1.10] **A full Dave does not like an audience:** if the player watches him from within 13 m for 3.5 s while he is not hungry, he trots off to another stop at 4.6 m/s (or hurries on if he is walking). A hungry Dave, a Dave at a bowl and a Dave held by a correct guess stay. Not in the last minute. Values in `SO_DaveDirector` | Standing beside him until he got hungry beat the search; he was in view 47 % of the day, the target is 35 % (review finding K2) |
| 21.12.2026 | 3, 6 | [v1.10] **The player picks the clue to show.** Every clue concerns one neighbor: that neighbor tells a habit of Dave's (new note at that stop) and the full sighting, so Bram also gives the time and Isolde stops gossiping. Other clues unlock nothing. Lines in `SO_TalkProfiles` | Any clue worked for anyone (I7) |
| 21.12.2026 | 3 | [v1.10] **Contradictions side by side:** two sightings at most 30 s apart at different places stand next to each other on the Witnesses page; all statements are grouped by stop | Promised in section 3, missing in the game (I6) |
| 21.12.2026 | 3, 9 | [v1.10] **Notebook map:** the park drawing with the player, the latest trail and the number of notes per stop. A click on a stop lists its clues and statements | It was a list of numbered squares (I5) |
| 21.12.2026 | 6 | [v1.10] Isolde's wrong stop is any of the other four, at random (chance 50 %) | It was always the same stop (I8) |
| 21.12.2026 | 8 | [v1.10] **Recorded sounds:** meows, purring, footsteps on grass and stone, birds, and three calm guitar tracks (all CC0). Music and effects have their own volume | Synthesized placeholders (I9) |
| 21.12.2026 | 5.1, 8 | [v1.10] Dave lies down to sleep and bows his head to eat; he looks up when he notices something. He purrs while asleep or at the bowl | He stood still in both (I10) |
| 21.12.2026 | 5, 10 | [v1.10] Senses, director, witness and sound values moved from code to their settings assets; the unused `knownByNeighborIds` field is gone | Data-driven rule (I11) |
| 21.12.2026 | 6, 7 | [v1.9] **Story in the game:** Kaelen asks for help before the first day (the clock waits), three kittens sleep in a basket in the greenhouse, and the ending shows Kaelen, Dave and the kittens with six sentences in which she forgives the neighbors. Losing a day has its own text. All lines are in `SO_Story` | The story was only in this document (review finding O1) |
| 21.12.2026 | 3, 4 | [v1.9] **Tips on the first day:** a "How to bring Dave home" page and one short tip at a time (walk, clue, neighbor, guess, bowl, call, walk home). The menu lists every key | F, Shift and Esc were taught nowhere (O3) |
| 21.12.2026 | 7 | [v1.9] **Kaelen's door faces the lane:** her house is turned, the player starts at her gate and looks at the door. Name boards replace the numbered marks on the ground. The blue start mat is gone | The door was on the side the park cannot see (O5, I1, I2) |
| 21.12.2026 | 7, 8 | [v1.9] **Decoration:** picket fences, flower beds, grass, lamps, benches, mailboxes, fruit crates, Wren's bicycle and Isolde's tea table. All are made from simple shapes in the editor (`ParkDecor`), no new asset pack | The park looked empty and flat (O4) |
| 21.12.2026 | 6 | [v1.9] **Neighbors match the character table:** Bram has a mustache and an apron, Sir Aleric grey hair, a beard and a garden apron, Wren a red jacket and a child's proportions | They looked like the stock models (O6) |
| 21.12.2026 | 4, 5.2 | [v1.9] **One clock:** 480 s of play is a day from 09:00 to 19:00. HUD, notebook and witnesses all use this time (values in `SO_GameSettings`) | Witnesses counted up while the HUD counted down (O7) |
| 21.12.2026 | 9 | [v1.9] **One look for all screens:** dialogue, notebook and signs use the menu buttons and colours, and everything grows with the window up to 4K. F1 shows or hides the developer overlays | Grey default buttons, tiny text at 4K (I3, I4) |
| 21.12.2026 | 3, 4, 5.1 | [v1.8] **Food bowls are limited:** 3 a day, +1 for every new clue or witness statement. A bowl stays 45 s and works the whole time. A sign over Dave says whether he is hungry. A correct guess keeps him at the stop 20 s longer | The bot won 10 of 17 days without any evidence; user approved package A of the review |
| 21.12.2026 | 5.1 | [v1.8] **Hunger:** starts at 0-0.1 (Kaelen fed him in the morning), grows 0.003-0.005 per s, Dave takes a bowl above 0.3 (was 0.5), eating relief 0.01 per s (was 0.02), learned threshold 0.4 (was 0.6) | 27 % of modelled days could not be won |
| 21.12.2026 | 5.1 | [v1.8] Dave starts each day at a random stop at least 45 m from the player, never yesterday's. He flees at 5 m/s and follows at 3.3 m/s | He always started behind the grocery and could not outrun a walking player |
| 21.12.2026 | 7 | [v1.8] **Head-high hedges** (2.1 m) line the lane and the gardens, with an opening at every path | Dave was visible 78-89 % of the day |
| 21.12.2026 | 4, 6 | [v1.8] Kaelen speaks on screen at minute 4 and in the last 60 s. Sir Aleric no longer holds a pistol | Warning was only in the debug overlay; the game has no violence |
| 21.12.2026 | 10 | [v1.8] The dialogue models (4B, and 1.7B for slow computers) are in the repository (Git LFS) and copied into every build | User decision: free conversation must work on every PC |
| 21.12.2026 | 5.2, 10 | [v1.7] **Free conversation:** the player can say anything to every neighbor. A larger local model (Qwen3-4B) answers in character and the game starts it by itself. C# still decides every sighting; invented sightings are removed. Without the model, written small talk per character. | User request (İlhan): neighbors did not answer free questions |
| 21.12.2026 | 6, 7 | [v1.7] **Kaelen is in the level:** she has her own model beside her door and can be talked to. She is no witness. | User found that only her name sign existed |
| 18.12.2026 | 3 Controls | [v1.6] Right over-the-shoulder camera: 3.2 m radius, 54° vertical FOV, 0.65 m shoulder offset, 1.45 m target height and 12° initial pitch (-15° to 55°). | User requested OTS framing and revised FOV. |
| 18.12.2026 | 5.1b, 8 | [v1.5] Implement Layer C on Park, and refine day lighting plus clue and sleep effects. Two fresh-track inspections while running increase escape budget by one, and two arrived bowls raise hunger threshold to 0.6. A correct guess after dwelling within 3 m of a stop for 10 seconds deprioritizes that stop for 60 seconds. New days reset adaptation. | Implement the user-approved optional high-priority layer without punishing failed tactics. |
| 17.12.2026 | 5, 7 | [v1.4] Implement needs, cover, activity signals and dynamic tracks. | Make Dave traceable without exposing the whole route. |
| 17.12.2026 | 4, 7 | [v1.3] Twelve static clues and a temporary notebook. Fixed inspection prompt. | Keep the prompt readable when the player covers an item. |
| 16.12.2026 | Technical setup | [v1.2] Add DevGym and F1 controls. | User requested independent testing alongside existing overlays. |
| 16.12.2026 | 5, 10, Parts A–C, risks | [v1.2] Require runtime LLM witness dialogue with offline templates in Phase 8. | User requested in-game LLM integration. |
| 08.12.2026 | 2, Technical setup | Engine **Unity 6000.6.12f1** (was 6000.4.1f1); packages URP 17.6, Input System 1.20, Cinemachine 6.6, AI Navigation 2.0.17 | Project upgrade; whole team must use the same editor |
| 08.12.2026 | 3 Controls, 4 | **New mechanic: Jump** (Space). Apex height 1.0 m, coyote time 0.12 s, jump buffer 0.12 s. Jumping is not running: Dave's hide rule only reacts to running | User decision (İlhan) |
| 08.12.2026 | 3 Controls | Camera details: orbit 4 m, look point 1.4 m above the feet, start pitch 32°, pitch range 5–70°, mouse 0.12 °/px. Esc toggles the mouse cursor until the pause menu exists | User feedback: "the camera should look more from above" |
| 08.12.2026 | 3 Controls, 10 | Gamepad bindings exist as a bonus (nice to have in v1.0); keyboard + mouse stay the target input | Cheap to add with the Input System |
| 08.12.2026 | 4 | Movement tuning values added: acceleration 25 m/s², turn speed 720 °/s, gravity −20 m/s² | Needed for the controller; all in `SO_PlayerSettings` |
| 08.12.2026 | 6, 7 | Exact greybox layout and coordinates (see section 7 and `Docs/level-design.md`). The greenhouse sits behind Sir Aleric's hedge and is reached through the **garden gate**, so it is both in the sketch's corner and the farthest stop (70 m path from Kaelen's door) | Resolves the v1.0 conflict between the sketch and the text "farthest from the street" |
| 08.12.2026 | 6, 7 | **Planned:** the neighborhood will be **enlarged** after the core mechanics work (pipeline Phase 10b). 80 × 80 m felt too small when walked. Target size is decided then | User decision (İlhan): test mechanics on the current map first |
| 08.12.2026 | 5.1 | Dave's NavMesh agent is cat-sized: radius 0.25 m, height 0.5 m, step 0.3 m, slope 40° | Dave can walk under the balcony and through the gate |
| 09.12.2026 | 5.1, 5.1b (new), 3, 4 | **Dave evasion ("reverse xenomorph"), layer A (Must):** cover routes via NavMesh area costs (Dave avoids the open street), senses (3 vision cones + hearing) with building / fading awareness instead of the "run within 4 m" rule, hide spots with scoring and a peek. A spooked Dave ignores the bowl; a jump landing makes noise. Research: `Docs/research/dave_evasion_report.md` | User feedback: Dave walked down the middle of the street and was too easy to find. Decided by İlhan |
| 09.12.2026 | 5.1b, 6, 7, 10 | **Layer B (with the map scale-up, Phase 10b):** `DaveDirector` with a closeness gauge (Dave slips away when the player gets close early in the day, helps when the player is lost, gets tired at the end) and cat shortcuts only Dave can use (his "vents"). **Map size decided: 140 × 140 m** | User decision (İlhan) |
| 09.12.2026 | 5.1b, 10 | **Layer C:** learning Dave (adapts to the player's successful tactics only). Optional, but **high priority**: last on the cut list | User decision (İlhan) |
| 09.12.2026 | 3 Controls, 4 | **Esc pauses** the game (time scale 0, day clock stops, mouse cursor free); Esc again resumes. Replaces the temporary cursor toggle | Phase 4 (GameManager) |
| 09.12.2026 | 4, 8 | Day timer details: Kaelen also warns at **minute 4** (240 s, from section 7) besides the last 60 s; the sun travels from east (50° high) over south to west (6° high); the GDD colours **tint** white sunlight by 60 % (full #8EC5FC looked too blue on everything), sun 1.1 → 0.75 and sky light 1.0 → 0.55 so evening reads orange. All in `SO_GameSettings` | Phase 4; checked with screenshots |
| 09.12.2026 | 3 | When the run ends (win or lose) the game freezes; "Try again" reloads the day. Notebook knowledge carry-over arrives with the notebook (Phase 9) | Phase 4 |
| 08.12.2026 | Production | **Deadline 22.12.2026**; day-by-day plan replaces the week 9–14 table (see "Production schedule"). İlhan + Claude build all roles; teammates are on another project; Özgür may make some UI | User decision (İlhan) |
| 08.12.2026 | Technical setup | Branching: commits go **directly to `main`** from the command line after every working step; İlhan pushes. (v1.0: feature branches + pull requests) | User decision; only two people work in the repo |
| 08.12.2026 | Technical setup | Greybox is built from Unity primitives by editor menu scripts (no ProBuilder package) | Deadline; replaced by licensed art in Phase 14 |
| 08.12.2026 | 5.1 | **New values for Dave's movement** (not in v1.0): walk 2 m/s, flee (hide) 5 m/s, arrives within 0.75 m of a stop, turn 540 °/s, acceleration 10 m/s²; optional random seed (0 = new route each run) for tests and debugging. All in `SO_DaveSettings` | Needed by the NavMeshAgent; tune in playtests |
| 08.12.2026 | 5.1 | Placeholder stop choice until the Utility AI exists: random stop other than the current one. The decision logic sits behind one interface so the Utility AI replaces it without touching the state machine | Build order: state machine first (Phase 3), Utility AI in Phase 7 |
| 08.12.2026 | Technical setup | Extra folders: `_Project/Input` (IA_Player), `_Project/Tests` (EditMode / PlayMode), `Scripts/Editor`; extra scene `TestRange` for mechanics tests | Testing rule: mechanics are tested in a test scene first |

---

## 1. Title page
| Field | Info |
| :-- | :-- |
| Game title | Where's Dave? |
| Team name | Metin Giriniz |
| Course | Game Studio: AI in Game Development, Midterm |
| Submission | 07.11.2026, Uzem (PDF) · **final build 22.12.2026 [v1.1]** |
| Version / date | v1.0, 3 November 2026 · **v1.1 living, 08.12.2026 [v1.1]** |
| Engine | **Unity 6 (6000.6.12f1) [v1.1]**, C#, 3D |

| Member | Student no. | Role (v1.0) |
| :-- | :-- | :-- |
| Muhammed Kaya | 240404013 | Gameplay, player controls, AI: Dave's Utility AI and NPC witness memory |
| İlhan Türk | 230404003 | Writing and dialogue |
| Hüseyin Cem Kapçık | 230404027 | 3D art, lighting |
| Özgür Güneş Akkuş | 240404035 | Documents, UI, level design |

**[v1.1]** From 08.12.2026 İlhan builds the whole game with AI assistance (Claude), covering all roles; Özgür may still make some UI screens.

## 2. One-page summary
**Elevator pitch:** Kaelen, the neighborhood auntie, has lost her cat Dave again; the player combines clues and the neighbors' conflicting statements to work out Dave's secret daily route and find him before sunset. Dave does not hide in a fixed spot: he roams according to his own needs, so the clues are different in every run.

| Field | Value |
| :-- | :-- |
| Genre | Cozy investigation / detective adventure |
| Platform | PC (Windows), Unity 6 |
| View | Third person, 3D, low poly |
| Target player | Players who like relaxed, short, funny games; age 12 and up |
| Play time | 8 to 10 minutes per run (one in-game day) |
| Input | Keyboard and mouse (gamepad as a bonus **[v1.1]**) |

**Three unique selling points**
1. **A living target:** Dave is a cat driven by Utility AI. His route changes every run, so the clues cannot be memorized.
2. **Reliable and unreliable witnesses:** Neighbors report what they actually saw of Dave. One of them misremembers on purpose, so the player learns to compare statements.
3. **A warm, non-violent tone:** No combat, no death. When the player loses, the day restarts but the notebook knowledge stays.

## 3. Core gameplay
**Player goal:** Before sunset (8 minutes), find where Dave is, get close to him and bring him back to Kaelen.

**Core loop:** Explore, find a clue, ask a neighbor, match it in the notebook, guess Dave's next likely stop, go there. The loop repeats 5 to 8 times per run. Each step feeds the next: a clue raises a question, a statement ties to a stop in the notebook, and the guess leads to a new clue.

![Core loop: 5 steps, 1 return](images/core_loop.png)

| Condition | Rule |
| :-- | :-- |
| Win | Get within 2 m of Dave, call him with a food bowl, and walk him to Kaelen's house |
| Lose | The sun sets (480 seconds are up) or 3 wrong accusations are made |
| After losing | The day restarts, Dave's starting needs are re-randomized, and the neighbor profiles and learned facts in the notebook are kept |

### Controls (Unity Input System)
| Action | Key | Note |
| :-- | :-- | :-- |
| Move | W A S D | Walk speed 3.5 m/s, camera-relative |
| Run | Shift (hold) | 6 m/s; **running is loud: Dave hears it from 10 m and gets spooked [v1.1]** (walking: 3 m) |
| **Jump [v1.1]** | **Space** | **Apex 1.0 m; works 0.12 s after leaving an edge (coyote time) and if pressed 0.12 s before landing (buffer); no double jump** |
| Look / camera | Mouse | Right over-the-shoulder Cinemachine camera, 3.2 m orbit, 54° vertical FOV, 0.65 m shoulder offset, **start pitch 12°, range -15–55° [v1.6]** |
| Interact | E | Inspect a clue, talk to a neighbor |
| Notebook | Tab | Time keeps running while it is open |
| Place / call with food bowl | F | Only works when Dave is within 6 m; 3 bowls a day, +1 per new clue or statement **[v1.8]** |
| Pause | Esc | Time stops; **Esc again resumes, the mouse cursor is free while paused [v1.1]** (pause menu: Phase 12) |

Gamepad (bonus **[v1.1]**): left stick move, right stick look, left stick press run, South jump, North interact, West bowl, Select notebook, Start pause.

## 4. Mechanics and systems
Values are starting estimates for the first prototype and will be tuned in playtests. All of them live in ScriptableObjects, not hard-coded.

| Mechanic | Rule | Tunable values | Edge cases |
| :-- | :-- | :-- | :-- |
| Movement **[v1.1 values]** | CharacterController, camera-relative, smooth acceleration, turns to the move direction | walk 3.5, run 6 m/s, acceleration 25 m/s², turn 720 °/s, gravity −20 m/s² (`SO_PlayerSettings`) | No movement without input; running only counts while moving |
| **Jump [v1.1]** | Space jumps when grounded (or within coyote time) | jump height 1.0 m, coyote 0.12 s, buffer 0.12 s | No double jump; 1.5 m hedges cannot be jumped; **[v1.1, 09.12]** a jump landing is heard by Dave within 5 m (5.1b) |
| Day timer **[v1.1 details]** | The sun moves across the sky from morning to evening in 480 s; Kaelen warns the player at minute 4 and in the last 60 s; at 0 the run is lost ("The sun has set") | Total 480 s, warnings at 240 s and 60 s left, sun height 50° → 6°, light tint 60 %, sun 1.1 → 0.75, sky light 1.0 → 0.55 (`SO_GameSettings`) | The timer keeps running with the notebook open and stops on Esc; a big time jump still fires every warning once, in order; nothing can lose a run that is already won |
| Clue inspection | Pressing E adds the object to the notebook as a clue; each clue has a timestamp and a location | 12 clues, interaction range 2 m | The same clue is never added twice; Dave's tracks turn "old" after 90 s |
| Asking neighbors | The player asks "Have you seen Dave?" or shows a clue; if the clue is relevant, the neighbor gives new information **[v1.10: the player picks the clue]** | 4 neighbors, at most 3 answers each | If a neighbor never saw Dave, they say so and point to a nearby neighbor |
| **Mood [v1.11]** | The tone of what the player types decides whether a neighbor trusts them, keeps talking or falls silent (5.2) | 2 friendly messages, 45 s silence | The same words twice count once; closing the talk does not end the silence; an unknown label counts as neutral |
| Notebook | Links clues and statements to Dave's possible stops on the map; picking a stop records the player's guess | 5 stops | Two conflicting statements are shown side by side **[v1.10]**; the game does not say which one is true |
| Accusation / guess | The player goes to a stop and says "he is here"; if Dave is not there, it counts as wrong | At most 3 wrong guesses | The 3rd wrong guess ends the run and Kaelen is sad |
| Food bowl and calling | F puts a bowl on the ground; if Dave is within 6 m and hungry, he comes to the bowl | Range 6 m, bowl lasts 45 s, 3 a day +1 per find **[v1.8]** | A full Dave does not come; **a spooked Dave does not come either [v1.1]**; if the player approaches while running, he hides; a full Dave leaves when he is watched **[v1.10]** |
| Handing Dave over | With Dave at the bowl, the player gets within 2 m and presses E; Dave follows them to Kaelen's house | Follow distance 1.5 m | If the player moves too fast, Dave stays behind and must be called again |

## 5. In-game AI design
[v1.7] Dave's Utility AI and witness memory run locally in C#. A local LLM words the answers and handles small talk. See [dialogue rules](../LLM_RULES.md).

### 5.1 Dave: Utility AI + state machine
**Technique:** Four need values (hunger, sleep, curiosity, sociability; each from 0 to 1) rise over time. At every decision, Dave scores 5 stops and walks to the highest-scoring one using the NavMesh. The behavior itself is a small state machine.

**[v1.4]** SO_DaveSettings stores all four independent growth rates as a sampling range. Play reduces curiosity and sociability together. Dave excludes his current stop and chooses randomly if every eligible score falls below 0.2. Street, Sidewalk, Cover and CatPath costs are scaled together so the smallest cost is one. The current map uses marked back lanes, with actual exclusive shortcuts reserved for Phase 10b.

**Score formula:** `score(stop) = Σ(need × stop weight) − 0.02 × distance(m) + random(0 to 0.1)`

**Need growth:** Each need grows by 0.002 to 0.004 per second (random, different each run). While an activity runs at a stop, the matching need drops by 0.02 per second. At the start of each run, needs start at random values between 0.2 and 0.6, which produces a new daily route.

**States:**
1. **Decide:** Scores the 5 stops and picks the highest (2 s).
2. **Walk:** Goes to the stop via the NavMesh and leaves tracks on the way (fur, paw prints). **[v1.1]** He takes the *cheapest* cover route, not the shortest one (section 5.1b).
3. **Activity:** Eats, sleeps or plays at the stop for 20 to 40 s; clue objects appear meanwhile.
4. **Hide:** ~~If the player runs within 4 m~~ **[v1.1]** When his awareness reaches "spooked" (5.1b), Dave runs to the best hide spot, stays 15 s, peeks, then decides again.
5. **Go to bowl:** If the player presses F to place a bowl and Dave is hungry (hunger above 0.3 **[v1.8]**), he comes to the bowl.

Decide starts every cycle; Hide and Go to bowl are triggered by the player's actions.

![Dave state diagram: 5 states](images/dave_state_diagram.png)

| # | Stop | Needs it satisfies (weight) | Activity | Who knows about it |
| :-- | :-- | :-- | :-- | :-- |
| 1 | Behind the grocery | hunger 0.8, curiosity 0.2 | Eat | Grocer Bram |
| 2 | Wren's garden | sociability 0.7, curiosity 0.5 | Play | Wren (child) |
| 3 | Park bench | sleep 0.6, sociability 0.2 | Sleep | Gossip Isolde |
| 4 | Under Isolde's balcony | hunger 0.6, sociability 0.4 | Eat | Gossip Isolde |
| 5 | Sir Aleric's greenhouse | sleep 0.9, sociability 0.5 | Sleep | Sir Aleric |

**[v1.1]** Data: one `SO_Stop_*` asset per stop (`ScriptableObjects/Stops`), placed in the level by a `StopMarker`. Dave's NavMesh agent type "Dave": radius 0.25 m, height 0.5 m, step 0.3 m, slope 40°.

**[v1.1] Movement values (`SO_DaveSettings`):** walk 2 m/s, flee 5 m/s (hide), arrival distance 0.75 m, turn 540 °/s, acceleration 10 m/s², decide 2 s, activity 20–40 s, hide 15 s, follow 3.3 m/s, bowl 6 m / hunger > 0.3 **[v1.8]**, stuck 60 s, random seed 0 (= new route each run).

**[v1.1] Implementation:** `DaveBrain` runs the state machine; the stop choice is an `IStopSelector` (Phase 3: random placeholder, Phase 7: Utility AI scoring). A developer overlay shows state, target, time left and remaining path (debug builds only).

![Dave placeholder (greybox), walking to Wren's garden](images/dave_placeholder.png)

**Why this is fun and believable:**
- Dave's needs follow a real rule, so the player can spot a pattern and predict, for example "he gets hungry toward noon, so he goes to the grocery".
- The random noise (at most 0.1) keeps him from being fully predictable.
- Every stop has a visible signal (eating animation, sleeping "z" particles, meowing), so the player can see why the AI is there.

**Fallbacks when it fails:**
- If the NavMesh finds no path, Dave follows a fixed route list (stored in a ScriptableObject) starting from the nearest stop.
- If all scores are below 0.2, a random stop is chosen.
- If Dave does not move for 60 s, he is forced into the "sleep" activity and the decision loop resets.
- If the player cannot find any trace of Dave by minute 4, Kaelen gives an extra hint (**[v1.1]** a job of the DaveDirector, 5.1b).

### 5.1b [v1.1] Dave evasion: "reverse xenomorph" (decided 09.12.2026)
Inspired by the Alien: Isolation xenomorph AI (a director that knows everything + a creature that must sense on its own + a menace gauge + vents), turned around: Dave **avoids** the player instead of hunting them. Research and full proposal: `Docs/research/dave_evasion_report.md`. All values are starting points in ScriptableObjects.

**Rules that never change:** Dave never teleports and never "knows" the player's position; there is always something fair to follow (bell, meow, rustle, paw prints, a visible tail); near sunset Dave gets tired so every run stays winnable (cozy = earned, not impossible).

| Layer | Part | Rule | Values (start) | Phase |
| :-- | :-- | :-- | :-- | :-- |
| **A (Must)** | Cover routes | NavMesh area costs for the Dave agent: he prefers hedges, walls and gardens and crosses the street short and straight | Street 6, Sidewalk 3, Cover 1, CatPath 0.8 (`SO_DaveSettings`); target: visible from the street < 30 % of his travel time | 7 |
| **A (Must)** | Senses + awareness | Vision cones and hearing feed an awareness value that builds up and fades; walls block sight | Cones 12 m / 100°, 5 m / 220°, 1.5 m / 360°; hearing run 10 m, walk 3 m, jump landing 5 m; fade ≈ 0.2/s; Unaware < 0.3 ≤ Suspicious (stops, ears up) < 0.6 ≤ Alert (sneaks away) < 1 = Spooked (runs to hide) (`SO_DaveSenses`) | 10 |
| **A (Must)** | Hide spots | Designer-placed spots (bush, under a bench / car, behind pots); Dave picks the one far from the player, out of sight and reachable first; peeks before leaving | Hide 15 s (GDD) | 10 |
| **B (with 10b)** | DaveDirector | Knows both positions, only gives Dave jobs. **Closeness gauge** rises when the player is near, sees Dave or follows fresh tracks; at its peak early in the day Dave slips into a cat shortcut. If the gauge stays low, Dave stays longer, meows, shows himself, drops a track (and Kaelen's minute-4 hint). Day curve: energetic morning → tired Dave in the last 60 s (smaller senses, greenhouse rest score up for the finale) | Cooldown 25–40 s, max 2 escapes per stop visit (`SO_DaveDirector`) | 10b |
| **B (with 10b)** | Cat shortcuts | Dave's "vents": gaps under fences, wall tops, under balconies, garden-to-garden passages; only the Dave agent can use them. Inside he is hidden, but bell / rustle sounds come from his real position and paw prints mark entries and exits; neighbors often see him at the exits | `NavMeshLink` + `CatPath` area; the 140 × 140 m map is designed around this network | 10b |
| **C (Implemented, v1.5)** | Learning Dave | Fresh track inspected while running counts as a pursuit success; two successes add one shortcut escape per stop and multiply its cooldown by 0.8. A correct guess after dwelling within 3 m for 10 s avoids that stop for 60 s when another stop is available. Two bowls that Dave reaches raise the hunger threshold from 0.5 to 0.6. Failed actions and a new day do not increase difficulty. | Run-local; settings in SO_DaveDirector | 16 |

### 5.2 Neighbors: witness memory
**[v1.7] Free conversation:** questions about the cat are answered from the memory below, anything else is small talk in character. Rules and safety: [LLM_RULES](../LLM_RULES.md).

**Technique:** Each neighbor has a 10 m radius, 120 degree field of view. When Dave enters it, the neighbor records an entry: in-game time, stop name, what Dave was doing. When asked, a templated sentence is built from that entry: "I saw Dave at [place] at [time], [activity]."

| Neighbor | Reliability | Behavior |
| :-- | :-- | :-- |
| Grocer Bram | 90% | Talks a lot and knows everything, but always gives one entry only halfway |
| Wren (child) | 80% | Calls Dave "Cinnamon", so she gives her entry under a different name and the player must match it |
| Sir Aleric | 95% | Speaks very little, gives no answer to the first question, opens up on the second try if shown a clue |
| Gossip Isolde | 50% | Half of her entries are deliberately written with a wrong stop name (red herring) |

**[v1.11] Mood:** the model answers with one word (friendly, neutral, rude) at temperature 0; `SpeechGuard.ParseTone` accepts nothing else and `NeighborMood` holds the rules. Kaelen has a mood too. The dialogue header shows "trusts you" or "upset". Measured with Qwen3-4B on 32 new messages in English and Turkish: 30 right, no friendly or neutral message was taken for rude.

**Fallback when it fails:** If the memory is empty, the neighbor says "I haven't seen him today" and suggests another neighbor. If a generated sentence does not fit the template, a default sentence is used.

## 6. World, story and characters
**World:** A calm, small neighborhood of about 80 × 80 meters: one street, a grocery, a few houses, a park and a greenhouse in the back gardens. The day starts early in the morning and turns to orange light toward evening. Tone: warm, funny, non-violent.
**[v1.1] Planned change:** after the core mechanics work, the map will be enlarged (80 × 80 m felt too small to walk). **Size decided 09.12.2026: 140 × 140 m** (pipeline Phase 10b); the layout keeps the same order of places and adds back alleys, garden chains and hedge corridors for Dave's cat shortcuts and hide spots (5.1b).

**Story:** Kaelen's cat Dave often goes missing and usually comes home in the evening, but this time he did not. Kaelen asks the newly arrived player for help. As the player progresses, they learn that Dave is not really lost: half the neighborhood is secretly feeding him, and each person calls him by a different name. The neighbors hid this because they feared Kaelen would be jealous. The last stop is Sir Aleric's greenhouse, where Dave is sleeping among kittens, so Dave turns out to be both a father and the neighborhood's secret favorite. The game ends with Kaelen hugging Dave and forgiving her neighbors. **[v1.9]** The opening talk, the kittens and this ending are in the game (`SO_Story`).

| Character | Role | Look | Ability / behavior |
| :-- | :-- | :-- | :-- |
| Player | New neighbor, investigator | Ordinary young person with a backpack, cartoon style | Walks, runs, **jumps [v1.1]**, inspects clues, talks, takes notes |
| Kaelen | Quest giver, neighborhood auntie | Round, flowered apron, big glasses | Grows impatient over time, gives a warning at minute 4 and in the last minute |
| Dave | Target cat | Orange, chubby, red collar | Roams via Utility AI, leaves paw prints, hides if the player runs |
| Grocer Bram | Neighbor NPC | Mustached, aproned | Reliability 90%, gives half information |
| Wren (child) | Neighbor NPC | On a bicycle, red jacket | Calls Dave "Cinnamon", reliability 80% |
| Sir Aleric | Neighbor NPC | Elderly, greenhouse apron, quiet | Reliability 95%, opens up when shown a clue |
| Gossip Isolde | Neighbor NPC | On her balcony with a tea glass | Reliability 50%, red herring |

## 7. Level and content design
The game has one level, "Neighborhood". The player starts in front of Kaelen's house, and five stops are spread along the street and the back gardens. **[v1.9]** Kaelen's door faces the lane and the player starts at her gate; wooden name boards stand at the stops. No arrows guide the player; instead the level uses light (warm light leaking from the greenhouse glass), sound (distant meows and bell, louder as you get close) and path shape (the street flows toward the garden gate).

![Neighborhood sketch (v1.0): 5 stops and the start](images/neighborhood_sketch.png)

The player starts at S. The greenhouse (5) is the farthest from the street and the last place found; clues thicken toward it.

**[v1.1] Greybox as built (08.12.2026), top-down, north up:**

![Greybox neighborhood, top-down](images/neighborhood_greybox_topdown.png)

- Street east–west through the middle; park + bench (3) north-west; Isolde's house with the street-side balcony (4) north-middle; Sir Aleric's house and hedged garden north-east, entered through the **garden gate**, with the greenhouse (5) inside; Kaelen's house (S) south-west; grocery with its back yard (1) south-middle; Wren's house with a fenced garden (2) south-east.
- The player starts on the sidewalk in front of Kaelen's house looking east, down the street toward the garden gate.
- Path lengths for Dave from Kaelen's door: park 32 m, grocery 34 m, balcony 48 m, Wren's garden 62 m, greenhouse 70 m.
- Exact coordinates: `Docs/level-design.md`.

**[v1.4] Dynamic tracks.** Dave alternates fur and paw prints every four metres while walking. Up to 48 remain in the scene. Tracks shrink and read Old after 90 seconds of scaled simulation time. E records the latest trail observation separately. A fixed clue has priority. Nearby activity text signals eating, sleeping or play.

### Clue list (12 items)

**[v1.3]** At runtime, the nearest visible clue within two metres shows a fixed E prompt. Inspection records the unique clue, elapsed game time, location and position. Tab toggles temporary field notes without pausing. The greenhouse bell plays on inspection. The eight shared models and text are provisional. Final UI and knowledge carry-over remain later work.

| # | Clue | Location | What it shows |
| :-- | :-- | :-- | :-- |
| 1 | Old photo (Dave and Kaelen) | Kaelen's house | Dave's normal daily habit |
| 2 | Tuft of orange fur | Park bench | Dave slept here |
| 3 | Fish bone | Behind the grocery | Dave ate here |
| 4 | Grocer's ledger (cat food sales) | Grocery | Someone buys cat food regularly |
| 5 | Muddy paw print | Path to Wren's garden | Dave went to the garden |
| 6 | Drawing labeled "Cinnamon" | Wren's garden | Dave has been given another name |
| 7 | Tipped milk saucer | Under Isolde's balcony | Dave ate here |
| 8 | Broken flowerpot | Under Isolde's balcony | Red herring: looks like Dave's doing but is not |
| 9 | Bell sound (audio clue) | Around the greenhouse | Dave is near the greenhouse |
| 10 | Small blanket | Greenhouse entrance | Where Dave sleeps |
| 11 | Kitten food bowl | Inside the greenhouse | The story's surprise |
| 12 | Paw print on greenhouse glass | Greenhouse | Final sign |

### Sample dialogue lines
| Who | Situation | Says |
| :-- | :-- | :-- |
| Kaelen | Quest start **[v1.9: in the game]** | "Dave is missing again. Please find him before sunset, my heart can't take it." |
| Grocer Bram | Has a record | "Around 10 he was eating something out back, but I didn't say anything." |
| Wren (child) | Has a record | "Cinnamon? He sleeps in our garden, but don't tell anyone!" |
| Sir Aleric | First question | "..." (gives no answer) |
| Sir Aleric | Second question, with a clue | "Look at the greenhouse. But don't spoil the surprise." |
| Gossip Isolde | Wrong record | "I saw him on the park bench, I saw him myself." |
| Kaelen | On delivery **[v1.9: in the game]** | "So that's why he always came home full..." |

## 8. Art and audio direction
**Style:** Low-poly 3D with soft edges, simple textures, and warm, saturated colors. The light moves from morning blue to evening orange over the day; this shift is also the time indicator. **[v1.1]** The GDD colours tint the sunlight (60 %) and the sky light dims toward evening so the orange reads clearly.

**References** (tone and atmosphere only; no characters, art or names are taken): A Short Hike, Unpacking, Animal Crossing, Stray, Untitled Goose Game.

| Item | Source | Note |
| :-- | :-- | :-- |
| 3D props: houses, grocery, gardens, park | Licensed low-poly packs | License is checked for every pack and recorded |
| Dave and NPC models | Team models them or customizes a licensed pack | 4 core animations: idle, walk, eat, sleep |
| Textures | Hand-made, or AI-generated then fixed by hand | AI use is marked in the GDD |
| UI and icons | Team draws them | Notebook, clock, clue icon |
| Sound effects | Royalty-free (CC0) library or AI-generated | License record for every sound |
| Music | Royalty-free or AI-generated; the tool's terms of use are checked | No copyrighted music |

| Color | Hex | Use |
| :-- | :-- | :-- |
| Dave orange | #F2994A | Dave, important clues |
| Cream | #FFF3DC | UI, walls |
| Green | #7FB069 | Gardens, park, greenhouse |
| Morning sky | #8EC5FC | Start of the day |
| Evening sky | #F6A56B | End of the day |
| Dark brown | #4A3426 | Text, outlines |

**Audio direction:** Relaxed, flowing, lightly funny. Acoustic guitar and ukulele led music, birds and wind as ambience. Dave's meow and bell get louder as the player approaches (3D spatial audio).

| Sound | When it plays |
| :-- | :-- |
| Footsteps (grass, asphalt) | While the player walks |
| Clue found "ding" | When a clue is picked up with E |
| Notebook paper sound | When Tab opens the notebook |
| Dave's meow | During activities, by distance |
| Food bowl sound | When F places the bowl |
| Wrong guess "buzz" | When a wrong stop is chosen |
| Win jingle | When Dave is delivered |
| Evening bell | When the last 60 s start |
| Music: morning, evening, finale | By phase of the day |
| **Jump sound [v1.1]** | **When the player jumps (optional)** |

## 9. User interface
Every screen uses a cream background, dark brown text and rounded buttons. Wireframes of the four main screens are below; the other screens reuse the same panels. The accent color marks interactive game state (paws, sun timer, map stops); outlines mark buttons and panels.

![UI wireframes: menu, HUD, notebook, dialogue](images/ui_wireframes.png)

| Screen | Content | Goes to |
| :-- | :-- | :-- |
| Main menu | Start, Settings, **Credits [v1.11]**, Quit | Game, Settings, Credits |
| In-game HUD | Sun/clock indicator top right, wrong-guess allowance (3 paws) top left, interaction prompt ("E: Inspect") at the bottom, notebook icon bottom right | Notebook, Pause |
| Notebook | Clue list, neighbor statements, 5 stops on the map, "he is here" button | HUD |
| Dialogue | Speaker name, sentence, show-clue button | HUD |
| Pause | Resume, Settings, Main menu, **Quit game [v1.11]** | HUD, Main menu |
| Game over | "The sun has set" or "Too many wrong guesses" message, Try again | Game, Main menu |
| Win | Kaelen and Dave scene, time taken, clues found | Main menu |
| Settings | Volume, mouse sensitivity | Previous screen |

## 10. Scope
**Goal:** a polished, single-level game of 8 to 10 minutes **finished by 22.12.2026 [v1.1]**.

| Priority | Content |
| :-- | :-- |
| Must have (playable at the final) | One neighborhood level; Dave's Utility AI (4 needs, 5 stops, NavMesh); 4 neighbor NPCs with witness memory; 12 clues; [v1.2] LLM dialogue with offline templates; clue notebook; day timer; win/lose screens; basic sound and music |
| Should have | Wrong-guess system, calling with a food bowl, sunlight cycle, Dave's hiding behavior, settings menu, **[v1.1]** DaveDirector + cat shortcuts with the 140 × 140 m map (5.1b layer B) |
| Nice to have | **[v1.1] Learning Dave (5.1b layer C, high priority)**, a second area, a kitten finale scene, gamepad support (**basic bindings already done [v1.1]**) |
| **Added [v1.1]** | Jump (done 08.12.2026); bigger map (Phase 10b) |

**Out of scope:** combat, inventory management, multiplayer, cars/traffic, realistic cat simulation.

**[v1.2] Cut order if time runs out** (from `Docs/production_pipeline.md`): Effekseer FX (use Particle System) → material-maker textures → meshoptimizer LOD → 4 Dave animations (keep 2) → gamepad polish → settings extras (keep volume + mouse) → Kaelen hint polish → track-aging visuals → day-cycle color polish → **learning Dave (layer C, cut last) [v1.1]**. Never cut a Must; evasion layer A is a Must (5.1b).

## 11. References
Web sources were last checked on 3 November 2026.
- Games (tone and atmosphere only): A Short Hike, Unpacking, Animal Crossing, Stray, Untitled Goose Game.
- Utility AI: Dave Mark, *Behavioral Mathematics for Game AI*, Charles River Media, 2009.
- Kevin Dill and Dave Mark, "Improving AI Decision Modeling Through Utility Theory", GDC 2010 (AI Summit): https://gdcvault.com/play/1012410/Improving-AI-Decision-Modeling-Through
- Unity documentation: AI Navigation package (NavMesh), https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual; Input System package, ScriptableObject usage, Cinemachine (camera).
- Course material: Game Studio: AI in Game Development, Week 7 notes (making AI fun and believable).
- Asset packs and sound libraries: the name, link and license of every pack used are recorded in `Docs/credits.md` **[v1.1]** (and in the prompt log).

---

# AI Tool Plan
**AI use disclosure:** The first draft text of this document was prepared with Claude. The team will read and edit every section; Part C and Part D in particular must be the team's own thinking and the team's own experiment. The tools in the tables are suggestions; the final choice belongs to the team. **[v1.1]** The game itself is being built with Claude Code (Opus 5.5) + MCP for Unity; every prompt is in `Docs/prompt_log.md`.

## Part A: AI in the game
| AI feature | What it does | Technique / tool | Why AI makes the game better |
| :-- | :-- | :-- | :-- |
| Dave's decisions | Picks one of 5 stops based on his 4 needs and walks there | Our own C# code: Utility AI + state machine, Unity NavMesh | A target that is not fixed makes every run different, so the player cannot memorize the solution |
| Neighbor witness memory | Records the Dave moments they saw and turns them into sentences when asked | Our own C# code, templated dialogue | Statements come from the simulation, not from invention; contradictions make the player think |
| [v1.2] Required LLM neighbor dialogue | Says the same record data with more natural sentences | An LLM API or a local model; falls back to templated dialogue on failure | More variety in conversation, but the game must stay fully playable without an LLM |
| [v1.11] Neighbor mood | Reads the tone of what the player types; C# turns it into trust or silence | The same local model with a one-word answer; word lists on failure | How the player talks has consequences, so conversation is part of the search |

## Part B: AI in your workflow
| Task area | Tool (suggested) | What you will use it for | How you will check the output | Cost and access |
| :-- | :-- | :-- | :-- | :-- |
| Coding (C#) | A chat assistant and/or GitHub Copilot, Unity AI Assistant (**[v1.1] Claude Code + MCP for Unity**) | Utility AI skeleton, ScriptableObject structure, debugging | We compile and run all code, a team member can explain it line by line, an AI comment goes at the top of each script; **[v1.1] automated EditMode / PlayMode tests for every system** | Claude |
| Art and textures | An image generation model, licensed low-poly packs | Texture and concept experiments | Style consistency check, hand fixes, license record | Low poly assets gathered from asset stores |
| Audio and music | A music/sound generation tool or a CC0 library | Background music, short effects | Check for similarity to copyrighted music, tool terms of use | Not decided |
| Writing and dialogue | A chat assistant | Draft dialogue templates, tone experiments | Team rewrites for natural phrasing and character tone | Generated by İlhan |
| Testing and debugging | A chat assistant | Test case suggestions, reading error messages | Suggestions are run by hand and verified | Playtest and Claude |
| In-game runtime AI | Our own C# code (no cost); hosted or local LLM | Dave and neighbor behavior | Verified with console logs and Dave's route records | Own code is free; key and cost for an LLM are the team's decision |

## Part C: Limits and risks
1. **Where will we deliberately not use AI, and why?** Level design, 3D modeling, 2D art, UI design.
2. **What could go wrong and what are our fallbacks?**
   - If Dave's Utility AI gets stuck on the NavMesh, it breaks. Fallback: a fixed list of routes.
   - The code written by the AI works, but no one can explain it. Fallback: each team member takes responsibility for their own section, rewriting the inexplicable code.
   - Time is being lost because of the AI. Fallback: reduce animal animations from 4 to 2, and cut the "nice-to-have" features.
3. **Who owns the generated assets and what are the terms of use?** Assets will be sourced from the Unity Asset Store.
4. **How will we keep our workflow understandable?** Small, frequent changes (**[v1.1] one commit per working step on `main`** instead of one PR per feature) so the origin of every change can be tracked. The name, link and license of every asset are kept in a table (`Docs/credits.md`). Prompt log: date, tool, prompt, result and later modifications (`Docs/prompt_log.md`). Before AI-generated code is integrated, a team member reviews it and explains in their own words what each line does.

## Part D: Evidence of a first test
| Field | Record |
| :-- | :-- |
| Tool | Claude Opus 5.5 |
| Prompt | Unity 6, C#. Write a Utility AI for a cat NPC named Dave. There are 4 needs: hunger, sleep, curiosity, sociability, and 5 stops. Score = sum(need × stop weight) − 0.02 × distance + random(0–0.1). Keep all settings in ScriptableObjects and move with NavMeshAgent. |
| Result | We ran the generated code in Unity 6. There were no compile errors and Dave's behaviour worked as expected. |
| What we changed / learned | Since the code compiled and ran as expected, no error fixing was needed. We added a comment at the top of the file stating that AI help was used. Before the script is merged into the project, a team member reads it line by line and explains in their own words what it does; the Utility AI settings stay in ScriptableObjects so the team can adjust them without editing code. |

---

# Technical and production plan

## Technical setup
| Topic | Decision |
| :-- | :-- |
| Unity version | **Unity 6 (6000.6.12f1) [v1.1]** |
| Render pipeline | URP (Universal Render Pipeline), 3D |
| Input | Unity Input System package (project-wide actions asset `IA_Player` **[v1.1]**) |
| Camera | Cinemachine, third person (`CinemachineOrbitalFollow` + `CinemachineRotationComposer` + `CinemachineDeoccluder` **[v1.1]**) |
| AI movement | AI Navigation package (NavMesh) |
| Repository | https://github.com/Muhammed-jpg37/Where-s-Dave |
| Branching rule | v1.0: main always stays runnable; feature branches merged by pull request. **[v1.1] main always stays runnable; commits go directly to `main` after every working step; İlhan pushes.** |
| API keys | Never committed; kept in a local file listed in .gitignore or in an environment variable. Set a spending cap for hosted inference. |
| External packages | AI Navigation, Input System, Cinemachine, licensed low-poly asset packs (name and license recorded) |
| **Tests [v1.1]** | Unity Test Framework: EditMode + PlayMode test assemblies, run after every step |

### Folder structure and naming
```
Assets/
  _Project/
    Scripts/      Core, Player, AI, NPC, UI, Editor [v1.1]
    ScriptableObjects/   settings and data (needs, stops, clues, dialogue)
    Scenes/       Neighborhood, MainMenu, TestRange [v1.1]
    Prefabs/
    Input/        IA_Player.inputactions [v1.1]
    Tests/        EditMode, PlayMode [v1.1]
    Art/          Models, Textures, Materials
    Audio/        Music, SFX
  ThirdParty/     packages imported from outside
```
Script and class names use PascalCase, prefabs start with `PF_`, ScriptableObjects start with `SO_`. If AI help was used for a script, a comment line at the top of the file says so.

### Main scripts and how they connect
DaveBrain, NpcWitness and Notebook read their settings from ScriptableObjects; there are no hard-coded numbers. UIManager only listens to GameManager's events.

![Main systems: 7 classes, 1 data layer](images/main_systems.png)

[v1.2] Test mechanics in [DevGym](../DEV_PANEL.md) before integrating them in Neighborhood. F1 opens development controls in either scene.

## Production schedule
v1.0 followed the course calendar (weeks 9–14):

![Production roadmap weeks 9 to 14 (v1.0)](images/production_roadmap_weeks9-14.png)

**[v1.1] Schedule to the final deadline 22.12.2026** (detail and status: `Docs/production_pipeline.md`):
| Date | Target |
| :-- | :-- |
| 08.12 | Project skeleton, player + camera, jump, greybox neighborhood + NavMesh (done), Dave placeholder |
| 09.12 | Dave placeholder state machine, GameManager + day clock |
| 10.12 | Interaction + clues + notebook data; prototype gate |
| 11.12–12.12 | Dave's full Utility AI (needs, scoring, tracks, activity signals) |
| 13.12 | Neighbor witness memory + templated dialogue |
| 14.12–15.12 | HUD, notebook UI, dialogue UI |
| 16.12 | Guesses, food bowl, hiding, follow, win / lose; then map scale-up |
| 17.12 | Fallbacks, Kaelen hints, day restart; menus |
| 18.12 | Sound + music placeholders, first playtest |
| 19.12 | Art integration, light and effects |
| 20.12 | Balance (ScriptableObject values only) + bug fixing |
| 21.12 | Windows build + submission package |
| 22.12 | Buffer, submission |

## Task split
v1.0: task board, owners by role (Muhammed: gameplay + AI; Özgür: docs, UI, level; İlhan: writing, audio; Hüseyin Cem: 3D art, lighting).
**[v1.1]** İlhan builds all parts with Claude Code; Özgür may build some UI screens (a list of the UI pieces he needs is prepared at the UI phase).

## Top 3 risks and what gets cut
| Risk | What happens | What is cut / fallback |
| :-- | :-- | :-- |
| 3D asset workload and style inconsistency | Ready-made packs do not match, animation falls behind | Fewer props, a single pack family, Dave's animations drop to 2 (walk, sleep) |
| Utility AI takes longer than expected or misbehaves | Dave goes to nonsensical places or gets stuck | Needs drop from 4 to 3; if it gets bad, the fixed route list is used |
| AI complexity or model outage | Slow or costly replies | [v1.2] Limit requests, use offline templates on failure and simplify code the team cannot explain. |
| **Time to the 22.12 deadline [v1.1]** | Two weeks for all systems, art and build | Follow the day plan; cut from the cut order in section 10; automated tests catch regressions early |
