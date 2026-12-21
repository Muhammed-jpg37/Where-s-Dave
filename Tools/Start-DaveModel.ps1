# AI-assisted: written with Codex and Claude (Opus 5.5). See Docs/prompt_log.md.
# Downloads the optional local dialogue model (about 2.5 GB) into DaveDialogue. The game starts it by itself.
#   In the project:  ./Tools/Start-DaveModel.ps1
#   For a build:     ./Tools/Start-DaveModel.ps1 -Target "D:\Builds\UnityBuilds"
param([string]$Target = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$folder = Join-Path $Target 'DaveDialogue'
New-Item -ItemType Directory -Path $folder -Force | Out-Null
function Get-VerifiedFile($url, $path, $sha) {
    if (!(Test-Path -LiteralPath $path)) {
        Write-Output "Downloading $(Split-Path $path -Leaf) ..."
        curl.exe -fL --retry 3 $url -o "$path.partial"
        if ($LASTEXITCODE) { throw "Download failed: $url" }
        if ((Get-FileHash -LiteralPath "$path.partial").Hash -ne $sha) { throw "Hash mismatch, file not used: $path.partial" }
        Move-Item -LiteralPath "$path.partial" -Destination $path
    }
}
Get-VerifiedFile 'https://github.com/ggml-org/llama.cpp/releases/download/b13413/llama-b13413-bin-win-vulkan-x64.zip' "$folder\llama.zip" '0589eba026e63050fb002850e841696dae23fc83a18f3f1f5596470d373217fd'
Get-VerifiedFile 'https://huggingface.co/Qwen/Qwen3-4B-GGUF/resolve/main/Qwen3-4B-Q4_K_M.gguf' "$folder\qwen3-4b-q4_k_m.gguf" '7485fe6f11af29433bc51cab58009521f205840f5b4ae3a32fa7f92e8534fdf5'
if (!(Test-Path "$folder\llama\llama-server.exe")) { Expand-Archive "$folder\llama.zip" "$folder\llama" }
Write-Output "Ready: $folder. Start the game; free conversation switches on after about 15 seconds."
