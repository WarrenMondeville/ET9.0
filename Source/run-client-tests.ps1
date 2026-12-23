param(
    [ValidateSet("EditMode", "PlayMode")]
    [string]$Platform = "EditMode",
    [string]$UnityPath = "",
    [string]$Filter = "",
    [string]$ResultsPath = "",
    [switch]$NoGraphics
)

# 客户端单元测试（Unity Test Framework）跑批脚本。
# 覆盖 Assets/Scripts/Tests 下的 ET.Tests.Client.EditMode 程序集（ET.Model + ET.View）。
#
# 为什么必须 batchmode：Unity 同一工程只允许一个实例，编辑器开着时 batchmode 会直接失败。
# 用法：
#   powershell -ExecutionPolicy Bypass -File Source\run-client-tests.ps1
#   powershell -ExecutionPolicy Bypass -File Source\run-client-tests.ps1 -Filter "ET.ClientTests.ViewRedDotTests"
#   powershell -ExecutionPolicy Bypass -File Source\run-client-tests.ps1 -NoGraphics
#
# 结果：默认写 Temp/ClientTests/{EditMode,PlayMode}-results.xml 与同名 .log（都不入库）。
$ErrorActionPreference = "Stop"
$sourceRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $sourceRoot
Set-Location $repoRoot

function Resolve-UnityEditor() {
    if ($UnityPath -ne "") { return $UnityPath }
    $versionFile = Join-Path $repoRoot "ProjectSettings/ProjectVersion.txt"
    if (-not (Test-Path $versionFile)) { return "" }
    $version = ((Select-String -Path $versionFile -Pattern "m_EditorVersion: (.+)").Matches[0].Groups[1].Value).Trim()
    $candidates = @(
        (Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Unity.exe"),
        (Join-Path ${env:ProgramFiles(x86)} "Unity/Hub/Editor/$version/Editor/Unity.exe"),
        "D:\Program Files\Unity\Hub\Editor\$version\Editor\Unity.exe",
        "E:\Program Files\Unity\Hub\Editor\$version\Editor\Unity.exe"
    )
    foreach ($c in $candidates) { if ($c -and (Test-Path $c)) { return $c } }
    return ""
}

$editor = Resolve-UnityEditor
if ($editor -eq "" -or -not (Test-Path $editor)) {
    Write-Host "找不到 Unity 编辑器：请用 -UnityPath 显式指定 Unity.exe，或设置环境变量 UNITY_EDITOR_PATH" -ForegroundColor Red
    exit 1
}
if ($env:UNITY_EDITOR_PATH -and $UnityPath -eq "") {
    if (Test-Path $env:UNITY_EDITOR_PATH) { $editor = $env:UNITY_EDITOR_PATH }
}

# 编辑器开着时 batchmode 会失败，先给出明确提示（而不是让 Unity 抛一堆锁错误）
$lockFile = Join-Path $repoRoot "Temp/UnityLockfile"
$running = @(Get-Process Unity -ErrorAction SilentlyContinue)
if ($running.Count -gt 0) {
    Write-Host ""
    Write-Host "检测到 Unity 正在运行：同一工程不能同时开两个实例，请先关闭编辑器再跑本脚本。" -ForegroundColor Yellow
    $running | Select-Object Id, StartTime, Path | Format-Table -AutoSize | Out-String | Write-Host
    exit 3
}

# batchmode 退出后 Temp/UnityLockfile 常常残留（0 字节），没有 Unity 进程时它是陈旧的，直接清掉
if (Test-Path $lockFile) {
    Write-Host "清理陈旧的 Temp/UnityLockfile（当前没有 Unity 进程）" -ForegroundColor Yellow
    Remove-Item $lockFile -Force -ErrorAction SilentlyContinue
}

if ($ResultsPath -eq "") {
    $ResultsPath = Join-Path $repoRoot "Temp/ClientTests/$Platform-results.xml"
}
$resultsDir = Split-Path -Parent $ResultsPath
if (-not (Test-Path $resultsDir)) { New-Item -ItemType Directory -Force -Path $resultsDir | Out-Null }
$logPath = [IO.Path]::ChangeExtension($ResultsPath, ".log")
# 只清掉本次要写的产物，避免"读到上一次的结果"却以为这次通过了
foreach ($stale in @($ResultsPath, $logPath)) {
    if (Test-Path $stale) { Remove-Item $stale -Force -ErrorAction SilentlyContinue }
}

Write-Host "Unity   : $editor"
Write-Host "Platform: $Platform"
Write-Host "Results : $ResultsPath"
Write-Host "Log     : $logPath"

$unityArgs = @(
    "-batchmode",
    "-projectPath", $repoRoot,
    "-runTests",
    "-testPlatform", $Platform,
    "-testResults", $ResultsPath,
    "-logFile", $logPath
)
if ($NoGraphics) { $unityArgs += "-nographics" }
if ($Filter -ne "") { $unityArgs += @("-testFilter", $Filter) }

# Unity.exe 是 GUI 子系统程序，PowerShell 的 & 调用不会等它结束（会立刻返回、$LASTEXITCODE 为空），
# 必须用 Start-Process -Wait，否则会在测试还没跑完时就去看结果文件。
$unityProcess = Start-Process -FilePath $editor -ArgumentList $unityArgs -PassThru -Wait
$exitCode = $unityProcess.ExitCode

Write-Host ""
if (-not (Test-Path $ResultsPath)) {
    Write-Host "没有生成测试结果文件，Unity 可能在跑测试前就退出了（exit $exitCode）。看日志：$logPath" -ForegroundColor Red
    if (Test-Path $logPath) {
        Get-Content $logPath -Tail 40 | ForEach-Object { Write-Host "  $_" }
    }
    exit 1
}

[xml]$results = Get-Content $ResultsPath
$run = $results.'test-run'
$total = $run.total
$passed = $run.passed
$failed = $run.failed
$skipped = $run.skipped
$duration = $run.duration

Write-Host "=== 结果 ===" -ForegroundColor Cyan
Write-Host ("total={0}  passed={1}  failed={2}  skipped={3}  duration={4}s" -f $total, $passed, $failed, $skipped, $duration)

$failedCases = @($results.SelectNodes("//test-case[@result='Failed']"))
if ($failedCases.Count -gt 0) {
    Write-Host ""
    Write-Host "=== 失败用例 ===" -ForegroundColor Red
    foreach ($case in $failedCases) {
        Write-Host ("FAIL  {0}" -f $case.fullname) -ForegroundColor Red
        $messageNode = $case.SelectSingleNode("failure/message")
        if ($messageNode -ne $null) {
            ($messageNode.InnerText -split "`n" | Select-Object -First 6) | ForEach-Object { Write-Host ("      {0}" -f $_.TrimEnd()) }
        }
    }
}

if ($failed -eq 0 -and $exitCode -eq 0) {
    Write-Host "CLIENT TESTS PASSED" -ForegroundColor Green
    exit 0
}

Write-Host ("CLIENT TESTS FAILED (unity exit {0})" -f $exitCode) -ForegroundColor Red
exit 1
