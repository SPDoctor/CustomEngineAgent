#Requires -Version 7.4

$ErrorActionPreference = 'Stop'
$dotnet = (Get-Command dotnet.exe -CommandType Application).Source
$npx = (Get-Command npx.cmd -CommandType Application).Source
$hostDirectory = Join-Path $PSScriptRoot 'AgentHost'
$project = Join-Path $hostDirectory 'AgentHost.csproj'
$launchSettings = Get-Content (Join-Path $hostDirectory 'Properties\launchSettings.json') -Raw | ConvertFrom-Json
$hostUrl = $launchSettings.profiles.Playground.applicationUrl

$endpoint = $env:Foundry__Endpoint
if ([string]::IsNullOrWhiteSpace($endpoint)) {
    $endpoint = [Environment]::GetEnvironmentVariable('endpoint_gpt-5.4-mini', 'User')
}
if ([string]::IsNullOrWhiteSpace($endpoint)) {
    throw 'Set Foundry__Endpoint to your existing Foundry endpoint before starting Playground.'
}

$listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, ([uri]$hostUrl).Port)
try {
    $listener.Start()
}
catch [Net.Sockets.SocketException] {
    throw "Cannot use $hostUrl for the agent host. Stop the existing listener and try again. $($_.Exception.Message)"
}
finally {
    $listener.Stop()
}

& $dotnet build $project --configuration Debug
if ($LASTEXITCODE -ne 0) {
    throw "Agent host build failed (exit code $LASTEXITCODE)."
}

$agentProcess = $null
$temporaryLog = $null
$http = [Net.Http.HttpClient]::new()
$http.Timeout = [TimeSpan]::FromSeconds(1)
try {
    $agentProcess = Start-Process -FilePath $dotnet -ArgumentList 'bin\Debug\net10.0-windows\AgentHost.dll' `
        -WorkingDirectory $hostDirectory -NoNewWindow -PassThru -Environment @{
            ASPNETCORE_ENVIRONMENT = 'Development'
            DOTNET_ENVIRONMENT = 'Development'
            ASPNETCORE_URLS = $hostUrl
            Foundry__Endpoint = $endpoint
        }

    $timer = [Diagnostics.Stopwatch]::StartNew()
    $ready = $false
    do {
        if ($agentProcess.HasExited) {
            throw "Agent host exited before it became ready (exit code $($agentProcess.ExitCode))."
        }
        try {
            $response = $http.GetAsync($hostUrl).GetAwaiter().GetResult()
            $ready = $response.IsSuccessStatusCode
            $response.Dispose()
        }
        catch [Net.Http.HttpRequestException], [Threading.Tasks.TaskCanceledException] {
            # The host may not be listening yet.
        }
        if (-not $ready) {
            Start-Sleep -Milliseconds 250
        }
    } until ($ready -or $timer.Elapsed.TotalSeconds -ge 30)

    if (-not $ready) {
        throw "Agent host did not become ready at $hostUrl within 30 seconds."
    }

    if (-not $env:M365_AGENTS_PLAYGROUND_LOGFILE -and -not $env:TEAMSAPPTESTER_LOGFILE) {
        $temporaryLog = [IO.Path]::GetTempFileName()
        $env:M365_AGENTS_PLAYGROUND_LOGFILE = $temporaryLog
    }

    Write-Host 'Starting Agents Playground. Open http://127.0.0.1:56150 or use the port printed below.'
    Write-Host 'Press Ctrl+C in this terminal to stop.'
    & $npx --yes --package '@microsoft/m365agentsplayground@0.2.30' agentsplayground `
        -e "$hostUrl/api/messages" -c msteams --disable-telemetry
    if ($LASTEXITCODE -ne 0) {
        throw "Agents Playground exited with code $LASTEXITCODE."
    }
}
finally {
    if ($agentProcess -and -not $agentProcess.HasExited) {
        Stop-Process -Id $agentProcess.Id
    }
    $http.Dispose()
    if ($temporaryLog) {
        Remove-Item Env:\M365_AGENTS_PLAYGROUND_LOGFILE
        Remove-Item -LiteralPath $temporaryLog
    }
}
