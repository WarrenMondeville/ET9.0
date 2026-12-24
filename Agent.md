# ET9.0 项目 Agent 指南

本文件面向在本仓库内工作的 AI Agent / 协作者，说明项目结构、开发约定、构建方式与注意事项。
开始改动前先读本文件；如果实际代码与本文件不一致，以仓库现状为准并顺手更新本文件。

## 1. 项目概览

- **类型**：基于 ET 9.0 框架的 Unity 双端（客户端 + 服务端）项目，带热更新。
- **Unity 版本**：`2022.3.62f3c1`（见 `ProjectSettings/ProjectVersion.txt`）。
- **服务端**：.NET 8（`net8.0`），入口工程 `Source/Server/App/ET.App.csproj`，构建产物输出到仓库根目录 `Bin/`。
- **核心技术**：
  - ET 的 Entity-Component-System（ECS）与 Actor / Fiber 模型；
  - HybridCLR 热更新 + YooAsset 资源管理；
  - MemoryPack 序列化、Protobuf 协议；
  - UGUI（`com.unity.ugui 2.0.0`）、URP 17.0.3。
- **语言**：客户端 C# 11（`Directory.Build.props`），服务端工程 C# 12。
- **重要约定**：`Directory.Build.props` 中 `TreatWarningsAsErrors=true`，出现编译警告即视为失败。
- **SDK 固定**：根 `global.json` 把 SDK 固定为 **8.0.x（`rollForward: latestFeature`）**。不要改成 `latestMajor`：那会解析到 .NET 10 SDK，而 .NET 10 要求 MSBuild 18，VS 2022（MSBuild 17.x）会报 `MSB4236 找不到指定的 SDK "Microsoft.NET.Sdk"`。`dotnet` CLI 不受影响，所以这个坑只在用 VS 打开 `Source/ET.sln` 时暴露。

## 2. 目录结构

| 路径 | 说明 |
| --- | --- |
| `Source/Share/` | 前后端共享：ECS 核心（`core`）、模型、状态同步、寻路、网络、数学库、配置系统等 |
| `Source/Share/{truesync,lsentity,lockstep}`、`Source/{Client,Server}/lockstep` | 帧同步（LockStep）模块：TrueSync 定点数、LS 实体框架、房间/帧循环；客户端入口复用 StateSync 根场景（按 M 匹配），说明见 `Book/9.1帧同步移植说明.md` |
| `Source/Client/` | 客户端各模块（`game`、`login`、`statesync`、`yooassets`、`memorypack`、`excel`、`proto` 等）及对应 `.csproj`；YooAsset / HybridCLR 本身为 Unity 官方包（见 `Packages/manifest.json`） |
| `Source/Server/` | 服务端：`App`（入口）、`Model`（已合并原 Hotfix）、`Robot`（独立机器人/压测 `ET.Robot.csproj`，复用客户端 `login`/`statesync` 的 Model 源码），以及 `actorlocation`、`aoi`、`login`、`router`、`http`、`netinner`、`recast`、`statesync`、`startconfig`、`watcher` 等模块 |
| `Source/Tools/` | 工具与源码生成器：`excel`、`proto`、`core`、`loader`、`recast`、`mathematics`；工具产物在 `Source/Tools/<tool>/Exe`，**不入库** |
| `Source/Tests/` | 单元测试（net8.0 + xUnit）：`Infrastructure/` 是服务端 Model 的进程内测试宿主，其余按主题分文件；覆盖范围见 §4.5 |
| `Source/Cfg/` | 配置源文件：`Excel/`（xlsx 源表）、`Proto/`（.proto）、`Config/`（Recast 等） |
| `Assets/Editor/ET/` | Unity 编辑器扩展（ET 菜单、Excel/Proto/HybridCLR/YooAsset 等工具） |
| `Assets/Scripts/` | Unity 原生 asmdef 脚本程序集：`Loader/`（`ET.Loader`，启动/热更/资源加载）、`GameUI/`（`ET.GameUI`，对象池、LoopScrollRect、RedDog 红点视图）、`ReferenceCollector/`（`ET.ReferenceCollector`）、`Tests/`（`ET.Tests.Client.EditMode`，客户端 ET.Model/ET.View 的 Unity Test Framework 测试，见 §4.5） |
| `Assets/Plugins/ET/` | 由构建脚本部署的运行时/编辑器程序集（`Editor/`、`Runtime/`） |
| `Assets/Res/` | 运行期资源，按类型平铺：`UI/`（`Dlg/`、`Common/`、`Item/` 预制体）、`Atlas/`（图集）、`Unit/`（单位预制体与骨架）、`Scenes/`（`Init.unity` 及 `Map1/Map2`）、`excel/`（配置表）、`AotDlls/`、`Code/`。**其中 `AotDlls/` 与 `Code/` 是构建产物（不入库）**，其余均为 YooAsset 源资源（需入库） |
| `Assets/Resources/` | Unity 特殊目录（`Resources.Load`）：`GlobalConfig.asset`。注意与 `Assets/Res/` 是两个不同目录 |
| `Assets/Settings/` | 项目级 ScriptableObject 设置：`AssetBundleCollectorSetting.asset`（YooAsset 收集器）、URP 资产 |
| `Assets/Res/Scenes/Init.unity` | 启动场景 |
| `Assets/HybridCLR/` | HybridCLR 生成文件（`Generate/link.xml`、`Generate/AOTGenericReferences.cs`，不入库） |
| `Book/` | 项目文档（`1.1运行指南.md` 已按当前工程更新，`8.x` 已改写为模块/依赖/升级说明，其余为 ET 框架概念文档） |
| `Bin/` | 服务端构建输出（不入库） |
| `Source/Publish-linux-x64.ps1` | 旧的 Linux x64 发布脚本（尚未适配当前结构，使用前需调整/验证） |
| `Source/StartServer.ps1` | 服务端本地启服脚本（默认 StateSync 单进程，支持 `-Build` / `-StartConfig` / `-Process` / `-Console` 等） |
| `Source/build-client.ps1` | 客户端程序集构建与部署脚本 |
| `Source/build-tools.ps1` | 构建外部工具（`Source/Tools/{excel,proto}/Exe`）；Unity 菜单在产物缺失时也会自动构建 |
| `Source/verify.ps1` | 一键自检：编译 + 部署 + 编码/换行检查，任何一项失败返回非 0 |

注意：`Library/`、`Temp/`、`Logs/`、`obj/`、`Bin/`、`Bundles/`（根目录）、`Source/Tools/*/Exe`、根目录 `*.csproj` 等都是本地产物或生成物，不要手改或提交。

## 3. 代码组织与架构约定

### 3.1 Model / View 分层

模块按两类目录拆分（各模块下可见同名子目录）：

- `Model/`：数据、组件、配置与业务逻辑（原 Model + Hotfix 已合并，客户端与服务端共用此布局）；
- `View/`：需要引用 Unity / 视图层的模型数据与表现逻辑（原 ModelView + HotfixView 已合并，仅客户端）。

实体逻辑直接写在对应的实体类中（组件、Child 与普通 Entity 一致）：实体类声明为 `partial`，需要哪个生命周期就实现对应接口并写同名方法（`IAwake.Awake()`、`IUpdate.Update()`、`IDestroy.Destroy()` 等），`Entity`/`EntitySystem` 直接强转接口调用，**不再有适配器类、不再有 `EntitySystemSingleton` 注册表**。实体不再带任何框架标注（`[ComponentOf]` / `[ChildOf]` / `[EnableMethod]` / `[FriendOf]` / `[StaticField]` / `[UniqueId]` 等已全部移除）。仓库不再使用自有源码生成器与分析器，仅保留 MemoryPack 官方生成器。

### 3.2 程序集划分

- 客户端热更程序集为 `ET.Model` / `ET.View`，服务端热更程序集为合并后的 `ET.Model`；外部构建的 AOT 公共程序集为 `ET.Core` / `ET.MemoryPack` / `ET.Recast`；`ET.Loader` / `ET.GameUI` / `ET.ReferenceCollector` 为 `Assets/Scripts/` 下的 Unity asmdef 程序集（`ET.Loader` 只管启动与资源，`ET.GameUI` 管 UI 运行时组件）；共享代码在 `Source/Share/`。
- 客户端 `ET.View.csproj` 会构建 `Player` 与 `Editor` 两个变体，并由 `Source/build-client.ps1` 部署：
  - Editor Play：使用 `Assets/Plugins/ET/Editor/` 下的外部 DLL 与 Unity 编译的 `ET.Loader` / `ET.ReferenceCollector`；
  - Player：外部 AOT 程序集进 `Assets/Plugins/ET/Runtime/`，热更程序集以 `.dll.bytes` 进 `Assets/Res/Code/`；`ET.Loader` / `ET.GameUI` / `ET.ReferenceCollector` 随 Unity asmdef 编译进 Player。
- **改完 `Source/` 下客户端 C# 代码后必须重新构建并部署 DLL**（见第 4 节），否则 Unity 中运行的是旧程序集；改 `Assets/Scripts/` 下 asmdef 代码由 Unity 自动重新编译。
- **外部编译依赖 Unity 先编译一次**：`ET.Model` / `ET.View` 通过 `<Reference HintPath="Library\ScriptAssemblies\ET.Loader.dll">` 引用 asmdef 产物。改了 `Assets/Scripts/**` 或编辑器 asmdef 代码后，必须让 Unity 重新编译（切回 Unity 触发刷新 / `Assets > Refresh`）再跑 `dotnet build`，否则会拿着旧 DLL 报“未包含某某方法”。
- **新增 `.cs` 的落位规则（硬约束，搞错会静默不编译）**：`ET.Model` / `ET.View` 用的是白名单通配，不是全目录扫描。
  - 客户端：只有 `Source/Client/*/Model/**`（→ `ET.Model`）和 `Source/Client/*/View/**`（→ `ET.View`）会被收进去；放到 `Source/Client/game/Foo.cs` 之类的位置**不会进任何程序集**，也不报错。
  - 服务端：只有 `Source/Server/*/Model/**`（→ `ET.Model`）会被收进去；`Source/Server/App/`（`ET.App`）和 `Source/Server/loader/Loader/` 是另外两个独立工程，规则不同。
  - 共享代码放 `Source/Share/*/Model/**`，两端都会编进去。
  - 新增模块目录后，按下文 4.4 的自检确认新类型真的进了 DLL（`dotnet build` 不会提示"这个文件没被包含"）。

### 3.3 UI

- UI 框架（EUI）在 `Source/Client/game/View/Module/EUI/`：`UIComponent`、`UIEventComponent`、`UIBaseWindow`、`EUIHelper`、`IconHelper`、`UIPathComponent`、`WindowId` 等。
- 业务 UI 在 `Source/Client/game/View/Demo/UI/<界面名>/`（`DlgLogin`、`DlgMain`、`DlgBag` 等），对应的预制体在 `Assets/Res/UI/`（`Dlg/`、`Common/`、`Item/`）。
- UI 通过 `WindowID` 打开：`UIComponent.ShowWindowAsync(WindowID.WindowID_XXX)`；事件处理用 `[AUIEvent(WindowID.WindowID_XXX)]` 特性挂接。
- 运行期全局配置：`Assets/Resources/GlobalConfig.asset`（`Resources.Load("GlobalConfig")`；当前 `CodeMode: 1`、`SceneName: StateSync`、`Address: 127.0.0.1:10101`）。切换客户端/服务端一体模式或场景时检查该文件。

### 3.4 配置与协议

- xlsx 配置源表位于 `Source/Cfg/Excel/`（如 `statesync/UnitConfig.xlsx`、`ai/AIConfig.xlsx`）；生成产物：
  - C#：`Source/Client/excel/Model/`（`@c`/`@cs` 表）、`Source/Server/excel/Model/`（`@s` 表）、`obj/Generated/excel/Model/`（`@cs` 表的客户端服务端共用副本）；
  - 数据：`Assets/Res/excel/Config/{Bytes,Json}/{c,s,cs}/`。
- 协议源文件位于 `Source/Cfg/Proto/`（`.proto`）；生成产物在 `Source/Client/proto/Model/`、`Source/Server/proto/Model/`、`obj/Generated/proto/Model/`。
- **不要手改生成的 C# 配置/协议代码**：生成文件首行都带 `// <auto-generated>` 标记，目录里只放生成物。手写的配置扩展 partial 放在 `Source/Client/game/Model/Config/ConfigPartials.cs`（不在生成目录内，重新生成不会覆盖）。
- **同名文件在 Client / Server 各有一份**：生成器会把同一份内容分别写到 `Source/Client/{excel,proto}/Model/` 与 `Source/Server/{excel,proto}/Model/`（当前 15 个文件内容完全一致），因为两端各自编译成 `ET.Model`。所以 `rg` 搜到两个同名文件是正常的，**改生成代码一律改源表/`.proto` 再重新生成**，不要只改一边。
- **`Source/{Client,Server}/game/Model/Demo/` 下有 5 对同名但内容不同的文件**（`BagComponent`、`EquipmentsComponent`、`ItemHelper`、`RankInfo`、`RoleInfo`），是客户端/服务端各自的实现，不是重复代码。改之前先确认自己在哪一侧：客户端在 `Source/Client/`，服务端在 `Source/Server/`。
- 重新生成：Unity 菜单 `ET/Excel/ExcelExporter`、`ET/Proto/Proto2CS`（产物缺失时会先 `dotnet build` 对应工具），或命令行 `powershell -File Source/build-tools.ps1`。不要直接改生成后的 bytes/二进制。
- 编辑器工具菜单在 `Assets/Editor/ET/` 下按模块组织（`core`、`excel`、`proto`、`loader`、`referencecollector`）。

### 3.5 资源加载（强制异步，禁止同步加载资源）

- **禁止同步加载资源**：新增或修改代码不得调用 YooAsset 的同步接口，包括但不限于 `LoadAssetSync`、`LoadAllAssetsSync`、`LoadSubAssetsSync`、`LoadRawFileSync`、`LoadSceneSync` 以及 `WaitForAsyncComplete`。资源包一律使用 `LoadAssetAsync` / `LoadAllAssetsAsync` 等异步接口并 `await`。
- 原因：HostPlay 模式下未内置、未缓存的 bundle 需要从远端下载；同步加载内部的 `WaitForAsyncComplete` 会在同一帧自旋 1000 次后超时，报 `Operation DownloadNormalFileOperation failed to wait for async complete !`，随后 bundle 加载失败。
- **UI 窗口**：统一使用 `UIComponent.ShowWindowAsync`（同步版 `ShowWindow` 已删除），关闭走 `HideWindow`（其栈式恢复内部异步重新打开）；按钮/事件入口若本身无法 `await`，用 `AddListenerAsync` 或异步方法 `.NoContext()` 触发。
- **图标**：统一使用 `IconHelper.LoadIconSpriteAsync`；同步版 `LoadIconSprite` 已删除。列表 cell、监控刷新等无法 `await` 的入口可 `.NoContext()` 触发异步刷新，并在 `await` 后校验节点/数据是否仍有效，防止回调串号。
- **对象池 / LoopScrollRect**：统一使用 `GameObjectPoolHelper.InitPoolAsync`（`GetObjectFromPool` 不再自动同步加载，池未就绪时返回 null 并告警）；`LoopScrollPrefabSource` 首次取 cell 时异步初始化池，完成后自动回调 `RefillCells` / `RefillCellsFromEnd`。需要预热的池（如 `RedDot`）在启动流程中 `await InitPoolAsync` 预热。
- `Resources.Load` 仅允许用于启动期的内置配置 ScriptableObject（如 `GlobalConfig`、`YooConfig`），不得用于业务资源。

## 4. 构建与验证

### 4.1 打开工程

用 Unity `2022.3.62f3c1` 打开仓库根目录。

**首次克隆的顺序不能反**（`Assets/Plugins/ET/` 整个目录不入库）：

1. `powershell -File Source/build-client.ps1` —— 生成 `Assets/Plugins/ET/{Editor,Runtime}/*.dll`（`ET.Core` / `ET.MemoryPack` / `ET.Recast` / `ET.Model` / `ET.View`）。脚本自带 Unity 路径探测，不需要 Unity 先跑过。
2. 再用 Unity 打开工程。此时 `ET.Loader` / `ET.GameUI` / `ET.ReferenceCollector` 三个 asmdef 才能解析到 `ET.Core` 等引用。

反过来先开 Unity 会看到一片 `CS0246 找不到 ET.Core` —— 那是缺 DLL，不是代码错。

> 运行/编译/启服/打包细节见 `Book/1.1运行指南.md`（已按当前工程与官方 YooAsset/HybridCLR 包更新）；Unity 版本与路径以 `ProjectSettings/ProjectVersion.txt` 和仓库实际文件为准。首次打开需等待 UPM 解析依赖并生成 `Library/ScriptAssemblies/{YooAsset,HybridCLR.Runtime}.dll`，并运行 `HybridCLR/Installer...` 初始化本地 libil2cpp（数据在 `Library/HybridCLR`，删 Library 后需重跑）。

### 4.2 构建客户端 DLL

```powershell
powershell -ExecutionPolicy Bypass -File Source/build-client.ps1 `
  -UnityManagedDir "D:\Program Files\Unity\Hub\Editor\2022.3.62f3c1\Editor\Data\Managed\UnityEngine"
```

- 默认 `UnityManagedDir` 即上面的路径；本机 Unity 安装位置不同时必须显式传参。
- `UnityManagedDir` 现在可以不传：脚本按 `ProjectSettings/ProjectVersion.txt` + Hub 常见安装位置自动探测，也支持环境变量 `UNITY_MANAGED_DIR`。
- 可选参数：`-CodeVariant Player|Editor`（默认 `Player`，决定写入 `Assets/Res/Code/*.dll.bytes` 的热更程序集变体）、`-SkipBuild`（跳过编译，只做部署）。
- 脚本会先分别以 `Variant=Player` / `Variant=Editor` 构建 `Source/Client/ET.View.csproj`，再把外部 AOT 与热更 DLL 部署到 `Assets/Plugins/ET/{Editor,Runtime}` 与 `Assets/Res/Code/`；`ET.Loader` / `ET.GameUI` / `ET.ReferenceCollector` 由 Unity asmdef 编译到 `Library/ScriptAssemblies/`，客户端工程通过该目录引用。
- 也可单独构建工程：`dotnet build Source/Client/ET.View.csproj -v m`。
- 编译成功的判据：输出 0 错误；并确认部署后的 DLL 时间戳晚于对应源文件。

### 4.3 构建/运行服务端

```powershell
dotnet build Source/Server/App/ET.App.csproj
```

- 输出目录为仓库根目录 `Bin/`。
- 按运行指南，服务端进程的工作目录应是仓库根目录（不是 `Bin/`），示例：`dotnet Bin/ET.App.dll --Console=1`。
- 启服脚本：`powershell -ExecutionPolicy Bypass -File Source/StartServer.ps1`（默认 `--SceneName=StateSync --Process=1 --StartConfig=StartConfig/Localhost --Console=1`；可选 `-Build`、`-StartConfig`、`-Process`、`-Develop`、`-LogLevel`、`-Console`、`-Watcher`、`-WithMongo`）。
- 一键打包：Unity 菜单 `ET/Loader/Build Tool → BuildPackage`（`BuildHelper.Build` 会依次执行 HybridCLR `Generate/All`、`CopyAotDlls`、YooAsset SBP 打包、`BuildPlayer` 到 `Release/ET.exe`；详见 `Book/1.1运行指南.md` 第 6 节）。打包前先用 `Source/build-client.ps1` 部署最新热更/AOT DLL，且目标平台需与 Unity 当前 activeBuildTarget 一致。
-   增加ai机器人，服务端独立启动，在控制台输入 CreateRobot --Num=10 创建10个机器

### 4.4 变更后自检

一键自检（推荐）：

```powershell
powershell -ExecutionPolicy Bypass -File Source/verify.ps1                 # 编译 + 部署 + 编码检查
powershell -ExecutionPolicy Bypass -File Source/verify.ps1 -Scope Server   # 只编服务端
powershell -ExecutionPolicy Bypass -File Source/verify.ps1 -Scope Tests    # 只跑单元测试
powershell -ExecutionPolicy Bypass -File Source/verify.ps1 -Scope Encoding # 只查编码/换行
```

手工清单：

1. `dotnet build` 0 错误（注意 `TreatWarningsAsErrors`）；
2. 如改了 `Source/` 客户端代码，重新执行 `Source/build-client.ps1` 完成部署；如改了 `Assets/Scripts/**` 或编辑器 asmdef 代码，先让 Unity 编译一次；
3. 如改了配置/协议，确认通过工具重新生成且生成物同步更新；
4. 改动涉及资源加载时，确认 `Source/Client`、`Assets/Scripts` 内不再出现 `LoadAssetSync` / `WaitForAsyncComplete` 等同步加载调用；
5. 改了客户端 `Source/Client/**`（ET.Model / ET.View）时，先 `Source/build-client.ps1` 部署 DLL，再跑客户端单元测试：`Source/run-client-tests.ps1`（需先关闭 Unity 编辑器，见 §4.5）；
6. 用 `git status --short -- <改动路径>` 核对改动范围，只包含本次变更、无乱码；
7. 未实机验证的部分要明确说明，不要声称已验证。

### 4.5 单元测试覆盖什么

两套互不重叠的测试：**A. 服务端 / 共享核心**（dotnet + xUnit，不需要 Unity）与 **B. 客户端 ET.Model + ET.View**（Unity Test Framework，EditMode）。

#### A. 服务端 / 共享核心

```powershell
dotnet test Source/Tests/ET.Tests.csproj
```

- **覆盖**：`Source/Share/*/Core`（经 `Tools/core` 引用）+ **服务端 Model**（`Source/Share/*/Model` 与 `Source/Server/*/Model`，经 `Server/ET.Model.csproj` 引用）。当前 102 条，约 3 秒。
  - 主题：配表加载/主键/BSON 往返、协议序列化与协议号/响应映射、实体与对象池生命周期、数值公式、AOI 视野对称性、移动插值、StartConfig 索引。
  - `Source/Tests/Infrastructure/EtTestHost.cs` 在测试进程内拉起一个 World，等价 `Init.Start()` + `Entry.StartAsync()`（**不开网络、不拉进程拓扑、不写 NLog 文件**）。
- 客户端 `ET.Model` / `ET.View` 不在这里：target `netstandard2.1`、依赖 UnityEngine，且与服务端**程序集同名 `ET.Model`**，塞不进同一个测试工程 —— 改由下面的 B 覆盖。

写测试时注意两件事（都踩过）：

1. `FiberManager` 会把当前线程的 `SynchronizationContext` 换成 ET 自己的，只有 `Update()` 时才泵。**任何 `await` 之后都不能直接阻塞等待**，要用 `EtTestHost.RunSync/WaitFor`（内部会泵）；初始化过程内部也不能再走 `EnsureInitialized`，否则递归卡死。
2. ET 的 World/单例是进程级静态状态，测试程序集已用 `[assembly: CollectionBehavior(DisableTestParallelization = true)]` 串行化，不要再开并行或并发初始化第二个 World。

#### B. 客户端 ET.Model + ET.View（Unity Test Framework）

```powershell
# Unity 同一工程只允许一个实例，跑之前先关闭编辑器
powershell -ExecutionPolicy Bypass -File Source\run-client-tests.ps1
powershell -ExecutionPolicy Bypass -File Source\run-client-tests.ps1 -Filter "ET.ClientTests.ViewRedDotTests"
```

- 程序集：`Assets/Scripts/Tests/`（asmdef `ET.Tests.Client.EditMode`，仅 Editor、`UNITY_INCLUDE_TESTS`，`overrideReferences` 显式引用 `Assets/Plugins/ET/Editor/*.dll`）。当前 131 条，测试本身约 1 秒（首次要导入 + 编译，整体 1~3 分钟）。结果 XML/日志落在 `Temp/ClientTests/`（不入库）。
- **改完 `Source/Client/**` 必须先 `Source/build-client.ps1` 部署 DLL 再跑**，否则测的是旧 DLL（脚本会引用 `Assets/Plugins/ET/Editor/ET.Model.dll`）。
- 覆盖：客户端配表（`Bytes/c` 那一份，不是 `Bytes/s`）、协议号注册与请求/响应配对、MemoryPack/Mongo 往返、ECS 与组件树、背包与装备容器、任务状态机、打造队列、请求前置校验分支（不联网）、伤害公式、红点逻辑层、`WindowID` ↔ 预制体 ↔ `DlgXxx` 契约、`Scroll_Item_*` 绑定契约、`UIFindHelper`、`AddUIScrollItems`。
- **不覆盖**：依赖 YooAsset 与真实 UI 的部分（打开窗口、预制体实例化、图标加载、`UnitFactory.Create` 的 `AfterUnitCreate` 订阅者）。这些仍靠 PlayMode / §4.4 手动 Play。
- `Infrastructure/ClientTestHost.cs` 复刻客户端 `Init` 的模型层初始化（World 单例 + 真实配表 + 反射建 Fiber + 发 `EntryEvent1`），**刻意不开 YooAsset、不发 EntryEvent2/3、不挂 `GlobalComponent`**。四条硬约束：
  1. 客户端 Editor 版 DLL 带 `ENABLE_VIEW`：每个 Entity 注册时会建 GameObject 并挂到 `Global/Scenes`，宿主自己建这棵层级，否则 NRE；
  2. Entity 销毁在非 PlayMode 下走 `DestroyImmediate`（见 `Source/Share/core/Core/Entity/Entity.cs`），否则 Unity Test Framework 会把每条 "Destroy may not be called from edit mode" 当用例失败；
  3. `EntryEvent1` 只能发一次：`EntryEvent1_InitShare` 会注册 `float2/float3/float4/quaternion` 的 BSON 序列化器，重复发会抛 "There is already a serializer registered"；
  4. `ET.Loader` 故意不进 `CodeTypes`（否则 `LogInvoker_Unity` 与测试的 `ClientTestLogInvoker` 撞同一个 Invoke key），日志改由 `ClientTestLog` 收集，用例可断言"没有 Error 日志"。
- 已知缺陷在用例里钉住了（带 `_KnownIssue` / `_KnownBehavior` 后缀，修了会红并提示改注释）：装备同部位重复下发会在 `Children` 里留下被拒绝的那件；`ForgeComponent.AddOrUpdateProductionQueue` 因 `Production.Id` 没回填而"更新"退化成"追加"；`Production.GetRemainTimeValue` 不夹下界；`AddUIScrollItems` 建 `count + 1` 个 cell。

## 5. 编码与仓库红线

- 文本文件一律 **UTF-8 无 BOM、CRLF 换行**（`.editorconfig` 已声明）；**唯一例外是 `.ps1`：必须保留 BOM**，否则 Windows PowerShell 5.1 会把中文注释/字符串解析成乱码甚至报语法错。只做最小必要修改，不整文件重写、不顺手格式化无关代码。
- 不提交本地/生成目录：`Library/`、`Temp/`、`Logs/`、`obj/`、`Bin/`、`Bundles/`（根目录）、`Assets/StreamingAssets/`、`Assets/HybridCLR/`、`Source/Tools/*/Exe/`、根目录 `*.csproj` 等。
- 不手改生成代码（配置 C#、协议 C#、生成器产物）与二进制部署产物（DLL、`.bytes`）；改源头后重新生成/构建。
- 不擅自删除、覆盖、回滚文件；不执行 `git reset --hard`、`git checkout -- .` 等破坏性命令。
- **阶段性提交**：完成一个阶段性修改后，用 git 做本地提交（`git add <本次改动的具体文件>` + `git commit`），小步提交、提交信息说明本阶段改动。只暂存本次相关文件，禁止 `git add -A` / `git add .`（工作区存在大量既有未提交改动）；只做本地提交，不擅自 `git push`。
- 新增/升级依赖、修改 `Packages/manifest.json`（其中 `com.coplaydev.unity-mcp` 指向本机绝对路径 `E:/UGit/unity-mcp/MCPForUnity`）需先确认影响面。
- 修改既有公共 API / 共享框架（`Source/Share`、`Source/Client/game/View/Module/EUI` 等）前说明影响面并取得确认。
- 第三方源码（`Source/Share/recast`、`Source/Client/memorypack`、`Assets/3rd`、`Assets/Plugs`）不做格式化/编码统一，避免无关 diff。
- 对外汇报保持「结论 → 改动 → 证据 → 未做/风险」，未验证项如实标明。

## 6. 当前工作区注意事项

- 当前分支：`release9.0`（跟踪 `origin/release9.0`）。
- 工作区可能带有尚未提交的重构/整理改动（如文档改写、旧文件删除、重建的 `Assets/Plugins/ET/*.dll` 等），**不要回滚或清理**，也不要把它当成自己的改动。
- 改动前用定向 `git status` / `git diff -- <path>` 确认目标文件状态；不要用全量 `git status` 输出做判断。
- Unity MCP 包通过 `Packages/manifest.json` 指向外部路径 `E:/UGit/unity-mcp/MCPForUnity`，换机器时该路径可能不存在，需要相应调整。
- 多工程同时开 Unity 时，`mcpforunity://instances` 可能只列出别的工程实例；对 ET9.0 做编辑器操作前先确认实例，必要时在 Unity 的 `MCP for Unity` 窗口点 `End Session` 后重连，不要盲调工具。
