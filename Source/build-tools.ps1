param(
    [ValidateSet("excel", "proto", "all")]
    [string]$Tool = "all"
)

# 构建 Source/Tools 下的外部 dotnet 工具（ExcelExporter / Proto2CS）。
# 产物输出到 Source/Tools/<tool>/Exe/，该目录不入库；Unity 菜单 ET/Excel/ExcelExporter、
# ET/Proto/Proto2CS 在产物缺失时会自动调用同样的 dotnet build。
$ErrorActionPreference = "Stop"
$sourceRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $sourceRoot
Set-Location $repoRoot

$env:DOTNET_CLI_UI_LANGUAGE = "en"

$projects = @()
switch ($Tool) {
    "excel" { $projects = @("Source/Tools/excel/ET.ExcelExporter.csproj") }
    "proto" { $projects = @("Source/Tools/proto/ET.Proto2CS.csproj") }
    default { $projects = @("Source/Tools/excel/ET.ExcelExporter.csproj", "Source/Tools/proto/ET.Proto2CS.csproj") }
}

foreach ($project in $projects) {
    Write-Host "Building $project"
    & dotnet build $project -v m -nologo
    if ($LASTEXITCODE -ne 0) { throw "tool build failed: $project" }
}

Write-Host "Tools built (output: Source/Tools/<tool>/Exe, git-ignored)"
