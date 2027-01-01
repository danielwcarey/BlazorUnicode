[CmdletBinding()]
param(
    [switch]$Wasm
)

$ErrorActionPreference = 'Stop'
$dockerfile = if ($Wasm) { 'Dockerfile.wasm' } else { 'Dockerfile' }
$image = if ($Wasm) { 'blazorunicode-wasm' } else { 'blazorunicode' }

docker build --tag $image -f (Join-Path $PSScriptRoot $dockerfile) $PSScriptRoot
if ($LASTEXITCODE -ne 0) {
    throw "Docker build failed for $image (exit code $LASTEXITCODE)."
}