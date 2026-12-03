$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$publish = Join-Path $root 'publish'

New-Item -ItemType Directory -Force $publish | Out-Null

dotnet build (Join-Path $PSScriptRoot 'ds.FullscreenBend\ds.FullscreenBend.csproj') -c Release -nologo -v minimal -o $publish
if ($LASTEXITCODE -ne 0) { throw '.NET build failed.' }

Write-Host "Build OK -> $publish"
