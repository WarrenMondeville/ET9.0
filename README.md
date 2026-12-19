# 文档目录（Book）

当前工程（Unity `2022.3.62f3c1`，源码在 `Source/`，YooAsset 2.3.6 / HybridCLR v10.0.0 官方包）相关文档：

| 文档 | 说明 |
| --- | --- |
| [1.1运行指南.md](1.1运行指南.md) | **推荐先读**：环境要求、工程结构、首次打开（含 HybridCLR Installer）、客户端/服务端编译、启服、Unity 运行、一键打包（`ET/Loader/Build Tool`）与常见问题（已按当前工程重写） |
| [7.1代码规范.md](7.1代码规范.md) | 语言/工程约定、目录分层、配置协议、构建打包、文本与仓库卫生 |
| [8.1ET Package制作指南.md](8.1ET Package制作指南.md) | 原 ET Package 制作指南，已改写为当前工程的「工程结构与模块规范」 |
| [8.2ET Package目录.md](8.2ET Package目录.md) | 原 ET Package 目录，已改写为当前「模块与依赖目录」（Source/Assets 各目录职责 + 外部 Unity 包） |
| [8.3ET9项目怎么进行包更新.md](8.3ET9项目怎么进行包更新.md) | 原包更新说明，已改写为当前「依赖包升级指南」（YooAsset / HybridCLR / 其它包升级与验证清单） |
| `1.2` ~ `6.2` | ET 框架原理与用法（协程、ETTask、MongoBson、实体/组件、EventSystem、Actor/ActorLocation、数值、AI 等），保留自 ET 上游文档，偏框架概念，未随工程结构调整 |

其它入口：

- 仓库根 [Agent.md](../Agent.md)：面向 AI Agent / 协作者的工程指南（结构、构建、红线、提交约定）。
- 游戏内配置资产：`Assets/Res/loader/Resources/GlobalConfig.asset`、`Assets/Res/yooassets/Resources/YooConfig.asset`、`ProjectSettings/HybridCLRSettings.asset`、`Assets/Res/statesync/Settings/AssetBundleCollectorSetting.asset`。
- 启服脚本：[Source/StartServer.ps1](../Source/StartServer.ps1)；客户端构建部署脚本：[Source/build-client.ps1](../Source/build-client.ps1)。
