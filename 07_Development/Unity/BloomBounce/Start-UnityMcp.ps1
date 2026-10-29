param()
$ErrorActionPreference = 'Stop'
$endpoint = 'http://127.0.0.1:8080'
try {
    $status = Invoke-RestMethod "$endpoint/api/instances" -TimeoutSec 2
    if ($status.success) { Write-Output "Unity MCP is already running: $endpoint/mcp"; return }
} catch { }

$uvx = (Get-Command uvx -ErrorAction Stop).Source
$logDirectory = Join-Path $PSScriptRoot 'Logs\McpServer'
New-Item -ItemType Directory -Path $logDirectory -Force | Out-Null
$env:UV_CACHE_DIR = Join-Path $env:TEMP 'bloom-unity-mcp-uv'
$env:UV_TOOL_DIR = Join-Path $env:TEMP 'bloom-unity-mcp-tools'
$env:UV_PYTHON_DOWNLOADS = 'never'
$env:UNITY_MCP_TELEMETRY_ENABLED = 'false'
$server = Start-Process -FilePath $uvx -ArgumentList @('--from', 'mcpforunityserver==10.3.0', 'mcp-for-unity', '--transport', 'http', '--http-url', $endpoint) -WorkingDirectory $PSScriptRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $logDirectory 'stdout.log') -RedirectStandardError (Join-Path $logDirectory 'stderr.log')
for ($attempt = 0; $attempt -lt 30; $attempt++) {
    Start-Sleep -Seconds 1
    try {
        $status = Invoke-RestMethod "$endpoint/api/instances" -TimeoutSec 1
        if ($status.success) { Write-Output "Unity MCP is ready: $endpoint/mcp. In Unity choose Bloom Bounce > Connect local Unity MCP."; return }
    } catch { }
    if ($server.HasExited) { throw "Unity MCP exited. See $logDirectory\stderr.log." }
}
throw "Unity MCP is still starting. Check $logDirectory\stderr.log before trying again."
