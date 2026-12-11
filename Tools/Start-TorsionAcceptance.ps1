param([string]$ManifestPath = '', [string]$CandidateDirectory = '.private\v71-torsion\candidate')
$ErrorActionPreference = 'Stop'
$repository = Split-Path -Parent $PSScriptRoot
$candidate = Join-Path (Join-Path $repository $CandidateDirectory) '3DPIcelandFilamentDB.exe'
if (!(Test-Path -LiteralPath $candidate)) { throw 'Retained torsion candidate is missing.' }
if (!$ManifestPath) {
    $seed = 'C:\Seed-Database\filamentdb.sqlite'
    if (!(Test-Path -LiteralPath $seed)) { throw 'Accepted tester seed is missing.' }
    $id = 'torsion-owner-' + [guid]::NewGuid().ToString('N')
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
Write-Host "Disposable torsion test profile: $ManifestPath"
Write-Host 'Reuse this exact manifest with -ManifestPath to test restart persistence. Owner database is blocked.'
Start-Process -FilePath $candidate -ArgumentList @('--automation-profile', ('"' + $ManifestPath + '"')) -WorkingDirectory (Split-Path $candidate) -WindowStyle Normal
