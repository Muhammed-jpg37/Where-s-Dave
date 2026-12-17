# WHERE'S DAVE? · Level Design (Neighborhood)

Source: GDD section 7 sketch ("Five stops open onto one street", about 80 × 80 m, top-down) and the 5.1 stop table.
Built by the editor menu `Tools > Where's Dave > Phase 2 > Build Neighborhood Greybox + NavMesh` (`Assets/_Project/Scripts/Editor/NeighborhoodBuilder.cs`). Change coordinates in that script and in this file together, then re-run the menu.

## Axes
- World origin = map centre. **x = east**, **z = north**, y = up. Ground top at y = 0. Map = x −40..40, z −40..40, closed by a 1.5 m hedge.
- The street runs east–west on **z −4..4**, sidewalks z 4..6 (north) and −6..−4 (south), 0.1 m high.

## Layout (greybox, primitives; replaced by art in Phase 14)
| Area | Footprint (x, z) | Notes |
| :-- | :-- | :-- |
| Park (NW) | x −38..−6, z 8..38 | Low hedge 0.8 m, entrance from the street at x −26..−18; 4 trees; bench at x −23..−21, z 23.6..24.35 |
| Isolde's house (N) | x 0..14, z 24..34, 7 m high | Street-side balcony x 3..11, z 22..24, floor at 3.4 m, rail 0.8 m |
| Sir Aleric's garden (NE) | x 20..40, z 10..40, hedge 1.5 m | **Garden gate** in the south hedge, opening x 22..25 (z 10..11); posts 0.3 × 1.2 m (x 21.7..22 and 25..25.3, z 9.9..11.1) + beam, hedge pieces butt against the posts (no overlap, debug.md Bug 3); path to the greenhouse; house x 24..36, z 32..38 |
| Greenhouse | x 26..36, z 18..26, 3.5 m high | Glass walls; door gap 2 m wide × 2.4 m high in the south wall at x 30..32 |
| Kaelen's house (SW) | x −36..−22, z −20..−10 | Front door x −30..−28 on the north face |
| Grocery (S) | x −8..8, z −20..−10 | Awning over the street side (z −10..−8), counter x −2..2 (for the ledger clue later); back yard with dumpster + 2 crates |
| Wren's house + garden (SE) | house x 20..34, z −20..−10; garden fence x 18..36, z −38..−24 (1 m) | Garden opening in the north fence at x 19..23; sandbox x 29..32, z −34..−31; one tree |
| Alleys | x −22..−8 and x 8..20 (south side) | Open routes from the street to the back yards |

## Stops (StopMarker positions, data in `ScriptableObjects/Stops/SO_Stop_*`)
| # | Stop | Position (x, z) | Weights: hunger / sleep / curiosity / sociability | Activity | Who knows |
| :-- | :-- | :-- | :-- | :-- | :-- |
| 1 | Behind the grocery | (0, −24) | 0.8 / 0 / 0.2 / 0 | Eat | Bram |
| 2 | Wren's garden | (27, −30) | 0 / 0 / 0.5 / 0.7 | Play | Wren |
| 3 | Park bench | (−22, 23) | 0 / 0.6 / 0 / 0.2 | Sleep | Isolde |
| 4 | Under Isolde's balcony | (7, 22.8) | 0.6 / 0 / 0 / 0.4 | Eat | Isolde |
| 5 | Sir Aleric's greenhouse | (31, 22) inside | 0 / 0.9 / 0 / 0.5 | Sleep | Aleric |

## Anchors (`LevelAnchor`)
| Anchor | Position | Use |
| :-- | :-- | :-- |
| PlayerStart (S) | (−29, 0.1, −5), facing east | Player spawn, on the sidewalk in front of Kaelen's house, looking down the street toward the garden gate |
| KaelenDoor | (−29, 0, −8.5) | Win point (Dave follows the player here, Phase 10) |
| GardenGate | (23.5, 0, 10.5) | Entrance to Aleric's garden / greenhouse |

## NavMesh
- Agent type **Dave** (project NavMesh settings): radius 0.25 m, height 0.5 m, slope 40°, step 0.3 m. Created by the builder if missing.
- `NavMeshSurface` on the `Level` root, collects children's physics colliders. Baked data: `Assets/_Project/Scenes/Neighborhood_NavMesh.asset`.
- Path lengths from Kaelen's door (08.12.2026): park 32 m, grocery 34 m, balcony 48 m, Wren's garden 62 m, greenhouse 70 m. All 15 pairs among door + stops are `PathComplete` (EditMode test).

## Design decisions
- **Greenhouse "farthest from the street"** (GDD text) vs. the sketch (stop 5 drawn close to the street): solved by putting the greenhouse behind Aleric's hedge, reachable only through the garden gate, so it is the farthest stop from the start (70 m path) while it stays in the sketch's north-east corner. "The street flows toward the garden gate": the player starts facing east, down the street to the gate.
- Primitives instead of ProBuilder (deadline 22.12.2026): no extra package; the greybox is replaced by licensed art in Phase 14.
- Leading the player (GDD 7): warm greenhouse light (Phase 15) and bell / meow sounds (Phase 13) are not built yet.
- **Greybox joins (09.12.2026):** boxes must never overlap with faces on the same plane (z-fighting). Pieces butt against each other; the EditMode test `ZFightingTests` checks every scene.
- **Map scale-up (Phase 10b, decided 09.12.2026):** 140 × 140 m. The new layout must include back alleys, garden chains and hedge corridors for Dave's cat shortcuts (`CatPath`, `NavMeshLink`) and designer-placed hide spots (GDD 5.1b, `Docs/research/dave_evasion_report.md`).

## Phase 7 cover

The south street hedge has gaps at x -28 to -25, -11 to -8 and 18 to 21. The north gaps are at -24 to -20 and 8 to 11. DaveRoutes.Layout creates the planting and area volumes before NeighborhoodBuilder bakes. Recheck StreetExposure and WalkNeighborhoodWithoutTeleporting after any layout change.
