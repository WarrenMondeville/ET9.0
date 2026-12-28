<#
.SYNOPSIS
    运行 Godot 侧客户端模型单元测试（不启动 Godot 引擎/服务端）。

.DESCRIPTION
    把客户端 Model/协议/配表用例集中到
    Godot/Tests/Lemon.ClientModel.Tests（net10.0 + NUnit）。测试前先同步客户端配表字节到
    Godot/Assets/Config/Bytes/c，再由测试工程复制到输出目录 TestData 下运行。
#>
param(
    [switch]$SkipSync
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
if (-not $SkipSync) {
    & (Join-Path $PSScriptRoot "sync-godot-assets.ps1") -RepoRoot $repoRoot
}

Push-Location (Join-Path $repoRoot "Godot")
try {
    & dotnet test "Tests\Lemon.ClientModel.Tests\Lemon.ClientModel.Tests.csproj" --nologo
    if ($LASTEXITCODE -ne 0) {
        throw "Godot client model tests failed (exit code $LASTEXITCODE)"
    }
}
finally {
    Pop-Location
}
