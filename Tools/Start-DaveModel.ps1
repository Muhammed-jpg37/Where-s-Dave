# AI-assisted: Codex. See Docs/prompt_log.md.
param([switch]$Install, [string]$ModelDir="$env:LOCALAPPDATA\WhereIsDave\Dialogue")
$ErrorActionPreference='Stop'
function Get-VerifiedFile($url,$path,$sha) {
    if (!(Test-Path -LiteralPath $path)) {
        if (!$Install) { throw 'Run with -Install once to download the model and server.' }
        curl.exe -fL --retry 2 $url -o "$path.partial"
        if ($LASTEXITCODE -or (Get-FileHash "$path.partial").Hash -ne $sha) { throw "Download failed validation: $path" }
        Move-Item -LiteralPath "$path.partial" -Destination $path
    }
    if ((Get-FileHash -LiteralPath $path).Hash -ne $sha) { throw "Hash mismatch: $path" }
}
New-Item -ItemType Directory -Path $ModelDir -Force | Out-Null
Get-VerifiedFile 'https://huggingface.co/Qwen/Qwen2.5-0.5B-Instruct-GGUF/resolve/main/qwen2.5-0.5b-instruct-q4_k_m.gguf' "$ModelDir\qwen.gguf" '74a4da8c9fdbcd15bd1f6d01d621410d31c6fc00986f5eb687824e7b93d7a9db'
Get-VerifiedFile 'https://github.com/ggml-org/llama.cpp/releases/download/b13413/llama-b13413-bin-win-cpu-x64.zip' "$ModelDir\llama.zip" '45d96dc05c6401bf543b2434da79616cd6bd4bfc51f573853abae9520df5641c'
$exe="$ModelDir\llama\llama-server.exe"
if (!(Test-Path $exe)) { Expand-Archive "$ModelDir\llama.zip" "$ModelDir\llama" }
if (Get-NetTCPConnection -LocalPort 18085 -State Listen -ErrorAction SilentlyContinue) {
    throw 'Port 18085 is already in use. Check whether Dave dialogue is already running.'
}
$server=Start-Process -FilePath $exe -ArgumentList '-m qwen.gguf --host 127.0.0.1 --port 18085 -c 2048 -t 4 -np 1' -WorkingDirectory $ModelDir -WindowStyle Hidden -PassThru
Write-Output "Dave dialogue PID $($server.Id). To stop use Stop-Process -Id $($server.Id)"
