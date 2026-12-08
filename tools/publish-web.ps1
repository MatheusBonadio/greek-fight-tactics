param(
    [string]$Path = "Build/Web",
    [string]$Remote = "",
    [string]$Branch = "gh-pages"
)

$ErrorActionPreference = "Stop"

$MissingBuildExitCode = 2

Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    if (-not (Test-Path (Join-Path $Path "index.html"))) {
        Write-Host "web build not found at $Path; run ./tools/build.ps1 -BuildProfile Web first"
        exit $MissingBuildExitCode
    }

    & ./tools/scan-secrets.ps1 -Path $Path
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }

    if (-not $Remote) {
        $Remote = git remote get-url origin
    }

    $commit = git rev-parse --short HEAD
    $author = git config user.name
    $email = git config user.email
    $staging = Join-Path ([System.IO.Path]::GetTempPath()) "gft-pages-$commit"
    if (Test-Path $staging) {
        Remove-Item -Recurse -Force $staging
    }

    Copy-Item -Recurse $Path $staging
    New-Item -ItemType File (Join-Path $staging ".nojekyll") | Out-Null

    git -C $staging init --quiet --initial-branch $Branch
    git -C $staging add --all
    git -C $staging -c "user.name=$author" -c "user.email=$email" commit --quiet --message "chore: publish web build of $commit"
    git -C $staging push --force $Remote "${Branch}:${Branch}"
    $pushExitCode = $LASTEXITCODE
    Remove-Item -Recurse -Force $staging
    if ($pushExitCode -ne 0) {
        exit $pushExitCode
    }

    if ($Remote -match "github\.com[:/](?<owner>[^/]+)/(?<repo>[^/.]+)") {
        Write-Host "published: https://$($Matches.owner.ToLowerInvariant()).github.io/$($Matches.repo)/"
    }
}
finally {
    Pop-Location
}
