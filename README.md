# 文档目录（Book）

> 当前分支同时包含 Godot 4.8 并行迁移工程：见 [Godot/README.md](Godot/README.md)。Unity 客户端在 Godot 版完成正式美术/导出验收前保留，服务端与共享源码不变。

当前工程（Unity `2022.3.62f3c1`，源码在 `Source/`，YooAsset 2.3.6 / HybridCLR v10.0.0 官方包）相关文档：

| 文档 | 说明 |
| --- | --- |
| [Book/1.1运行指南.md](Book/1.1运行指南.md) | **推荐先读**：环境要求、工程结构、首次打开（含 HybridCLR Installer）、客户端/服务端编译、启服、Unity 运行、一键打包（`ET/Loader/Build Tool`）与常见问题（已按当前工程重写） |
| [Book/7.1代码规范.md](Book/7.1代码规范.md) | 语言/工程约定、目录分层、配置协议、构建打包、文本与仓库卫生 |
| [Book/8.1ET Package制作指南.md](Book/8.1ET%20Package制作指南.md) | 原 ET Package 制作指南，已改写为当前工程的「工程结构与模块规范」 |
| [Book/8.2ET Package目录.md](Book/8.2ET%20Package目录.md) | 原 ET Package 目录，已改写为当前「模块与依赖目录」（Source/Assets 各目录职责 + 外部 Unity 包） |
| [Book/8.3ET9项目怎么进行包更新.md](Book/8.3ET9项目怎么进行包更新.md) | 原包更新说明，已改写为当前「依赖包升级指南」（YooAsset / HybridCLR / 其它包升级与验证清单） |
| [Book/9.1帧同步移植说明.md](Book/9.1帧同步移植说明.md) | 帧同步（LockStep）移植：模块落位、与 ET10 源包的适配点、协议号段、启服配置、运行与验证、已知限制 |
| `1.2` ~ `6.2` | ET 框架原理与用法（协程、ETTask、MongoBson、实体/组件、EventSystem、Actor/ActorLocation、数值、AI 等），保留自 ET 上游文档，偏框架概念，未随工程结构调整 |

其它入口：

- 仓库根 [Agent.md](Agent.md)：面向 AI Agent / 协作者的工程指南（结构、构建、红线、提交约定）。
- 游戏内配置资产（均在 `Assets/Resources/`，运行期 `Resources.Load`）：`GlobalConfig.asset`、`YooConfig.asset`、`YooAssetSettings.asset`；另有 `Assets/Settings/AssetBundleCollectorSetting.asset`（YooAsset 收集器）、`ProjectSettings/HybridCLRSettings.asset`。
- 启服脚本：[Source/StartServer.ps1](Source/StartServer.ps1)；客户端构建部署脚本：[Source/build-client.ps1](Source/build-client.ps1)；工具构建：[Source/build-tools.ps1](Source/build-tools.ps1)；一键自检：[Source/verify.ps1](Source/verify.ps1)。
