param(
    # 留空则按 ProjectSettings/ProjectVersion.txt + Unity Hub 常见安装位置自动探测
    [string]$UnityManagedDir = "",
    [ValidateSet("Editor", "Player")]
    [string]$CodeVariant = "Player",
    [switch]$SkipBuild,
    # Build Player variant only and deploy hot-update bytes (used by Compile _F6 in Play Mode).
    [switch]$HotfixOnly
)

$ErrorActionPreference = "Stop"
$sourceRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $sourceRoot
$clientDir = Join-Path $sourceRoot "Client"
$pluginRoot = Join-Path $repoRoot "Assets\Plugins\ET"
$editorDir = Join-Path $pluginRoot "Editor"
$runtimeDir = Join-Path $pluginRoot "Runtime"
$codeDir = Join-Path $repoRoot "Assets\Res\Code"
$env:DOTNET_CLI_UI_LANGUAGE = "en"

function Resolve-UnityManagedDir {
    param([string]$Explicit)
    if ($Explicit -ne "") { return $Explicit }
    if ($env:UNITY_MANAGED_DIR) { return $env:UNITY_MANAGED_DIR }
    $versionFile = Join-Path $repoRoot "ProjectSettings\ProjectVersion.txt"
    if (-not (Test-Path $versionFile)) { return "" }
    $version = ((Select-String -Path $versionFile -Pattern "m_EditorVersion: (.+)").Matches[0].Groups[1].Value).Trim()
    $candidates = @(
        (Join-Path $env:ProgramFiles "Unity\Hub\Editor\$version\Editor\Data\Managed\UnityEngine"),
        (Join-Path ${env:ProgramFiles(x86)} "Unity\Hub\Editor\$version\Editor\Data\Managed\UnityEngine"),
        "D:\Program Files\Unity\Hub\Editor\$version\Editor\Data\Managed\UnityEngine",
        "E:\Program Files\Unity\Hub\Editor\$version\Editor\Data\Managed\UnityEngine"
    )
    foreach ($c in $candidates) { if ($c -and (Test-Path $c)) { return $c } }
    return ""
}

$UnityManagedDir = Resolve-UnityManagedDir $UnityManagedDir
if ($UnityManagedDir -eq "") {
    throw "找不到 Unity Managed 目录：请用 -UnityManagedDir 显式指定，或设置环境变量 UNITY_MANAGED_DIR（例：D:\Program Files\Unity\Hub\Editor\2022.3.62f3c1\Editor\Data\Managed\UnityEngine）"
}
Write-Host "UnityManagedDir: $UnityManagedDir"

$hotfixNames = @("ET.Model", "ET.View")
$obsoleteNames = @("ET.Hotfix", "ET.ModelView", "ET.HotfixView")
$aotNames = @("ET.Core", "ET.MemoryPack", "ET.Recast")
$unityAssemblyNames = @("ET.Loader", "ET.ReferenceCollector")

New-Item -ItemType Directory -Path $codeDir -Force | Out-Null
if (-not $HotfixOnly) {
    New-Item -ItemType Directory -Path $editorDir, $runtimeDir -Force | Out-Null
    # Remove deployed assemblies from the old four-assembly layout so Unity does not load stale plugins.
    foreach ($name in $obsoleteNames) {
        foreach ($file in @("$name.dll", "$name.pdb", "$name.dll.meta", "$name.pdb.meta")) {
            $path = Join-Path $editorDir $file
            if (Test-Path $path) { Remove-Item $path -Force }
        }
    }
    # ET.Loader / ET.ReferenceCollector are now Unity asmdef assemblies; drop stale deployed DLLs.
    foreach ($name in $unityAssemblyNames) {
        foreach ($dir in @($editorDir, $runtimeDir)) {
            foreach ($file in @("$name.dll", "$name.pdb", "$name.dll.meta", "$name.pdb.meta")) {
                $path = Join-Path $dir $file
                if (Test-Path $path) { Remove-Item $path -Force }
            }
        }
    }
}

# Remove hot-update bytes from the old four-assembly layout so YooAsset bundles do not contain stale code.
foreach ($name in $obsoleteNames) {
    foreach ($file in @("$name.dll.bytes", "$name.pdb.bytes", "$name.dll.bytes.meta", "$name.pdb.bytes.meta")) {
        $path = Join-Path $codeDir $file
        if (Test-Path $path) { Remove-Item $path -Force }
    }
}

function New-PlayerPluginMeta([string]$dllPath) {
    $metaPath = "$dllPath.meta"
    if (Test-Path $metaPath) { return }
    $guid = ([guid]::NewGuid().ToString("N"))
    $meta = @"
fileFormatVersion: 2
guid: $guid
PluginImporter:
  externalObjects: {}
  serializedVersion: 2
  iconMap: {}
  executionOrder: {}
  defineConstraints: []
  isPreloaded: 0
  isOverridable: 1
  isExplicitlyReferenced: 0
  validateReferences: 1
  platformData:
  - first:
      '': Any
    second:
      enabled: 0
      settings:
        Exclude Android: 0
        Exclude Editor: 1
        Exclude Linux: 0
        Exclude Linux64: 0
        Exclude LinuxUniversal: 0
        Exclude OSXUniversal: 0
        Exclude WebGL: 0
        Exclude Win: 0
        Exclude Win64: 0
        Exclude WindowsStoreApps: 0
        Exclude iOS: 0
        Exclude tvOS: 0
  - first:
      Any: 
    second:
      enabled: 1
      settings: {}
  - first:
      Editor: Editor
    second:
      enabled: 0
      settings:
        CPU: AnyCPU
        DefaultValueInitialized: true
        OS: AnyOS
  - first:
      Standalone: Linux
    second:
      enabled: 1
      settings:
        CPU: x86
  - first:
      Standalone: Linux64
    second:
      enabled: 1
      settings:
        CPU: AnyCPU
  - first:
      Standalone: OSXUniversal
    second:
      enabled: 1
      settings:
        CPU: AnyCPU
  - first:
      Standalone: Win
    second:
      enabled: 1
      settings:
        CPU: AnyCPU
  - first:
      Standalone: Win64
    second:
      enabled: 1
      settings:
        CPU: AnyCPU
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"@
    [IO.File]::WriteAllText($metaPath, $meta, (New-Object System.Text.UTF8Encoding($false)))
}

$editorOut = Join-Path $clientDir "bin\Editor"
$playerOut = Join-Path $clientDir "bin\Player"

function Deploy-AotAssemblies {
    # AOT assemblies for Unity Editor (project/MonoBehaviours, Editor API branches).
    foreach ($name in $aotNames) {
        $dll = Join-Path $editorOut "$name.dll"
        $pdb = Join-Path $editorOut "$name.pdb"
        if (-not (Test-Path $dll)) { throw "Missing Editor build output: $dll" }
        Copy-Item $dll $editorDir -Force
        if (Test-Path $pdb) { Copy-Item $pdb $editorDir -Force }
    }

    # AOT assemblies for player builds (hot-update assemblies are supplied as bytes at runtime).
    foreach ($name in $aotNames) {
        $dll = Join-Path $playerOut "$name.dll"
        $pdb = Join-Path $playerOut "$name.pdb"
        if (-not (Test-Path $dll)) { throw "Missing Player build output: $dll" }
        Copy-Item $dll $runtimeDir -Force
        if (Test-Path $pdb) { Copy-Item $pdb $runtimeDir -Force }
        New-PlayerPluginMeta (Join-Path $runtimeDir "$name.dll")
    }
}

$loaderDll = Join-Path $repoRoot "Library\ScriptAssemblies\ET.Loader.dll"
if (-not $SkipBuild -and -not $HotfixOnly -and -not (Test-Path $loaderDll)) {
    # Fresh clone / freshly rebuilt Library: Unity's ET.Loader asmdef needs ET.Core etc. present first,
    # while ET.Model/ET.View need Library\ScriptAssemblies\ET.Loader.dll to compile.
    Write-Host "ET.Loader.dll missing, bootstrapping AOT assemblies for Unity asmdef compilation..." -ForegroundColor Yellow
    foreach ($variant in @("Player", "Editor")) {
        & dotnet build (Join-Path $clientDir "ET.Core.csproj") -v m -nologo "-p:Variant=$variant" "-p:UnityManagedDir=$UnityManagedDir"
        if ($LASTEXITCODE -ne 0) { throw "AOT bootstrap build failed: $variant" }
    }
    Deploy-AotAssemblies
    throw "AOT assemblies deployed to Assets\Plugins\ET. 请切回 Unity 等待编译完成（生成 Library\ScriptAssemblies\ET.Loader.dll）后，重新运行 build-client.ps1。"
}

if (-not $SkipBuild) {
    $variants = @("Player", "Editor")
    if ($HotfixOnly) {
        $variants = @("Player")
    }
    foreach ($variant in $variants) {
        & dotnet build (Join-Path $clientDir "ET.View.csproj") -v m -nologo "-p:Variant=$variant" "-p:UnityManagedDir=$UnityManagedDir"
        if ($LASTEXITCODE -ne 0) { throw "Client build failed: $variant" }
    }
}

if (-not $HotfixOnly) {
    Deploy-AotAssemblies

    # Hot-update assemblies for Unity Editor (project/MonoBehaviours, Editor API branches).
    foreach ($name in $hotfixNames) {
        $dll = Join-Path $editorOut "$name.dll"
        $pdb = Join-Path $editorOut "$name.pdb"
        if (-not (Test-Path $dll)) { throw "Missing Editor build output: $dll" }
        Copy-Item $dll $editorDir -Force
        if (Test-Path $pdb) { Copy-Item $pdb $editorDir -Force }
    }
}

# Hot-update bytes loaded by CodeLoader in player builds. In Editor Play the
# Editor plugins under Assets/Plugins/ET/Editor are used directly.
$codeOut = Join-Path $clientDir "bin\$CodeVariant"
foreach ($name in $hotfixNames) {
    Copy-Item (Join-Path $codeOut "$name.dll") (Join-Path $codeDir "$name.dll.bytes") -Force
    Copy-Item (Join-Path $codeOut "$name.pdb") (Join-Path $codeDir "$name.pdb.bytes") -Force
}

if ($HotfixOnly) {
    Write-Host "Hotfix DLLs deployed: $codeDir (variant: $CodeVariant)"
}
else {
    Write-Host "Client DLLs deployed: $editorDir (Editor), $runtimeDir (Player), $codeDir (hot-update bytes: $CodeVariant)"
}
