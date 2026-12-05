param(
    [switch]$Release,
    [string]$Output
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$publish = if ($Output) { $Output } else { Join-Path $root 'publish' }

New-Item -ItemType Directory -Force $publish | Out-Null

# -Release: no debug symbols (.pdb) at all
$symbols = @()
if ($Release) { $symbols = @('-p:DebugType=none', '-p:DebugSymbols=false') }

dotnet build (Join-Path $PSScriptRoot 'ds.FullscreenBend\ds.FullscreenBend.csproj') -c Release -nologo -v minimal -o $publish @symbols
if ($LASTEXITCODE -ne 0) { throw '.NET build failed.' }

Write-Host "Build OK -> $publish"
