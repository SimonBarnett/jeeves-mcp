#Requires -Version 5.1
<#
.SYNOPSIS
  FR jeeves-mcp#121: pack JeevesAgent release artifacts only (no MSI, no bobiverse chair).
#>
[CmdletBinding()]
param(
    [string]$RepoRoot = '',
    [Parameter(Mandatory)]
    [string]$OutDir,
    [Parameter(Mandatory)]
    [string]$Version
)
$ErrorActionPreference = 'Stop'
if (-not $RepoRoot) {
    $RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
}
$proj = Join-Path $RepoRoot 'launcher\JeevesAgent.csproj'
$agents = Join-Path $RepoRoot 'AGENTS.md'
if (-not (Test-Path -LiteralPath $proj)) { throw "missing $proj" }
if (-not (Test-Path -LiteralPath $agents)) { throw "missing AGENTS.md" }

$stage = Join-Path $RepoRoot 'release-pack-staging'
if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
New-Item -ItemType Directory -Force -Path $stage | Out-Null
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

dotnet publish $proj --configuration Release --runtime win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true --output $stage
if ($LASTEXITCODE -ne 0) { throw "dotnet publish exit $LASTEXITCODE" }

$exe = Join-Path $stage 'JeevesAgent.exe'
if (-not (Test-Path -LiteralPath $exe -PathType Leaf)) { throw 'JeevesAgent.exe missing after publish' }

$hash = (Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash.ToLowerInvariant()
$sidecarName = 'JeevesAgent.exe.sha256'
$sidecar = Join-Path $stage $sidecarName
"$hash  JeevesAgent.exe" | Set-Content -Path $sidecar -Encoding ascii -NoNewline
Add-Content -Path $sidecar -Value ''
$sidecarHash = ((Get-Content -LiteralPath $sidecar -Raw) -split '\s+')[0]
if ($sidecarHash -ne (Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash.ToLowerInvariant()) {
    throw 'JeevesAgent.exe SHA-256 sidecar verification failed'
}

Copy-Item -LiteralPath $agents -Destination (Join-Path $stage 'jeeves-agent-AGENTS.md') -Force

# FR #121: jeeves-agent-AGENTS.md is intentional pack output; exempt from jeeves- forbidden scan.
$allowedPackNames = @('jeeves-agent-AGENTS.md')
$forbidden = @('jeeves-', 'bob-', 'airc-', 'ergo.exe')
Get-ChildItem -LiteralPath $stage -Recurse -File | ForEach-Object {
    if ($allowedPackNames -contains $_.Name) { return }
    foreach ($prefix in $forbidden) {
        if ($_.Name -like "$prefix*" -or $_.Name -eq 'ergo.exe') {
            throw "jeeves-mcp pack must not emit $($_.Name) (FR #121)"
        }
    }
}

foreach ($name in @('JeevesAgent.exe', 'JeevesAgent.exe.sha256', 'jeeves-agent-AGENTS.md')) {
    Copy-Item -LiteralPath (Join-Path $stage $name) -Destination (Join-Path $OutDir $name) -Force
}

$commit = ''
try {
    $commit = (git -C $RepoRoot rev-parse HEAD).Trim()
} catch {
    $commit = 'unknown'
}
$manifest = @{
    repo           = 'SimonBarnett/jeeves-mcp'
    tag            = "v$Version"
    source_commit  = $commit
    exe_sha256     = $hash
    pack_time_utc  = [DateTime]::UtcNow.ToString('o')
}
$manifestPath = Join-Path $OutDir 'JeevesAgent.MANIFEST.json'
$manifest | ConvertTo-Json -Compress | Set-Content -LiteralPath $manifestPath -Encoding utf8

Write-Host "INFO JeevesAgent release pack at $OutDir (v$Version)"