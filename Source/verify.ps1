param(
    [ValidateSet("All", "Server", "Tools", "Tests", "ClientModel", "GodotBuild", "Encoding")]
    [string]$Scope = "All",
    [string]$GodotHome = "D:/AI/Godot4.8",
    [switch]$SkipBuild
)

# ET9.0 verify script: server/tools tests, Godot client model tests, Godot build and text hygiene.
$ErrorActionPreference = "Stop"
$sourceRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $sourceRoot
Set-Location $repoRoot
$env:DOTNET_CLI_UI_LANGUAGE = "en"
$script:failed = $false

function Step([string]$name) { Write-Host ""; Write-Host "=== $name ===" -ForegroundColor Cyan }
function Fail([string]$msg) { Write-Host "FAIL: $msg" -ForegroundColor Red; $script:failed = $true }
function Ok([string]$msg) { Write-Host "OK: $msg" -ForegroundColor Green }

function Invoke-Build([string]$project) {
    Step "build $project"
    $output = & dotnet build $project -v m -nologo 2>&1 | Out-String
    if ($LASTEXITCODE -ne 0) {
        Write-Host $output
        Fail "dotnet build $project (exit $LASTEXITCODE)"
        return
    }
    Ok "dotnet build $project"
}

function Invoke-DotnetTest([string]$project, [string]$workingDir) {
    Step "dotnet test $project"
    Push-Location $workingDir
    try {
        $output = & dotnet test (Join-Path $workingDir $project) -v q -nologo 2>&1 | Out-String
        if ($LASTEXITCODE -ne 0) {
            Write-Host $output
            Fail "dotnet test $project (exit $LASTEXITCODE)"
            return
        }
        Ok "dotnet test $project"
        $output -split "`n" | Where-Object { $_ -match "Passed|Failed|通过|失败" } | ForEach-Object { Write-Host "  $($_.Trim())" }
    }
    finally {
        Pop-Location
    }
}

function Test-Encoding {
    Step "encoding / line endings"
    $skipPrefix = @("Logs/", "Bin/", "Godot/.godot/", "Godot/Build/", "Source/ThirdParty/Unity.Mathematics/",
        "Source/Share/recast/", "Source/Client/memorypack/Runtime/MemoryPack.Core/",
        "Source/Client/memorypack/Runtime/MemoryPack.Generator/", "Source/Tools/")
    $files = git ls-files "*.cs" "*.md" "*.csproj" "*.props" "*.json" "*.ps1" "*.py" "*.tscn" "*.godot" "*.cfg"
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
        if ($isPs1 -and -not $hasBom) { $badBom += "missing BOM(ps1): $f" }
        if ((-not $isPs1) -and $hasBom) { $badBom += "unexpected BOM: $f" }
        $text = [Text.Encoding]::UTF8.GetString($bytes)
        $crlf = ([regex]::Matches($text, "`r`n")).Count
        $lfOnly = ([regex]::Matches($text, "(?<!`r)`n")).Count
        if ($crlf -gt 0 -and $lfOnly -gt 0) { $badEol += "mixed EOL: $f (crlf=$crlf lf=$lfOnly)" }
    }
    Write-Host "checked files: $checked"
    if ($badBom.Count -eq 0) { Ok "BOM rules ok" } else { $badBom | Select-Object -First 30 | ForEach-Object { Fail $_ }; Fail "BOM issues: $($badBom.Count)" }
    if ($badEol.Count -eq 0) { Ok "no mixed line endings" } else { $badEol | Select-Object -First 30 | ForEach-Object { Fail $_ }; Fail "EOL issues: $($badEol.Count)" }
}

Step "ET9.0 verify (scope=$Scope)"
Write-Host "repo: $repoRoot"
& dotnet --version

if (-not $SkipBuild) {
    if ($Scope -in @("All", "Server")) { Invoke-Build "Source/Server/App/ET.App.csproj" }
    if ($Scope -in @("All", "Tools")) {
        Invoke-Build "Source/Tools/excel/ET.ExcelExporter.csproj"
        Invoke-Build "Source/Tools/proto/ET.Proto2CS.csproj"
    }
    if ($Scope -in @("All", "Tests")) { Invoke-DotnetTest "Source/Tests/ET.Tests.csproj" $repoRoot }
    if ($Scope -in @("All", "ClientModel")) {
        & (Join-Path $PSScriptRoot "sync-godot-assets.ps1") -RepoRoot $repoRoot
        Invoke-DotnetTest "Tests/ET.ClientModel.Tests/ET.ClientModel.Tests.csproj" (Join-Path $repoRoot "Godot")
    }
    if ($Scope -in @("All", "GodotBuild")) {
        & (Join-Path $PSScriptRoot "build-godot.ps1") -GodotHome $GodotHome
        if ($LASTEXITCODE -ne 0) { Fail "build-godot.ps1" } else { Ok "build-godot.ps1" }
    }
}

if ($Scope -in @("All", "Encoding")) { Test-Encoding }

Step "result"
if ($script:failed) { Write-Host "VERIFY FAILED" -ForegroundColor Red; exit 1 }
Write-Host "VERIFY PASSED" -ForegroundColor Green
