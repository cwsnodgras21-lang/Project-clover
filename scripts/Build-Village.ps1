[CmdletBinding()]
param(
    [string]$UnityPath = $env:UNITY_EDITOR_PATH,
    [string]$BlenderPath = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe',
    [string]$PreviewDirectory
)
$ErrorActionPreference = 'Stop'
$project = Split-Path $PSScriptRoot -Parent
$version = ((Get-Content (Join-Path $project 'ProjectSettings/ProjectVersion.txt') | Select-String '^m_EditorVersion: ').Line -split ': ', 2)[1]
if (-not $UnityPath) { $UnityPath = "C:\Program Files\Unity\Hub\Editor\$version\Editor\Unity.exe" }
if (-not $PreviewDirectory) { $PreviewDirectory = Join-Path $project 'Artifacts\Previews' }
foreach ($tool in @($UnityPath, $BlenderPath)) {
    if (-not (Test-Path -LiteralPath $tool -PathType Leaf)) { throw "Required executable not found: $tool" }
}
if (Test-Path (Join-Path $project 'Temp\UnityLockfile')) { throw 'Close Project Clover in Unity before rebuilding its generated art.' }
New-Item -ItemType Directory -Force -Path (Join-Path $project 'Artifacts'), $PreviewDirectory | Out-Null

function Invoke-CloverUnity([string]$Method, [string]$LogName) {
    $log = Join-Path $project "Artifacts\$LogName"
    $process = Start-Process -FilePath $UnityPath -ArgumentList @(
        '-batchmode', '-quit', '-projectPath', "`"$project`"",
        '-executeMethod', $Method, '-logFile', "`"$log`""
    ) -WindowStyle Hidden -PassThru
    if (-not $process.WaitForExit(1200000)) {
        Stop-Process -Id $process.Id
        throw "$Method timed out. See $log"
    }
    if ($process.ExitCode -ne 0) { throw "$Method failed with exit code $($process.ExitCode). See $log" }
}

Push-Location $project
try {
    Invoke-CloverUnity 'ProjectClover.Editor.VillageBuilder.Build' 'village-build.log'
    & $BlenderPath --background --factory-startup --python 'scripts/build_rabbit_blender.py'
    if ($LASTEXITCODE -ne 0) { throw "Blender rabbit build failed with exit code $LASTEXITCODE" }
    Invoke-CloverUnity 'ProjectClover.Editor.VillageBuilder.IntegrateRabbit' 'rabbit-integrate.log'
    $env:CLOVER_PREVIEW_DIR = $PreviewDirectory
    Invoke-CloverUnity 'ProjectClover.Editor.VillageBuilder.Capture' 'village-capture.log'
    & (Join-Path $PSScriptRoot 'Verify-Unity.ps1') -Task All -UnityPath $UnityPath
    if ($LASTEXITCODE -ne 0) { throw "Unity verification failed with exit code $LASTEXITCODE" }
    Write-Host "Village rebuild, previews, and tests passed. Previews: $PreviewDirectory"
}
finally { Pop-Location }
