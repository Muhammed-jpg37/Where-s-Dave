# AI-assisted: written with Codex: script that fetches the model files; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
# Fetches the local dialogue model (DaveDialogue, about 3.6 GB) if this clone only has Git LFS pointers.
# A normal clone with Git LFS already has it. Builds get their copy automatically.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
git -C $root lfs install --local
git -C $root lfs pull --include "DaveDialogue/**"
if ($LASTEXITCODE) { throw "git lfs pull failed" }
Write-Output "Ready. Start the game; free conversation switches on after about 15 seconds."
