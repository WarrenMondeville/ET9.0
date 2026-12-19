<#
.SYNOPSIS
    启动 ET 服务端（单进程）。

.DESCRIPTION
    以仓库根目录为工作目录启动 Bin/ET.App.dll，等价于 Unity 菜单 ET/Loader/ServerTools 中的
    Start Server(Single Process)。NLog.config 与 Assets/Res/excel 配表都使用相对路径，
    因此必须保证工作目录是仓库根目录（脚本已自动 Set-Location）。

.PARAMETER SceneName
    场景名（SceneType），默认 StateSync。

.PARAMETER StartConfig
    启动配置目录名，默认 Localhost；可传 Localhost 或 StartConfig/Localhost。

.PARAMETER Process
    进程编号，默认 1（单进程）；多进程部署时由 StartProcessConfig 指定。

.PARAMETER Develop
    启动模式：0 正式，1 开发，2 压测。

.PARAMETER LogLevel
    日志级别，默认 0。

.PARAMETER Console
    1 打开控制台交互（如输入 CreateRobot --Num=10），0 关闭，默认 1。

.PARAMETER Watcher
    以 Watcher 场景启动（用于拉起其它进程）。

.PARAMETER Build
    启动前先执行 dotnet build 编译服务端。

.PARAMETER Configuration
    dotnet build 使用的配置，默认 Debug。

.PARAMETER WithMongo
    同时尝试启动本机 MongoDB 服务（需要管理员权限）。

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File Scripts\StartServer.ps1

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File Scripts\StartServer.ps1 -Build

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File Scripts\StartServer.ps1 -StartConfig Release -Process 2 -Console 0
#>
param(
    [string]$SceneName = "StateSync",
    [string]$StartConfig = "Localhost",
    [int]$Process = 1,
    [ValidateRange(0, 2)]
    [int]$Develop = 0,
    [int]$LogLevel = 0,
    [ValidateRange(0, 1)]
    [int]$Console = 1,
    [switch]$Watcher,
    [switch]$Build,
    [string]$Configuration = "Debug",
    [switch]$WithMongo
)

$ErrorActionPreference = "Stop"

# NLog.config / Assets/Res/excel 均为相对路径，必须从仓库根目录启动
$repoRoot = Split-Path -Parent $PSScriptRoot
Set-Location $repoRoot

if ($Watcher) {
    $SceneName = "Watcher"
}

if ($WithMongo) {
    $mongoService = Get-Service -Name "MongoDB" -ErrorAction SilentlyContinue
    if ($mongoService) {
        if ($mongoService.Status -ne "Running") {
            Write-Host "Starting MongoDB service..."
            try {
                Start-Service -Name "MongoDB"
            } catch {
                Write-Warning "Failed to start MongoDB service: $($_.Exception.Message)"
            }
        } else {
            Write-Host "MongoDB service is already running."
        }
    } else {
        Write-Warning "MongoDB service not found, skip starting MongoDB."
    }
}

$appProject = Join-Path $repoRoot "Source\Server\App\ET.App.csproj"
$appDll = Join-Path $repoRoot "Bin\ET.App.dll"

if ($Build) {
    Write-Host "Building server ($Configuration): $appProject"
    & dotnet build $appProject -c $Configuration -nologo
    if ($LASTEXITCODE -ne 0) {
        throw "server build failed (exit code $LASTEXITCODE)"
    }
}

if (-not (Test-Path -LiteralPath $appDll)) {
    throw "not found: $appDll . Please run 'dotnet build Source\Server\App\ET.App.csproj' first, or run this script with -Build."
}

if ($StartConfig -notmatch '^StartConfig[\\/]') {
    $StartConfig = "StartConfig/$StartConfig"
}

$startConfigDir = Join-Path $repoRoot ("Assets\Res\excel\Config\Bytes\s\" + ($StartConfig -replace '/', '\'))
if (-not (Test-Path -LiteralPath $startConfigDir -PathType Container)) {
    $available = (Get-ChildItem -LiteralPath (Join-Path $repoRoot "Assets\Res\excel\Config\Bytes\s\StartConfig") -Directory | Select-Object -ExpandProperty Name) -join ", "
    throw "StartConfig not found: $startConfigDir . Available: $available"
}

$arguments = @(
    $appDll
    "--SceneName=$SceneName"
    "--StartConfig=$StartConfig"
    "--Process=$Process"
    "--Develop=$Develop"
    "--LogLevel=$LogLevel"
    "--Console=$Console"
)

Write-Host "repo root : $repoRoot"
Write-Host "server    : dotnet $($arguments -join ' ')"
Write-Host "logs      : $repoRoot\Logs"
Write-Host ""

& dotnet @arguments
exit $LASTEXITCODE
