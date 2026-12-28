<#
.SYNOPSIS
    导出 Godot Windows 客户端（缺少 4.8 导出模板时退化为导出 PCK）。

.DESCRIPTION
    1. 同步配表字节并构建 LemonGodot.csproj；
    2. 本机已安装匹配的 4.8 .NET 导出模板时，导出可执行文件到 Godot/Build/LemonGodot.exe；
    3. 否则导出资源包 Godot/Build/LemonGodot.pck 并提示缺少模板（PCK 不含 C# 程序集，不能替代 exe 验收）。
    注意：本机 4.8 的 headless 编辑器在资源导入/导出路径上会崩溃，因此这里使用带窗口的编辑器进程执行导出。
#>
param(
    [string]$GodotHome = "D:\AI\Godot4.8",
    [string]$Preset = "Windows Desktop",
    [switch]$SkipBuild
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$godotDir = Join-Path $repoRoot "Godot"
$godotExe = Join-Path $GodotHome "Godot_v4.8-stable_mono_win64_console.exe"
if (-not (Test-Path -LiteralPath $godotExe)) {
    throw "Godot console executable not found: $godotExe"
}

if (-not $SkipBuild) {
    & (Join-Path $PSScriptRoot "build-godot.ps1") -GodotHome $GodotHome
    if ($LASTEXITCODE -ne 0) {
        throw "build-godot.ps1 failed"
    }
}

$buildDir = Join-Path $godotDir "Build"
New-Item -ItemType Directory -Force -Path $buildDir | Out-Null
$templateRoot = Join-Path $env:APPDATA "Godot\export_templates"
$templateDir = Join-Path $templateRoot "4.8.stable.mono"
if (-not (Test-Path -LiteralPath $templateDir)) {
    $templateDir = Join-Path $templateRoot "4.8.stable"
}
$hasTemplates = (Test-Path -LiteralPath (Join-Path $templateDir "windows_release_x86_64.exe")) `
    -and (Test-Path -LiteralPath (Join-Path $templateDir "windows_debug_x86_64.exe"))

if ($hasTemplates) {
    $exePath = Join-Path $buildDir "LemonGodot.exe"
    Write-Host "exporting Windows executable -> $exePath"
    & $godotExe --path $godotDir --export-release $Preset $exePath | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw "Godot export-release failed (exit code $LASTEXITCODE)"
    }
    if (-not (Test-Path -LiteralPath $exePath)) {
        throw "export did not produce $exePath"
    }
    Write-Host "exported: $exePath"
    exit 0
}

Write-Warning "Godot 4.8 .NET export templates not found in $templateDir; cannot build Windows exe."
$pckPath = Join-Path $buildDir "LemonGodot.pck"
& $godotExe --path $godotDir --export-pack $Preset $pckPath | Out-Null
if ($LASTEXITCODE -ne 0) {
    throw "Godot export-pack failed (exit code $LASTEXITCODE)"
}
if (-not (Test-Path -LiteralPath $pckPath)) {
    throw "export-pack did not produce $pckPath"
}
Write-Host "exported resource pack: $pckPath (C# assemblies are not embedded in this PCK)."
