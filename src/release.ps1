# Packs publish\ into a release ZIP with checksum and release notes (from docs\Changelog.md: every version since the
# previous release tag, so versions never released are not lost).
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


# --- Release notes: all changelog sections since the previous release tag (versions never released are included)

function Get-Number([string]$text) {
    $parsed = $null
    if ([version]::TryParse(($text.Trim().TrimStart('v') -replace '-.*$', ''), [ref]$parsed)) { return $parsed }
    return $null
}

$current = Get-Number $version
$previous = $null

foreach ($tag in (git -C $root tag -l 'v*')) {
    $number = Get-Number $tag
    if ($number -and $number -lt $current -and (-not $previous -or $number -gt $previous)) { $previous = $number }
}

$changelog = Get-Content (Join-Path $root 'docs\Changelog.md') -Encoding UTF8
$sections = New-Object System.Collections.Generic.List[object]
$section = $null

foreach ($line in $changelog) {
    if ($line -match '^## (.+)$') {
        $number = Get-Number $Matches[1]
        $wanted = $number -and $number -le $current -and ($(if ($previous) { $number -gt $previous } else { $number -eq $current }))
        $section = if ($wanted) { [pscustomobject]@{ Title = $Matches[1].Trim(); Lines = New-Object System.Collections.Generic.List[string] } } else { $null }
        if ($section) { $sections.Add($section) }
        continue
    }

    if ($section) { $section.Lines.Add($line) }
}

if ($sections.Count -eq 0 -or $sections[0].Title -ne $version) { throw "Section '## $version' not found at the top of docs\Changelog.md." }

$notes = New-Object System.Collections.Generic.List[string]

foreach ($entry in $sections) {
    if ($sections.Count -gt 1) {
        $notes.Add("## $($entry.Title)")
        foreach ($line in $entry.Lines) { $notes.Add(($line -replace '^### ', '#### ')) }
    }
    else {
        foreach ($line in $entry.Lines) { $notes.Add($line) }
    }
}

$notesText = ($notes -join "`n").Trim()
if (-not $notesText) { throw "Section '## $version' in docs\Changelog.md is empty." }

if ($previous) { Write-Host "Release notes: versions after $previous up to $current ($($sections.Count) sections)." }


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
