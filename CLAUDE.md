# WHERE'S DAVE? · Agent Front Door (CLAUDE.md)

Claude reads this file automatically when it opens the project. Codex uses `AGENTS.md`.
General working rules: the user-level skill **`game-dev-workflow`** (`~/.claude/skills/game-dev-workflow/SKILL.md`). This file only adds what is specific to this project; it wins on conflicts.

## Project
- Cozy 3D investigation game: find Kaelen's cat Dave before sunset (480 s). Dave runs on Utility AI, neighbors have witness memory.
- Course: Game Studio: AI in Game Development (midterm GDD 03.11.2026). Team "Metin Giriniz" (4 people):
  Muhammed Kaya (gameplay, AI), Özgür Güneş Akkuş (docs, UI, level), İlhan Türk (writing, dialogue, audio), Hüseyin Cem Kapçık (3D art, lighting).
- Engine: **Unity 6000.6.12f1**, URP, Input System, Cinemachine, AI Navigation. Everyone on the team must use the same editor version.
- Repo: https://github.com/Muhammed-jpg37/Where-s-Dave (team repo; local clone is this folder).

## Read first (every session)
- `Docs/backoff.md` FIRST (session handoff: hard rules, current state, next phase)
- `Docs/production_pipeline.md` (phases + PROGRESS TRACKER: what to build next)
- `Docs/CALISMA_PLANI.md` (work plan from the GDD: architecture, ScriptableObjects, weeks 9–14, open GDD questions)
- **Living GDD: `Docs/GDD/gdd.md`** (v1.1+, with change log; diagrams in `Docs/GDD/images/`). The midterm master v1.0 is `Docs/GDD/MetinGiriniz_Midterm_GDD_v1.0.pdf` (copy of the Desktop PDF).
- Later, as they are created: `Docs/PROGRESS.md`, `Docs/debug.md`, `Docs/credits.md`, `Docs/prompt_log.md`

## Rules
- Answer in Turkish; plan first, report each step (see the skill).
- **GDD rule (user decision 08.12.2026):** whenever we leave or extend the midterm design (new mechanic, changed value, changed layout, changed process), update `Docs/GDD/gdd.md` in the same task: change the section, mark it **[v1.1]** (or the next version), and add a change-log row (date, section, change, why). The user pushes it with the rest.
- **User decision 08.12.2026:** İlhan and Claude build the WHOLE game (all roles); teammates are on another project. Only Özgür may make some UI later: when UI phases come, prepare a list of the UI pieces he needs.
- **Git (user decision 08.12.2026):** commit directly to `main` from the command line after every working step. **Never push** — the user pushes himself. `main` must always open and run.
- **No full-screen desktop control** (computer use) for routine work like git or editor clicks: it takes over the user's PC. Use the shell and Unity MCP; ask the user if something truly needs the UI.
- Folder layout: `Assets/_Project/{Scripts/{Core,Player,AI,NPC,UI},ScriptableObjects,Scenes,Prefabs,Art,Audio}`, external packs under `Assets/ThirdParty/`.
- Names: PascalCase classes, `PF_` prefabs, `SO_` ScriptableObjects. No hard-coded numbers in DaveBrain, NpcWitness, Notebook: values come from ScriptableObjects.
- `UIManager` only listens to `GameManager` events.
- **AI disclosure (course rule):** every AI-assisted script starts with a comment saying so; prompts go into `Docs/prompt_log.md`; every line must be explainable by a team member.
- No API keys in the repo (`.env` / `secrets.json` are git-ignored). Phase 8 requires runtime LLM dialogue and offline templates. See Docs/LLM_RULES.md.
- Reference repos (outside the project, never compiled in): `C:\Users\Administrator\Where is Dave References\` (Effekseer, recastnavigation, material-maker, meshoptimizer).

## Lessons learned
- 08.12.2026 Unity Hub (Store version) no longer installs editors from the command line; the user installs editors through the Hub UI.
- 08.12.2026 MCP transport must match on both sides (Unity: Window → MCP for Unity → Transport; Claude: `claude mcp get UnityMCP`), otherwise tools say "No Unity Editor instances found". Current setup (end of 08.12.2026): **stdio** — Unity bridge on 127.0.0.1:6400, Claude runs `uvx --offline --from mcpforunityserver==10.3.0 mcp-for-unity`. HTTP Local (127.0.0.1:8080) also works if both sides are switched. Both are localhost only. If a session cannot reach Unity: compare both settings, press "Configure" in the MCP for Unity window, then `/mcp` reconnect.
- 08.12.2026 GitHub sign-in done through Git Credential Manager: command-line `git fetch` works. Claude commits only; the user pushes.
- 08.12.2026 The team repo was created by Muhammed from the URP template in 6000.4.1f1; it was upgraded to 6000.6.12f1 (packages auto-updated: URP 17.6, Input System 1.20, Cinemachine 6.6, AI Navigation 2.0.17).
- 08.12.2026 MCP `run_tests` in PlayMode can leave `m_EnterPlayModeOptions: 1` (domain reload off) in `ProjectSettings/EditorSettings.asset`. After PlayMode runs, check that file's diff and reset with `EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.None` (debug.md Bug 1).
- 08.12.2026 MCP `execute_code` blocks `AssetDatabase.DeleteAsset` by default; deletes go through `manage_asset delete`, and the agent permission system may still refuse some deletes: then the user deletes in the Project window.
- 08.12.2026 Input: `Assets/_Project/Input/IA_Player.inputactions` is the project-wide actions asset (Project Settings → Input System Package). Read actions by name with `InputSystem.actions`; names are constants in `WhereIsDave.Core.ProjectInfo`.
- 08.12.2026 Class `WhereIsDave.Player.PlayerSettings` clashes with `UnityEditor.PlayerSettings` in any file that has `using UnityEditor;` → add `using PlayerSettings = WhereIsDave.Player.PlayerSettings;` there. Editor code lives in namespace `WhereIsDave.EditorTools` (not `.Editor`, which would shadow `UnityEditor.Editor`).
- 08.12.2026 MCP `manage_camera screenshot` only writes inside the project: use `output_folder: Temp/Captures` (git-ignored).
