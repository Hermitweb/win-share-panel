# WinShare Panel 文档导航

本目录汇集 WinShare Panel 的设计、开发、兼容性与审计文档。首次阅读建议按下面的路径走。

## 按角色阅读

| 我想… | 建议阅读 |
|---|---|
| 了解项目与下载安装 | 根目录 [README.md](../README.md) |
| 参与开发（环境、质量门禁、提交规范） | [CONTRIBUTING.md](../CONTRIBUTING.md) |
| 理解 Electron 版架构与实现 | [DEVELOPMENT.md](./DEVELOPMENT.md) |
| 查看 WPF/.NET 主线结构与改动 | 根目录 [README.md](../README.md) 的「双版本线」「目录结构」 + `net/` 源码与测试 |
| 查看界面设计规范 | [UI_DESIGN.md](./UI_DESIGN.md) |
| 确认系统/Server 兼容性 | [COMPATIBILITY.md](./COMPATIBILITY.md) |
| 了解 PowerShell 常驻进程池 | [powershell-process-pool-design.md](./powershell-process-pool-design.md) |
| 查看版本变更 | [CHANGELOG.md](../CHANGELOG.md) |
| 报告安全问题 | [SECURITY.md](../SECURITY.md) |

## 文档清单

### 核心文档

| 文档 | 内容 | 适用范围 |
|---|---|---|
| [DEVELOPMENT.md](./DEVELOPMENT.md) | 项目概述、技术架构、模块设计、IPC、数据模型、安全设计、性能优化、PowerShell 执行器、测试、打包与发布 | Electron 1.5.x（部分设计为两线共用） |
| [UI_DESIGN.md](./UI_DESIGN.md) | 浅蓝调磨砂玻璃视觉体系、色彩/造型/光影、组件规范、窗口风格化 | Electron / WPF |
| [COMPATIBILITY.md](./COMPATIBILITY.md) | OS × 功能支持矩阵、版本差异吸收机制 | 两线共用 |
| [deploy-windows.md](./deploy-windows.md) | Windows 部署与运行环境说明 | 两线共用 |

### 专题设计

| 文档 | 内容 |
|---|---|
| [powershell-process-pool-design.md](./powershell-process-pool-design.md) | 常驻 PowerShell 进程池：复用协议、排队、超时、崩溃恢复 |
| [multi-protocol-nfs-ftp-webdav-plan.md](./multi-protocol-nfs-ftp-webdav-plan.md) | NFS / FTP / WebDAV 多协议适配方案 |
| [create-share-customization.md](./create-share-customization.md) | 新建共享向导的高度自定义能力 |
| [protocol-server-config-customization.md](./protocol-server-config-customization.md) | 协议服务配置自定义与预设 |
| [user-permission-enhancement.md](./user-permission-enhancement.md) | 用户/组/共享权限/NTFS 权限增强 |
| [winshare-panel-stages-2-6.md](./winshare-panel-stages-2-6.md) | 阶段 2-6 规划与落地记录 |
| [DATASOURCE-FINDING.md](./DATASOURCE-FINDING.md) | 数据源查找与验证结论 |
| [ROOTCAUSE.md](./ROOTCAUSE.md) | 典型问题根因分析 |

### 审计与评审记录

| 文档 | 内容 |
|---|---|
| [audit/README.md](./audit/README.md) | 审计文档索引与当前待办 |
| [audit/00-backlog.md](./audit/00-backlog.md) | 待办与优先级 |
| [audit/01-main-process.md](./audit/01-main-process.md) | 主进程审计 |
| [audit/02-renderer.md](./audit/02-renderer.md) | 渲染进程审计 |
| [audit/03-security.md](./audit/03-security.md) | 安全审计 |
| [audit/04-engineering.md](./audit/04-engineering.md) | 工程化审计 |
| [audit/05-renderer-debt.md](./audit/05-renderer-debt.md) | 渲染层技术债清单 |
| [UI_REVIEW_2026-11-19.md](./UI_REVIEW_2026-11-19.md) | UI 评审记录（2026-11-19） |
| [UI_REVIEW_2026-11-20-drawer-wizard.md](./UI_REVIEW_2026-11-20-drawer-wizard.md) | 详情抽屉/新建向导评审（2026-11-20） |

## 双版本线提示

- **WPF/.NET（主线）**：`net/` 下为 C# 源码，版本 2.3.x，标签前缀 `wpf-v*`。WPF 侧的设计说明
  目前主要内联在源码注释、根 README 与测试用例中，改动时请同步更新受影响的文档与 `CHANGELOG.md`。
- **Electron**：`electron/` + `src/`，版本 1.5.x，标签前缀 `v*`；`DEVELOPMENT.md` 以其为主要描述对象。
- 两线共享的资源与约定：`resources/` 图标、`docs/COMPATIBILITY.md`、`docs/UI_DESIGN.md`、
  PowerShell 进程池设计，以及 CI 中的双门禁。

## 文档维护约定

- 行为/接口/发版流程变化时，在同一个 PR 中更新相关文档与 `CHANGELOG.md`
- 截图放在 `docs/screenshots/`，使用浅色主题、真实数据画面
- 避免在文档中写入密钥、个人令牌或本机绝对路径
- 文档中的版本号、测试数量、产品名以 `package.json`、`net/WinShare.App/WinShare.App.csproj`
  与实际测试输出为准
