param(
    [string]$VendorRoot = 'C:\ai\bob\vendor\jeeves',
    [string]$AgentsSource = ''
)
$ErrorActionPreference = 'Stop'
if (-not $AgentsSource) {
    $AgentsSource = Join-Path $PSScriptRoot '..\AGENTS.md'
}
if (-not (Test-Path -LiteralPath $AgentsSource)) {
    throw "AGENTS.md source missing: $AgentsSource"
}
$destDir = Join-Path $VendorRoot 'jeeves-agent'
New-Item -ItemType Directory -Force -Path $destDir | Out-Null
Copy-Item -LiteralPath $AgentsSource -Destination (Join-Path $destDir 'AGENTS.md') -Force
if (-not (Test-Path -LiteralPath (Join-Path $destDir 'AGENTS.md'))) {
    throw "failed to install AGENTS.md under $destDir"
}
Write-Output "installed $(Join-Path $destDir 'AGENTS.md')"
