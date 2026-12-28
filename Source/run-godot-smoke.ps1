<#
.SYNOPSIS
    启动 Godot 4.8 headless 冒烟测试（需要本地 Lemon 服务端已在默认端口运行）。

.PARAMETER Mode
    ui = 完整界面流程（登录→选服→创建角色→进入地图→主界面→各功能窗口并校验单位视图同步）。
    login = 只走协议/登录链路，不依赖 UI。

.PARAMETER Account
    默认为 ui/login 加时间戳，避免复用已被上次异常测试占用的账号。
#>
param(
    [string]$GodotHome = "D:\AI\Godot4.8",
    [ValidateSet("ui", "login")]
    [string]$Mode = "ui",
    [string]$Account = "",
    [string]$Password = "123456"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$godotDir = Join-Path $repoRoot "Godot"
$godotExe = Join-Path $GodotHome "Godot_v4.8-stable_mono_win64_console.exe"
if (-not (Test-Path -LiteralPath $godotExe)) {
    throw "Godot console executable not found: $godotExe"
}
if ([string]::IsNullOrWhiteSpace($Account)) {
    $prefix = if ($Mode -eq "ui") { "ui" } else { "login" }
    $Account = $prefix + [DateTimeOffset]::UtcNow.ToUnixTimeSeconds()
}

& (Join-Path $PSScriptRoot "sync-godot-assets.ps1") -RepoRoot $repoRoot

& $godotExe --headless --path $godotDir -- --Smoke=$Mode --Account=$Account --Password=$Password
if ($LASTEXITCODE -ne 0) {
    throw "Godot smoke test failed with exit code $LASTEXITCODE"
}
