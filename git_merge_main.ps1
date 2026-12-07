# Merges dev into main, tags the version from src\Directory.Build.props and pushes both (the tag starts the release
# on GitHub). Stops at the first error with exit code 1.

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

function Invoke-Git {
    Write-Host -ForegroundColor DarkGray "> git $($args -join ' ')"
    git @args
    if ($LASTEXITCODE -ne 0) { throw "git $($args -join ' ') failed with exit code $LASTEXITCODE" }
}


function Assert-Branch([string]$name) {
    $current = git branch --show-current
    if ($current -ne $name) { throw "Not on branch $name (on '$current')." }
}


try {
    # VERSION AND TAG
    [xml]$props = Get-Content 'src\Directory.Build.props' -Encoding UTF8
    $version = "$($props.Project.PropertyGroup.InformationalVersion)".Trim()
    if (-not $version) { throw 'InformationalVersion not found in src\Directory.Build.props.' }
    $tag = "v$version"

    git rev-parse -q --verify "refs/tags/$tag" | Out-Null
    if ($LASTEXITCODE -eq 0) { throw "Tag $tag already exists - raise the version first." }

    # CHECK DEV
    Assert-Branch dev
    if (git status --porcelain --untracked-files=no) { throw 'Uncommitted changes on dev - commit first.' }

    # PUSH DEV
    Write-Host -ForegroundColor Yellow 'Pushing dev'
    Invoke-Git push origin dev

    # SWITCH TO MAIN, GET THE STATE FROM GITHUB
    Write-Host -ForegroundColor Yellow 'Switching to main'
    Invoke-Git switch main
    Assert-Branch main
    Invoke-Git pull --ff-only github main

    # MERGE DEV
    Write-Host -ForegroundColor Yellow "Merging dev ($version)"
    Invoke-Git merge --no-ff dev -m "Merge dev: $version"
    Invoke-Git push origin main

    # TAG (STARTS THE RELEASE)
    Write-Host -ForegroundColor Yellow "Tagging $tag"
    Invoke-Git tag -a $tag -m "ds.FullscreenBend $version"
    Invoke-Git push origin $tag

    # BACK TO DEV, TAKE OVER THE MERGE COMMIT
    Write-Host -ForegroundColor Yellow 'Back to dev'
    Invoke-Git switch dev
    Invoke-Git merge --ff-only main
    Invoke-Git push origin dev

    Write-Host -ForegroundColor Green "Done: $tag pushed, the release is being built on GitHub (Actions)."
}
catch {
    Write-Host -ForegroundColor Red $_.Exception.Message
    Write-Host -ForegroundColor Red "Stopped on branch '$(git branch --show-current)'."
    exit 1
}