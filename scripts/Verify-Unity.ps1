[CmdletBinding()]
param(
    [ValidateSet('All', 'Compile', 'EditMode', 'PlayMode', 'ExportIOS', 'Configure')]
    [string]$Task = 'All',
    [string]$UnityPath = $env:UNITY_EDITOR_PATH,
    [ValidateRange(1, 120)][int]$TimeoutMinutes = 20
)
$ErrorActionPreference = 'Stop'
$project = Split-Path $PSScriptRoot -Parent
$versionFile = Join-Path $project 'ProjectSettings/ProjectVersion.txt'
$version = ((Get-Content $versionFile | Select-String '^m_EditorVersion: ').Line -split ': ', 2)[1]
if (-not $UnityPath) {
    $UnityPath = "C:\Program Files\Unity\Hub\Editor\$version\Editor\Unity.exe"
}
if (-not (Test-Path -LiteralPath $UnityPath -PathType Leaf)) { throw "Unity editor not found: $UnityPath" }
if (Test-Path (Join-Path $project 'Temp/UnityLockfile')) { throw 'Close this project in Unity before running automation.' }
$artifacts = Join-Path $project 'Artifacts'
New-Item -ItemType Directory -Force -Path $artifacts | Out-Null
$tasks = if ($Task -eq 'All') { @('Compile', 'EditMode', 'PlayMode') } else { @($Task) }
foreach ($step in $tasks) {
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
    $log = Join-Path $artifacts "$stamp-$step.log"
    $result = Join-Path $artifacts "$stamp-$step.xml"
    $arguments = @('-batchmode', '-projectPath', "`"$project`"", '-logFile', "`"$log`"")
    # Keep a graphics device for PlayMode tests; rendering-related tests may need it.
    if ($step -ne 'PlayMode') { $arguments += '-nographics' }
    if ($step -in @('EditMode', 'PlayMode')) {
        $arguments += @('-runTests', '-testPlatform', $step, '-testResults', "`"$result`"")
        # Do not add -quit: the test runner exits when the asynchronous run finishes.
    } else {
        $method = switch ($step) {
            'Compile' { 'ValidateCompilation' }
            'Configure' { 'Configure' }
            'ExportIOS' { 'ExportIOS' }
        }
        $arguments += @('-quit', '-executeMethod', "ProjectClover.Editor.ProjectAutomation.$method")
        if ($step -eq 'ExportIOS') { $arguments += @('-buildTarget', 'iOS') }
    }
    Write-Host "Running $step with Unity $version. Log: $log"
    $process = Start-Process -FilePath $UnityPath -ArgumentList $arguments -PassThru -WindowStyle Hidden
    if (-not $process.WaitForExit($TimeoutMinutes * 60000)) {
        Stop-Process -Id $process.Id -Force -ErrorAction SilentlyContinue
        throw "$step timed out. See $log"
    }
    if ($process.ExitCode -ne 0) { throw "$step failed with exit code $($process.ExitCode). See $log" }
    if ($step -in @('EditMode', 'PlayMode')) {
        if (-not (Test-Path $result)) { throw "Missing test results: $result" }
        [xml]$xml = Get-Content $result -Raw
        $run = $xml.'test-run'
        if (-not $run -or [int]$run.total -lt 1 -or [int]$run.passed -lt 1 -or $run.result -ne 'Passed') {
            throw "$step did not pass a non-empty test suite. See $result"
        }
        Write-Host "$step passed: $($run.passed) tests. Results: $result"
    } else {
        $marker = if ($step -eq 'ExportIOS') { 'CLOVER_IOS_EXPORT_OK' } else { 'CLOVER_COMPILATION_OK' }
        if (-not (Select-String -LiteralPath $log -Pattern $marker -SimpleMatch -Quiet)) {
            throw "Missing completion marker for $step. See $log"
        }
        Write-Host "$step passed."
    }
}
