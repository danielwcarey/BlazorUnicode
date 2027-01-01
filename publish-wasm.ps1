[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $outputPath = Join-Path $PSScriptRoot 'wasm'
    if (Test-Path -LiteralPath $outputPath) {
        Remove-Item -LiteralPath $outputPath -Recurse -Force
    }
    dotnet publish (Join-Path $PSScriptRoot 'src\BlazorUnicode\BlazorUnicode.csproj') `
        --framework net11.0 `
        --configuration Release `
        --output $outputPath
    if ($LASTEXITCODE -ne 0) {
        throw "WASM publish failed (exit code $LASTEXITCODE)."
    }
}
finally {
    Pop-Location
}
