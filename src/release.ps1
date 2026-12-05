# Packs publish\ into a release ZIP with checksum and release notes (from docs\Changelog.md).
# Output: tmp\release\ds.FullscreenBend-<version>.zip, .zip.sha256, notes.md
# Run build.cmd first. Used by .github\workflows\release.yml, also runs locally.

param(
    [string]$Tag
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$publish = Join-Path $root 'publish'
$out = Join-Path $root 'tmp\release'


# --- Version

[xml]$props = Get-Content (Join-Path $PSScriptRoot 'Directory.Build.props') -Encoding UTF8
$version = "$($props.Project.PropertyGroup.InformationalVersion)".Trim()
if (-not $version) { throw 'InformationalVersion not found in Directory.Build.props.' }

if ($Tag -and $Tag -ne "v$version") {
    throw "Tag '$Tag' does not match the version 'v$version' in Directory.Build.props."
}

if (-not (Test-Path (Join-Path $publish 'ds.FullscreenBend.exe'))) {
    throw 'publish\ds.FullscreenBend.exe missing - run build.cmd first.'
}


# --- Release notes: section "## <version>" of the changelog

$changelog = Get-Content (Join-Path $root 'docs\Changelog.md') -Encoding UTF8
$start = [Array]::IndexOf($changelog, "## $version")
if ($start -lt 0) { throw "Section '## $version' not found in docs\Changelog.md." }

$notes = New-Object System.Collections.Generic.List[string]
for ($i = $start + 1; $i -lt $changelog.Count; $i++) {
    if ($changelog[$i] -match '^## ') { break }
    $notes.Add($changelog[$i])
}

$notesText = ($notes -join "`n").Trim()
if (-not $notesText) { throw "Section '## $version' in docs\Changelog.md is empty." }


# --- ZIP without debug symbols, checksum

if (Test-Path $out) { Remove-Item -Recurse -Force $out }
$stage = Join-Path $out 'ds.FullscreenBend'
New-Item -ItemType Directory -Force $stage | Out-Null

Copy-Item (Join-Path $publish '*') $stage -Recurse -Exclude '*.pdb'

$zipName = "ds.FullscreenBend-$version.zip"
$zip = Join-Path $out $zipName
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip
Remove-Item -Recurse -Force $stage

$hash = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant()
$utf8 = New-Object System.Text.UTF8Encoding $false
[IO.File]::WriteAllText("$zip.sha256", "$hash  $zipName`n", $utf8)
[IO.File]::WriteAllText((Join-Path $out 'notes.md'), "$notesText`n", $utf8)

Write-Host "Release $version -> $out"
Write-Host "SHA-256 $hash"

if ($env:GITHUB_OUTPUT) {
    Add-Content $env:GITHUB_OUTPUT "version=$version"
    Add-Content $env:GITHUB_OUTPUT "zip=$zip"
    Add-Content $env:GITHUB_OUTPUT "notes=$(Join-Path $out 'notes.md')"
}
