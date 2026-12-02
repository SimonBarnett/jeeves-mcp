# FR jeeves-mcp #35: public GET probe for https://bob.ntsa.uk front door.
# Exit 0 when every route matches expectations (incl. /gitlocal and /mcp after walrus heal).
# Exit 1 on any mismatch (off-chair monitor treats chair-lag gaps as exit 1, not missing deliverables).
param(
    [string]$BaseUrl = "https://bob.ntsa.uk",
    [double]$TimeoutSec = 15
)

$ErrorActionPreference = "Stop"
$ua = "JeevesAgentBobWebProbe/1.0"
$base = $BaseUrl.TrimEnd("/")

# StatusOr = expected status codes. GapRule = IIS rule when this row is the known chair-lag pair.
$Routes = @(
    @{ Path = "/"; StatusOr = @(200); GapRule = $null },
    @{ Path = "/bob/v1/report"; StatusOr = @(200); GapRule = $null },
    @{ Path = "/bob/v1/digest"; StatusOr = @(200, 301); GapRule = $null },
    @{ Path = "/bob/v1/jira"; StatusOr = @(200); GapRule = $null },
    @{ Path = "/bob/v1/builds"; StatusOr = @(200); GapRule = $null },
    @{ Path = "/bob/v1/models"; StatusOr = @(200); GapRule = $null },
    @{ Path = "/bob/v1/gitcust"; StatusOr = @(200); GapRule = $null },
    @{ Path = "/bob/v1/hours"; StatusOr = @(400); GapRule = $null },
    @{ Path = "/bob/v1/git"; StatusOr = @(405); GapRule = $null },
    @{ Path = "/bob/v1/intake"; StatusOr = @(405); GapRule = $null },
    @{ Path = "/jeeves"; StatusOr = @(200); GapRule = $null },
    @{ Path = "/docs/webhooks/index.html"; StatusOr = @(200); GapRule = $null },
    @{ Path = "/health"; StatusOr = @(404); GapRule = $null },
    @{ Path = "/gitlocal"; StatusOr = @(200, 403); GapRule = "BobGitlocalWebhook" },
    @{ Path = "/mcp"; StatusOr = @(200); GapRule = "BobMcpWebhook_or_backend" }
)

function Invoke-BobWebProbeGet {
    param(
        [string]$Url,
        [double]$Timeout,
        [switch]$FollowRedirect
    )
    $maxRedir = if ($FollowRedirect) { 5 } else { 0 }
    try {
        $resp = Invoke-WebRequest -Uri $Url -Method GET -Headers @{ "User-Agent" = $ua } `
            -MaximumRedirection $maxRedir -TimeoutSec $Timeout -UseBasicParsing
        return [pscustomobject]@{ Ok = $true; Status = [int]$resp.StatusCode; Detail = "" }
    }
    catch [System.Net.WebException] {
        $r = $_.Exception.Response
        if ($r) {
            try {
                $code = [int]$r.StatusCode
            }
            catch {
                $code = 0
            }
            if ($code -gt 0) {
                return [pscustomobject]@{ Ok = $true; Status = $code; Detail = "" }
            }
        }
        return [pscustomobject]@{ Ok = $false; Status = 0; Detail = $_.Exception.Message }
    }
    catch {
        return [pscustomobject]@{ Ok = $false; Status = 0; Detail = $_.Exception.Message }
    }
}

$fail = 0
foreach ($row in $Routes) {
    $url = $base + $row.Path
    $follow = ($row.Path -eq "/bob/v1/digest")
    $probe = Invoke-BobWebProbeGet -Url $url -Timeout $TimeoutSec -FollowRedirect:$follow
    $expect = @($row.StatusOr)
    $gap = $row.GapRule
    if (-not $probe.Ok) {
        Write-Host ("FAIL {0} transport {1}" -f $row.Path, $probe.Detail)
        $fail = 1
        continue
    }
    if ($probe.Status -in $expect) {
        Write-Host ("OK   {0} {1}" -f $row.Path, $probe.Status)
        continue
    }
    $fail = 1
    if ($gap) {
        Write-Host ("GAP  {0} {1} gap_rule={2}" -f $row.Path, $probe.Status, $gap)
    }
    else {
        Write-Host ("FAIL {0} {1} expected {2}" -f $row.Path, $probe.Status, ($expect -join "|"))
    }
}

if ($fail -ne 0) { exit 1 }
exit 0