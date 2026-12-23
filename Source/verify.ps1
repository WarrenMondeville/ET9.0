param(
    [ValidateSet("All", "Client", "Server", "Tools", "Tests", "Encoding")]
    [string]$Scope = "All",
    [string]$UnityManagedDir = "",
    [switch]$SkipBuild
)

# ET9.0 一键自检脚本：编译 + 部署 + 编码卫生检查。
# 用法：
#   powershell -ExecutionPolicy Bypass -File Source\verify.ps1                 # 全量
#   powershell -ExecutionPolicy Bypass -File Source\verify.ps1 -Scope Server   # 只编服务端
#   powershell -ExecutionPolicy Bypass -File Source\verify.ps1 -Scope Encoding # 只查编码/行尾
$ErrorActionPreference = "Stop"
$sourceRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $sourceRoot
Set-Location $repoRoot
$env:DOTNET_CLI_UI_LANGUAGE = "en"

$script:failed = $false

function Step([string]$name) { Write-Host ""; Write-Host "=== $name ===" -ForegroundColor Cyan }
function Fail([string]$msg) { Write-Host "FAIL: $msg" -ForegroundColor Red; $script:failed = $true }
function Ok([string]$msg) { Write-Host "OK: $msg" -ForegroundColor Green }

function Invoke-Build([string]$project, [string[]]$extraArgs) {
    Step "build $project"
    $buildArgs = @("build", $project, "-v", "m", "-nologo") + $extraArgs
    $output = & dotnet @buildArgs 2>&1 | Out-String
    if ($LASTEXITCODE -ne 0) {
        Write-Host $output
        Fail "dotnet build $project (exit $LASTEXITCODE)"
        return
    }
    Ok "dotnet build $project"
    $output -split "`n" | Where-Object { $_ -match "-> " } | ForEach-Object { Write-Host "  $($_.Trim())" }
}

function Resolve-UnityManagedDir() {
    if ($UnityManagedDir -ne "") { return $UnityManagedDir }
    if ($env:UNITY_MANAGED_DIR) { return $env:UNITY_MANAGED_DIR }
    $versionFile = Join-Path $repoRoot "ProjectSettings/ProjectVersion.txt"
    if (-not (Test-Path $versionFile)) { return "" }
    $version = ((Select-String -Path $versionFile -Pattern "m_EditorVersion: (.+)").Matches[0].Groups[1].Value).Trim()
    $candidates = @(
        (Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Data/Managed/UnityEngine"),
        (Join-Path ${env:ProgramFiles(x86)} "Unity/Hub/Editor/$version/Editor/Data/Managed/UnityEngine"),
        "D:\Program Files\Unity\Hub\Editor\$version\Editor\Data\Managed\UnityEngine",
        "E:\Program Files\Unity\Hub\Editor\$version\Editor\Data\Managed\UnityEngine"
    )
    foreach ($c in $candidates) { if ($c -and (Test-Path $c)) { return $c } }
    return ""
}

function Test-Encoding {
    Step "encoding / line endings"
    # .ps1 需要 BOM（Windows PowerShell 5.1），其余文本要求 UTF-8 无 BOM、换行风格统一
    $skipPrefix = @("Library/", "Temp/", "Logs/", "Bin/", "obj/", "Bundles/", "Release/", "Assets/Plugins/", "Source/Share/recast/", "Source/Client/memorypack/", "Assets/3rd/", "Assets/Plugs/")
    $files = git ls-files "*.cs" "*.md" "*.csproj" "*.props" "*.asmdef" "*.json" "*.ps1"
    $badBom = @()
    $badEol = @()
    $checked = 0
    foreach ($f in $files) {
        if (-not (Test-Path $f)) { continue }
        if ($skipPrefix | Where-Object { $f.StartsWith($_) }) { continue }
        $checked++
        $bytes = [IO.File]::ReadAllBytes($f)
        $hasBom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
        $isPs1 = $f.EndsWith(".ps1")
        if ($isPs1 -and -not $hasBom) { $badBom += "缺少 BOM(ps1): $f" }
        if ((-not $isPs1) -and $hasBom) { $badBom += "多余 BOM: $f" }
        $text = [Text.Encoding]::UTF8.GetString($bytes)
        $crlf = ([regex]::Matches($text, "`r`n")).Count
        $lfOnly = ([regex]::Matches($text, "(?<!`r)`n")).Count
        if ($crlf -gt 0 -and $lfOnly -gt 0) { $badEol += "混合换行: $f (crlf=$crlf lf=$lfOnly)" }
    }

    Write-Host "检查文件数: $checked"
    if ($badBom.Count -eq 0) { Ok "BOM 约定符合（.ps1 有 BOM，其余无 BOM）" } else { $badBom | Select-Object -First 30 | ForEach-Object { Fail $_ }; Fail "BOM 不合规 $($badBom.Count) 个文件" }
    if ($badEol.Count -eq 0) { Ok "无混合换行文件" } else { $badEol | Select-Object -First 30 | ForEach-Object { Fail $_ }; Fail "混合换行 $($badEol.Count) 个文件" }
}

Step "ET9.0 verify (scope=$Scope)"
Write-Host "repo: $repoRoot"
& dotnet --version

if (-not $SkipBuild) {
    if ($Scope -in @("All", "Server")) {
        Invoke-Build "Source/Server/App/ET.App.csproj" @()
    }
    if ($Scope -in @("All", "Tools")) {
        Invoke-Build "Source/Tools/excel/ET.ExcelExporter.csproj" @()
        Invoke-Build "Source/Tools/proto/ET.Proto2CS.csproj" @()
    }
    if ($Scope -in @("All", "Tests")) {
        Step "dotnet test Source/Tests/ET.Tests.csproj"
        $testOutput = & dotnet test "Source/Tests/ET.Tests.csproj" -v q -nologo 2>&1 | Out-String
        if ($LASTEXITCODE -ne 0) {
            Write-Host $testOutput
            Fail "dotnet test (exit $LASTEXITCODE)"
        }
        else {
            Ok "dotnet test"
            $testOutput -split "`n" | Where-Object { $_ -match "通过|Passed|失败|Failed" } | ForEach-Object { Write-Host "  $($_.Trim())" }
        }
    }
    if ($Scope -in @("All", "Client")) {
        $managed = Resolve-UnityManagedDir
        if ($managed -eq "") {
            Fail "找不到 Unity Managed 目录，请传 -UnityManagedDir，或设置环境变量 UNITY_MANAGED_DIR"
        }
        else {
            Write-Host "UnityManagedDir: $managed"
            & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $sourceRoot "build-client.ps1") -UnityManagedDir $managed
            if ($LASTEXITCODE -ne 0) { Fail "build-client.ps1 (exit $LASTEXITCODE)" } else { Ok "build-client.ps1" }
        }
    }
}

if ($Scope -in @("All", "Encoding")) {
    Test-Encoding
}

Step "result"
if ($script:failed) { Write-Host "VERIFY FAILED" -ForegroundColor Red; exit 1 }
Write-Host "VERIFY PASSED" -ForegroundColor Green
