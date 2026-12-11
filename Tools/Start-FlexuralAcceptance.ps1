param([string]$ManifestPath = '', [string]$CandidateDirectory = '.private\flexural-cleanup\candidate', [switch]$PassThru)
$ErrorActionPreference = 'Stop'
$repository = Split-Path -Parent $PSScriptRoot
$candidate = Join-Path (Join-Path $repository $CandidateDirectory) '3DPIcelandFilamentDB.exe'
if (!(Test-Path -LiteralPath $candidate)) { throw 'Retained flexural candidate is missing.' }
if (!$ManifestPath) {
    $seed = 'C:\Seed-Database\filamentdb.sqlite'
    if (!(Test-Path -LiteralPath $seed)) { throw 'Accepted tester seed is missing.' }
    $id = 'flexural-owner-' + [guid]::NewGuid().ToString('N')
    $root = Join-Path ([IO.Path]::GetTempPath()) ('3DPIceland-Automation\' + $id)
    $folders = @{}
    foreach ($name in @('database','preferences','output','evidence')) {
        $folders[$name] = Join-Path $root $name
        New-Item -ItemType Directory -Path $folders[$name] -Force | Out-Null
    }
    Copy-Item -LiteralPath $seed -Destination (Join-Path $folders.database 'filamentdb.sqlite')
    $ManifestPath = Join-Path $root '.3dpiceland-disposable-profile.json'
    @{
        ProfileId = $id; Purpose = 'verification'; RootPath = $root
        DatabaseFolder = $folders.database; PreferencesFolder = $folders.preferences
        OutputFolder = $folders.output; EvidenceFolder = $folders.evidence
        ExpectedExecutableSha256 = (Get-FileHash -LiteralPath $candidate -Algorithm SHA256).Hash
        ProductionAndFtpsBlocked = $true; UpdatesBlocked = $true
        MaterialCrudAuthorized = $false; RecoveryAuthorized = $false; ReportGenerationAuthorized = $false
    } | ConvertTo-Json | Set-Content -LiteralPath $ManifestPath -Encoding UTF8
}
Write-Host "Disposable flexural test profile: $ManifestPath"
Write-Host 'Reuse this exact manifest with -ManifestPath to test restart persistence. Owner database is blocked.'
$launchLog = Join-Path (Split-Path $ManifestPath) 'launcher.log'
$stdout = Join-Path (Split-Path $ManifestPath) 'launcher-stdout.log'
$stderr = Join-Path (Split-Path $ManifestPath) 'launcher-stderr.log'
"$(Get-Date -Format o) Starting disposable candidate: $candidate" | Set-Content -LiteralPath $launchLog -Encoding UTF8
$process = Start-Process -FilePath $candidate -ArgumentList @('--automation-profile', ('"' + $ManifestPath + '"')) -WorkingDirectory (Split-Path $candidate) -PassThru -RedirectStandardOutput $stdout -RedirectStandardError $stderr
$timer = [Diagnostics.Stopwatch]::StartNew()
while ($timer.Elapsed.TotalSeconds -lt 45) {
    $process.Refresh()
    if ($process.HasExited) {
        $message = "Candidate exited before its main window opened (exit $($process.ExitCode)). Logs: $launchLog ; $stderr"
        Add-Content -LiteralPath $launchLog -Value $message
        throw $message
    }
    if ($process.MainWindowHandle -ne 0 -and $process.MainWindowTitle -like '*VERIFICATION / DISPOSABLE*') {
        $message = "Opened disposable test window. PID: $($process.Id). Manifest: $ManifestPath"
        Write-Host $message
        Add-Content -LiteralPath $launchLog -Value $message
        if ($PassThru) { [pscustomobject]@{ ProcessId = $process.Id; ManifestPath = $ManifestPath; LogPath = $launchLog } }
        return
    }
    Start-Sleep -Milliseconds 250
}
throw "Candidate is still running (PID $($process.Id)) but its main window was not confirmed in 45 seconds. Logs: $launchLog ; $stderr. Do not launch another copy before checking this process."
