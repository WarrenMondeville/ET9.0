# Lemon Godot 客户端（4.8 / .NET 10）

本目录是 Lemon9.0 的 Godot 4.8 客户端工程（Unity 客户端已移除）。服务端、协议、配表生成器和共享逻辑仍以 `Source/` 下源码为唯一来源，Godot 侧工程只在构建时链接编译，不复制逻辑代码。

## 目录

| 路径 | 说明 |
| --- | --- |
| `project.godot` | Godot 4.8 工程，入口 `Main.tscn` |
| `global.json` | 固定 Godot 侧 SDK 10.0.x；根 `global.json` 同为 10.0.x（服务端与客户端统一 .NET 10） |
| `LemonGodot.csproj` | Godot 主程序集（Bootstrap、Godot EUI、Node 脚本与已迁移 View） |
| `Assemblies/` | .NET 10 类库：`Lemon.Core` / `Lemon.Model` / `Lemon.Recast` / `Lemon.Mathematics`；数学源码在 `Source/ThirdParty/Unity.Mathematics`，MemoryPack 使用 NuGet `1.22.0` |
| `Client/` | `Model/`（客户端模型，`.gdignore`，由 Lemon.Model 编译）、`Runtime/`（Bootstrap/配置/资源/日志）、`App/`（启动事件/Global/资源组件）、`World/`（坐标/场景/单位/帧同步）、`UI/`（`Core`、`Nodes`、`Windows/DlgXxx`）、`Testing/`（headless 冒烟） |
| `Assets/UI` | `.tscn` 窗口与列表单元格场景（由 `Tools/generate_ui_scenes.py` 生成初版，可继续美术化） |
| `Assets/Scenes` | `Map1.tscn` / `Map2.tscn`：由 Unity 场景的 77/22 个内置 Cube 与 Ground 经坐标转换生成（含相机、方向光与地面碰撞） |
| `Assets/Unit` | `Unit.tscn` 实例化导入的 `Skeleton@Skin.FBX`；其余 9 个 FBX 动画在运行时合并进 AnimationPlayer，皮肤贴图为 `Skeleton_D.png` |
| `Assets/Fonts` | 复用的中文字体 `SweiB2LegCJKsc-Medium.ttf` |
| `Assets/Atlas/Icons` | 由 Unity 图集导出的 6 个物品图标 PNG（GIF 已转首帧 PNG） |
| `Tools/` | UI 场景生成脚本（非运行时代码；不再覆盖 Map/Unit） |
| `Tests/Lemon.ClientModel.Tests` | Godot 侧客户端模型单元测试（net10.0 + NUnit，66 条，覆盖配表/协议/背包装备/实体/伤害/请求校验） |
| `export_presets.cfg` / `LemonGodot.sln` | Windows 导出预设与 .NET 解决方案（导出时 Godot 需要） |

## 运行与构建

```powershell
# 1. 同步客户端配表字节到 Godot/Assets/Config/Bytes（生成物，不入库）
powershell -ExecutionPolicy Bypass -File Source/sync-godot-assets.ps1

# 2. 构建 Godot 客户端程序集（第一次换机器可加 -Restore 从本机 Godot 的 nupkgs 还原 SDK）
powershell -ExecutionPolicy Bypass -File Source/build-godot.ps1
powershell -ExecutionPolicy Bypass -File Source/build-godot.ps1 -Restore

# 2.1 运行客户端模型/协议/配表单元测试（66 条，不启动 Godot、不需要服务端）
powershell -ExecutionPolicy Bypass -File Source/test-godot.ps1

# 3. 用编辑器打开 Godot/（本机 D:\AI\Godot4.8\Godot_v4.8-stable_mono_win64.exe）
```

> Godot 4.8 的 `Godot.NET.Sdk` 目标框架为 `net10.0`，因此必须在 `Godot/` 目录下执行 `dotnet` 命令以命中嵌套的 `global.json`；不要在仓库根构建 Godot 工程。

### Headless 自动化验证

先确保本地 Lemon 服务端已在默认端口运行，再执行：

```powershell
powershell -ExecutionPolicy Bypass -File Source/run-godot-smoke.ps1 -Mode ui
powershell -ExecutionPolicy Bypass -File Source/run-godot-smoke.ps1 -Mode login
```

`-Mode ui` 会用全新账号走完整界面链路：登录 → 选服 → 创建角色 → 进地图 → 主界面 → 依次打开并关闭背包/角色/打造/任务/排行/聊天/冒险窗口，并验证单位模型位置变更能同步到 Godot 节点。测试账号按时间戳生成，不依赖预先存在于数据库的角色。 导出验证：`Source/export-godot.ps1` 已实测产出 `Godot/Build/LemonGodot.exe`、`LemonGodot.pck` 与 `data_LemonGodot_windows_x86_64/`，复制到仓库外空目录后 `LemonGodot.exe --headless -- --Smoke=ui` 同样通过（退出码 0，无 Error/Warning）。

`GodotConsole` 默认的 `--headless --import` 在本机 4.8 上会死循环，需要导入新资源时使用带窗口的编辑器导入：

```powershell
& "D:\AI\Godot4.8\Godot_v4.8-stable_mono_win64_console.exe" --path Godot --import
```

## 当前实现范围与已知差距

- 已迁移：启动/命令行、配表读取（`Bytes/c`）、真实联网登录、全部 16 个窗口的功能逻辑与列表刷新、红点逻辑/视图、对象池替代（`UIList` 按数量重建列表）、物品/装备图标、单位创建与位置/朝向初始化、位置同步、地图切换（Map1/Map2 已按 Unity 内置 Cube/Plane 数据转换）、Skeleton 皮肤与 9 个动画加载（移动时播放 Run、停下回到 Idle）、基础右键点击移动、帧同步视图（相机/输入/单位视图）。
- 已放弃：YooAsset、HybridCLR、DOTween、Unity InputSystem/UGUI/TextMeshPro。资源改由 `GodotAssetService`（`ResourceLoader.LoadThreadedRequest`）异步加载，配表用 `FileAccess` 读取。
- 待完成：UI 仍为可操作的 Godot 原生控件布局，未逐像素还原旧版预制体风格；单位动画已接入 Idle/Run 切换，攻击/技能/受击等动作尚未接入业务事件。
- 测试缺口：原客户端 View 层用例（红点事件、窗口/列表绑定）未单独迁为 NUnit，目前由 headless UI 冒烟覆盖；模型/协议/配表 66 条已迁入 `Godot/Tests/Lemon.ClientModel.Tests`。
- 修改了共享层 `ObjectWait.Wait`、`LoginHelper.EnterGame`/`EnterMapHelper.EnterMapAsync`（先登记等待再发请求，修复丢唤醒竞态）以及客户端 `UnitFactory.Create`（从 `UnitInfo` 回填初始位置/朝向）；服务端 157 条测试已回归通过。
