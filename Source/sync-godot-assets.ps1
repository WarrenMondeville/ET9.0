<#
.SYNOPSIS
    把 Excel 生成的客户端配表字节同步到 Godot 工程目录。

.DESCRIPTION
    配表源产物仍在 Assets/Res/excel/Config/Bytes/c（由现有工具生成），
    Godot 运行时只读 res://Assets/Config/Bytes/c，因此构建/运行前执行本脚本同步副本。
    同步目录不入库（见 .gitignore）。
#>
param(
    [string]$RepoRoot = ""
)

$ErrorActionPreference = "Stop"
if ([string]::IsNullOrWhiteSpace($RepoRoot)) {
    $RepoRoot = Split-Path -Parent $PSScriptRoot
}

$source = Join-Path $RepoRoot "Assets\Res\excel\Config\Bytes\c"
$target = Join-Path $RepoRoot "Godot\Assets\Config\Bytes\c"
if (-not (Test-Path -LiteralPath $source)) {
    throw "generated client config directory not found: $source"
}

New-Item -ItemType Directory -Force -Path $target | Out-Null
Copy-Item -Path (Join-Path $source "*.bytes") -Destination $target -Force
$count = (Get-ChildItem -LiteralPath $target -Filter "*.bytes").Count
Write-Host "synced $count config files -> $target"
