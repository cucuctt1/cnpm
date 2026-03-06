param(
    [int]$BackendPort = 5155,
    [int]$FrontendPort = 5173,
    [int]$TimeoutSeconds = 30,
    [switch]$KeepExistingNgrok
)

$ErrorActionPreference = "Stop"

$workspaceRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$frontendEnvPath = Join-Path $workspaceRoot "frontend/.env"
$backendEnvPath = Join-Path $workspaceRoot "studentAPI/.env"
$pidPath = Join-Path $workspaceRoot ".ngrok-auto.pid"

function Require-Command {
    param([string]$Name)

    if (-not (Get-Command $Name -ErrorAction SilentlyContinue)) {
        throw "Missing required command: $Name. Install it and retry."
    }
}

function Set-EnvValue {
    param(
        [string]$Path,
        [string]$Key,
        [string]$Value
    )

    if (-not (Test-Path $Path)) {
        New-Item -Path $Path -ItemType File -Force | Out-Null
    }

    $escaped = [regex]::Escape($Key)
    $pattern = "^\s*${escaped}\s*=.*$"
    $lines = Get-Content -Path $Path
    $updated = $false

    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match $pattern) {
            $lines[$i] = "$Key=$Value"
            $updated = $true
            break
        }
    }

    if (-not $updated) {
        if ($lines.Count -gt 0 -and $lines[$lines.Count - 1] -ne "") {
            $lines += ""
        }

        $lines += "$Key=$Value"
    }

    $writeOk = $false
    $lastError = $null
    for ($attempt = 1; $attempt -le 8; $attempt++) {
        try {
            Set-Content -Path $Path -Value $lines
            $writeOk = $true
            break
        }
        catch {
            $lastError = $_
            Start-Sleep -Milliseconds 250
        }
    }

    if (-not $writeOk) {
        throw "Failed writing '$Path' after multiple retries. Last error: $($lastError.Exception.Message)"
    }
}

function Merge-CorsOrigins {
    param(
        [string]$Existing,
        [string]$FrontendUrl,
        [int]$Port
    )

    $result = New-Object System.Collections.ArrayList

    function Add-Unique([string]$origin) {
        if ([string]::IsNullOrWhiteSpace($origin)) {
            return
        }

        $normalized = $origin.Trim().TrimEnd('/')
        if (-not $normalized) {
            return
        }

        $already = $false
        foreach ($item in $result) {
            if ($item.Equals($normalized, [System.StringComparison]::OrdinalIgnoreCase)) {
                $already = $true
                break
            }
        }

        if (-not $already) {
            [void]$result.Add($normalized)
        }
    }

    Add-Unique "http://localhost:3000"
    Add-Unique "http://127.0.0.1:3000"
    Add-Unique "http://localhost:$Port"
    Add-Unique "http://127.0.0.1:$Port"

    if (-not [string]::IsNullOrWhiteSpace($Existing)) {
        foreach ($origin in ($Existing -split ",")) {
            Add-Unique $origin
        }
    }

    Add-Unique $FrontendUrl

    return ($result -join ",")
}

function Get-ExistingEnvValue {
    param(
        [string]$Path,
        [string]$Key
    )

    if (-not (Test-Path $Path)) {
        return ""
    }

    foreach ($line in (Get-Content -Path $Path)) {
        if ($line -match "^\s*#") {
            continue
        }

        if ($line -match "^\s*$([regex]::Escape($Key))\s*=\s*(.*)$") {
            return $Matches[1].Trim()
        }
    }

    return ""
}

function Invoke-NgrokApi {
    param(
        [string]$Method,
        [string]$Path,
        [object]$Body = $null
    )

    $uri = "http://127.0.0.1:4040$Path"

    if ($null -eq $Body) {
        return Invoke-RestMethod -Method $Method -Uri $uri -TimeoutSec 3
    }

    $json = $Body | ConvertTo-Json -Depth 10
    return Invoke-RestMethod -Method $Method -Uri $uri -TimeoutSec 3 -ContentType "application/json" -Body $json
}

function Wait-ForNgrokApi {
    param([int]$Seconds)

    $deadline = (Get-Date).AddSeconds($Seconds)
    while ((Get-Date) -lt $deadline) {
        try {
            $null = Invoke-NgrokApi -Method "GET" -Path "/api/tunnels"
            return
        }
        catch {
            Start-Sleep -Milliseconds 400
        }
    }

    throw "ngrok local API (http://127.0.0.1:4040) did not become ready within $Seconds seconds."
}

function Wait-ForTunnelUrls {
    param(
        [int]$BePort,
        [int]$FePort,
        [int]$Seconds
    )

    $deadline = (Get-Date).AddSeconds($Seconds)

    while ((Get-Date) -lt $deadline) {
        $response = Invoke-NgrokApi -Method "GET" -Path "/api/tunnels"
        $beUrl = ""
        $feUrl = ""

        foreach ($tunnel in $response.tunnels) {
            $addr = "$($tunnel.config.addr)"
            $url = "$($tunnel.public_url)"

            if ([string]::IsNullOrWhiteSpace($url) -or -not $url.StartsWith("https://")) {
                continue
            }

            if ($addr -match "(^|:)${BePort}$") {
                $beUrl = $url.TrimEnd('/')
            }

            if ($addr -match "(^|:)${FePort}$") {
                $feUrl = $url.TrimEnd('/')
            }
        }

        if ($beUrl -and $feUrl) {
            return @{
                BeUrl = $beUrl
                FeUrl = $feUrl
            }
        }

        Start-Sleep -Milliseconds 400
    }

    throw "Unable to discover both ngrok URLs for ports $BePort and $FePort."
}

function New-TunnelWithRetry {
    param(
        [string]$Name,
        [int]$Port,
        [int]$Seconds
    )

    $deadline = (Get-Date).AddSeconds($Seconds)
    while ((Get-Date) -lt $deadline) {
        try {
            Invoke-NgrokApi -Method "POST" -Path "/api/tunnels" -Body @{ name = $Name; proto = "http"; addr = "$Port" } | Out-Null
            return
        }
        catch {
            $message = $_.Exception.Message
            if ($message -match "not yet ready to start tunnels" -or $message -match "successful ngrok tunnel session has not yet been established") {
                Start-Sleep -Milliseconds 500
                continue
            }

            throw
        }
    }

    throw "Timed out waiting for ngrok session readiness while creating tunnel '$Name' for port $Port."
}

Require-Command -Name "ngrok"

if (-not $KeepExistingNgrok) {
    try {
        $existing = Invoke-NgrokApi -Method "GET" -Path "/api/tunnels"
        if ($existing.tunnels.Count -gt 0) {
            Write-Host "Existing ngrok tunnels detected. Stopping ngrok processes before creating new links..."
            Get-Process -Name "ngrok" -ErrorAction SilentlyContinue | Stop-Process -Force
            Start-Sleep -Seconds 1
        }
    }
    catch {
        # ngrok may not be running, ignore.
    }
}

Write-Host "Starting ngrok agent..."
$ngrokProc = Start-Process -FilePath "ngrok" -ArgumentList @("start", "--none", "--log", "stdout") -PassThru
Set-Content -Path $pidPath -Value $ngrokProc.Id

if ($ngrokProc.HasExited) {
    throw "ngrok process exited immediately. Run 'ngrok config check' and ensure your authtoken is configured."
}

Wait-ForNgrokApi -Seconds $TimeoutSeconds

# Remove stale tunnel names if present in this agent session.
try { Invoke-NgrokApi -Method "DELETE" -Path "/api/tunnels/be" | Out-Null } catch {}
try { Invoke-NgrokApi -Method "DELETE" -Path "/api/tunnels/fe" | Out-Null } catch {}

Write-Host "Creating backend and frontend tunnels..."
New-TunnelWithRetry -Name "be" -Port $BackendPort -Seconds $TimeoutSeconds
New-TunnelWithRetry -Name "fe" -Port $FrontendPort -Seconds $TimeoutSeconds

$urls = Wait-ForTunnelUrls -BePort $BackendPort -FePort $FrontendPort -Seconds $TimeoutSeconds
$beUrl = $urls.BeUrl
$feUrl = $urls.FeUrl
$feHost = ([System.Uri]$feUrl).Host

Write-Host "Updating frontend/.env and studentAPI/.env..."

Set-EnvValue -Path $frontendEnvPath -Key "VITE_DEV_PORT" -Value "$FrontendPort"
Set-EnvValue -Path $frontendEnvPath -Key "VITE_API_BASE_URL" -Value "/api"
# Keep proxy on local backend to avoid ngrok interstitial HTML responses.
Set-EnvValue -Path $frontendEnvPath -Key "VITE_API_PROXY_TARGET" -Value "http://127.0.0.1:$BackendPort"
Set-EnvValue -Path $frontendEnvPath -Key "VITE_FE_NGROK_URL" -Value $feUrl
Set-EnvValue -Path $frontendEnvPath -Key "VITE_FE_NGROK_HOST" -Value $feHost
Set-EnvValue -Path $frontendEnvPath -Key "VITE_BE_NGROK_URL" -Value $beUrl
Set-EnvValue -Path $frontendEnvPath -Key "VITE_HMR_HOST" -Value $feHost
Set-EnvValue -Path $frontendEnvPath -Key "VITE_HMR_PROTOCOL" -Value "wss"
Set-EnvValue -Path $frontendEnvPath -Key "VITE_HMR_CLIENT_PORT" -Value "443"
Set-EnvValue -Path $frontendEnvPath -Key "VITE_ALLOWED_HOSTS" -Value "localhost,127.0.0.1,.ngrok-free.app,.ngrok.io,$feHost"

Set-EnvValue -Path $backendEnvPath -Key "APP_PORT" -Value "$BackendPort"
Set-EnvValue -Path $backendEnvPath -Key "NGROK_URL" -Value $feUrl

$existingCors = Get-ExistingEnvValue -Path $backendEnvPath -Key "CORS_ALLOWED_ORIGINS"
$newCors = Merge-CorsOrigins -Existing $existingCors -FrontendUrl $feUrl -Port $FrontendPort
Set-EnvValue -Path $backendEnvPath -Key "CORS_ALLOWED_ORIGINS" -Value $newCors

if (-not (Get-ExistingEnvValue -Path $backendEnvPath -Key "CORS_ALLOW_NGROK_WILDCARD")) {
    Set-EnvValue -Path $backendEnvPath -Key "CORS_ALLOW_NGROK_WILDCARD" -Value "false"
}

Write-Host ""
Write-Host "Done. ngrok links are ready and env files are synced:"
Write-Host "- Backend tunnel: $beUrl"
Write-Host "- Frontend tunnel: $feUrl"
Write-Host ""
Write-Host "Next:"
Write-Host "1) Start backend:  dotnet run --project .\\studentAPI"
Write-Host "2) Start frontend: npm run dev --prefix .\\frontend"
Write-Host "3) Open FE tunnel URL in browser"
Write-Host ""
Write-Host "To stop ngrok later: Get-Process ngrok | Stop-Process"
