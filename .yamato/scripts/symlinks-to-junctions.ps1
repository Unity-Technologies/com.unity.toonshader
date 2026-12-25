# Replaces git symlink placeholders (checked out with core.symlinks=false) with directory junctions,
# because creating symlinks on Windows requires a privilege that CI agents may not have.
# Usage: powershell -NoProfile -ExecutionPolicy Bypass -File .yamato/scripts/symlinks-to-junctions.ps1 [pathPrefix]
param([string]$PathPrefix = "")

$ErrorActionPreference = 'Stop'
$repoRoot = (git rev-parse --show-toplevel).Trim()
Set-Location $repoRoot

$lsArgs = @('ls-files', '-s')
if ($PathPrefix) { $lsArgs += @('--', $PathPrefix) }

$count = 0
foreach ($line in (& git @lsArgs)) {
    if ($line -notmatch '^120000 [0-9a-f]+ \d+\t(.+)$') { continue }
    $path = $Matches[1]

    $item = Get-Item -LiteralPath $path -Force -ErrorAction SilentlyContinue
    if ($item -and ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        Write-Host "skip (already a link): $path"
        continue
    }
    if (-not $item -or $item.PSIsContainer) {
        throw "Expected a placeholder file at '$path'. Was the checkout done with core.symlinks=false ?"
    }

    $target  = (Get-Content -LiteralPath $path -Raw).Trim()
    $parent  = Split-Path -Parent (Join-Path $repoRoot $path)
    $fullTgt = [IO.Path]::GetFullPath((Join-Path $parent $target))

    if (-not (Test-Path -LiteralPath $fullTgt -PathType Container)) {
        throw "Target of '$path' is not an existing directory: $fullTgt"
    }

    Remove-Item -LiteralPath $path -Force
    New-Item -ItemType Junction -Path $path -Target $fullTgt | Out-Null
    Write-Host "junction: $path -> $fullTgt"
    $count++
}
Write-Host "Created $count junction(s)."
