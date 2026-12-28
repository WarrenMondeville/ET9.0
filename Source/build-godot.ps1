<#
.SYNOPSIS
    构建 Godot 4.8 客户端 C# 程序集。

.DESCRIPTION
    Godot 4.8 的 C# 程序集目标框架是 net10.0，根 global.json 与 Godot/global.json 均固定 10.0.x；
    因此所有构建命令都在 Godot/ 目录下执行，以命中 Godot/global.json（10.0.x）。
#>
param(
    [string]$GodotHome = "D:\AI\Godot4.8",
    [switch]$Restore,
    [switch]$SkipBuild
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$godotDir = Join-Path $repoRoot "Godot"
$project = Join-Path $godotDir "LemonGodot.csproj"

& (Join-Path $PSScriptRoot "sync-godot-assets.ps1") -RepoRoot $repoRoot

Push-Location $godotDir
try {
    if ($Restore) {
        $nupkgDir = Join-Path $GodotHome "GodotSharp\Tools\nupkgs"
        if (-not (Test-Path -LiteralPath $nupkgDir)) {
            throw "Godot local nupkg directory not found: $nupkgDir"
        }
        & dotnet restore $project --source $nupkgDir
        if ($LASTEXITCODE -ne 0) {
            throw "dotnet restore failed (exit code $LASTEXITCODE)"
        }
    }

    if (-not $SkipBuild) {
        & dotnet build $project -v m
        if ($LASTEXITCODE -ne 0) {
            throw "dotnet build failed (exit code $LASTEXITCODE)"
        }
    }
}
finally {
    Pop-Location
}

Write-Host "Godot client build finished."
