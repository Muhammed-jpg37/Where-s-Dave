# WHERE'S DAVE? · Agent Front Door (CLAUDE.md)

Claude reads this file automatically when it opens the project. For Codex, copy it as `AGENTS.md`.
General working rules: the user-level skill **`game-dev-workflow`** (`~/.claude/skills/game-dev-workflow/SKILL.md`). This file only adds what is specific to this project; it wins on conflicts.

## Project
- Cozy 3D investigation game: find Kaelen's cat Dave before sunset (480 s). Dave runs on Utility AI, neighbors have witness memory.
- Course: Game Studio: AI in Game Development (midterm GDD 03.11.2026). Team "Metin Giriniz" (4 people):
  Muhammed Kaya (gameplay, AI), Özgür Güneş Akkuş (docs, UI, level), İlhan Türk (writing, dialogue, audio), Hüseyin Cem Kapçık (3D art, lighting).
- Engine: **Unity 6000.6.12f1**, URP, Input System, Cinemachine, AI Navigation. Everyone on the team must use the same editor version.
- Repo: https://github.com/Muhammed-jpg37/Where-s-Dave (team repo; local clone is this folder).

## Read first (every session)
- `Docs/production_pipeline.md` (phases + PROGRESS TRACKER: what to build next)
- `Docs/CALISMA_PLANI.md` (work plan from the GDD: architecture, ScriptableObjects, weeks 9–14, open GDD questions)
- Source GDD: `MetinGiriniz_Midterm_GDD.pdf` (on the user's Desktop; the course master)
- Later, as they are created: `Docs/PROGRESS.md`, `Docs/debug.md`, `Docs/credits.md`, `Docs/prompt_log.md`

## Rules
- Answer in Turkish; plan first, report each step (see the skill).
- **User decision 08.12.2026:** İlhan and Claude build the WHOLE game (all roles); teammates are on another project. Only Özgür may make some UI later: when UI phases come, prepare a list of the UI pieces he needs.
- **Git (user decision 08.12.2026):** commit directly to `main` from the command line after every working step. **Never push** — the user pushes himself. `main` must always open and run.
- **No full-screen desktop control** (computer use) for routine work like git or editor clicks: it takes over the user's PC. Use the shell and Unity MCP; ask the user if something truly needs the UI.
- Folder layout: `Assets/_Project/{Scripts/{Core,Player,AI,NPC,UI},ScriptableObjects,Scenes,Prefabs,Art,Audio}`, external packs under `Assets/ThirdParty/`.
- Names: PascalCase classes, `PF_` prefabs, `SO_` ScriptableObjects. No hard-coded numbers in DaveBrain, NpcWitness, Notebook: values come from ScriptableObjects.
- `UIManager` only listens to `GameManager` events.
- **AI disclosure (course rule):** every AI-assisted script starts with a comment saying so; prompts go into `Docs/prompt_log.md`; every line must be explainable by a team member.
- No API keys in the repo (`.env` / `secrets.json` are git-ignored). The LLM dialogue is nice-to-have only and must fall back to templates.
- Reference repos (outside the project, never compiled in): `C:\Users\Administrator\Where is Dave References\` (Effekseer, recastnavigation, material-maker, meshoptimizer).

## Lessons learned
- 08.12.2026 Unity Hub (Store version) no longer installs editors from the command line; the user installs editors through the Hub UI.
- 08.12.2026 MCP for Unity runs in "HTTP Local" mode: the editor starts its own server on 127.0.0.1:8080 (localhost only); Claude Code is registered as `claude mcp add --scope local --transport http UnityMCP http://127.0.0.1:8080/mcp`. A stdio registration does NOT see the editor in this mode. Command-line git has no GitHub credentials: push through GitHub Desktop.
- 08.12.2026 The team repo was created by Muhammed from the URP template in 6000.4.1f1; it was upgraded to 6000.6.12f1 (packages auto-updated: URP 17.6, Input System 1.20, Cinemachine 6.6, AI Navigation 2.0.17).
