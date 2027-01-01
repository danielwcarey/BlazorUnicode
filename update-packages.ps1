$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    foreach ($project in Get-ChildItem (Join-Path $PSScriptRoot 'src') -Filter '*.csproj' -Recurse) {
        dotnet package update --project $project.FullName
        if ($LASTEXITCODE -ne 0) {
            throw "Package update failed for $($project.Name) (exit code $LASTEXITCODE)."
        }
    }
}
finally {
    Pop-Location
}