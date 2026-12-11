param([string]$ManifestPath = '')
& (Join-Path $PSScriptRoot 'Start-TorsionAcceptance.ps1') -ManifestPath $ManifestPath -CandidateDirectory '.private\v71-torsion-analysis\candidate'
