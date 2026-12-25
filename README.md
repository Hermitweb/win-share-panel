<div align="center">

<img src="docs/logo-rounded-256.png" width="112" alt="WinShare Panel logo" />

# WinShare Panel

**Windows 多协议文件共享可视化控制面板（SMB / NFS / FTP / WebDAV）**
**A modern visual control panel for Windows multi-protocol file sharing**

![License](https://img.shields.io/badge/license-MIT-blue)
![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-lightgrey)
![CI](https://github.com/Hermitweb/win-share-panel/actions/workflows/ci.yml/badge.svg)
![Electron](https://img.shields.io/badge/Electron-v1.5.3-47848F)
![WPF](https://img.shields.io/badge/WPF-v2.3.2-512BD4)
![React](https://img.shields.io/badge/React-19-61DAFB)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![Tests](https://img.shields.io/badge/tests-1507%20passed-brightgreen)

[下载最新版本](https://github.com/Hermitweb/win-share-panel/releases/latest) ·
[问题反馈](https://github.com/Hermitweb/win-share-panel/issues) ·
[更新日志](./CHANGELOG.md) ·
[文档导航](./docs/README.md)

</div>

---

## ⬇️ 快速下载 / Quick Download

| 版本线 | 当前版本 | 发行包 | 适合谁 |
|---|---|---|---|
| **WPF/.NET 版（主线推荐）** | `2.3.2` | [wpf-v2.3.2 Release](https://github.com/Hermitweb/win-share-panel/releases/tag/wpf-v2.3.2) | 日常使用首选：原生 WPF、轻量启动、self-contained 免装 .NET 运行时 |
| **Electron 版** | `1.5.3` | [v1.5.3 Release](https://github.com/Hermitweb/win-share-panel/releases/tag/v1.5.3) | 需要 Electron/React 技术栈或传统 Electron 安装包的用户 |

> 不确定选哪个？看 [双版本线说明](#-双版本线--two-editions)。绝大多数用户下载
> `WinShare.Panel-2.3.2-Setup-x64.exe` 即可。

---

## 📖 项目介绍 / Introduction

### 中文

**WinShare Panel** 是一个原生 Windows 桌面应用，通过可视化控制面板统一管理本机的**四种**文件共享协议——SMB、NFS、FTP、WebDAV，替代系统自带的 `fsmgmt.msc`、零散的 `net share` / `New-SmbShare` / IIS 管理器等多套工具，提供现代化、集成化、可视化的管理体验。

**核心价值**：
- **多协议统一**：一套界面管 SMB / NFS / FTP / WebDAV，协议差异由适配器层屏蔽
- **可视化**：图形化管理共享、权限、会话，告别命令行
- **集成化**：共享管理 + 权限管理 + 会话监控 + 协议配置 + 用户/组管理，一站式
- **高性能**：常驻 PowerShell 进程池 + 并行执行，首屏与刷新从秒级降至百毫秒级
- **安全加固**：命令注入运行时校验、IPC/接口边界校验、隔离与提权约束、事务回滚
- **实时性**：会话与连接实时监控，异常即时告警

**目标用户**：系统管理员、小型企业/团队文件服务器管理者、需要频繁管理 Windows 共享的高级用户。

### English

**WinShare Panel** is a native Windows desktop app that manages local file sharing across **four** protocols—SMB, NFS, FTP, and WebDAV—through a unified visual control panel, replacing the legacy `fsmgmt.msc`, scattered `net share` / `New-SmbShare` / IIS Manager tools with a modern, integrated, visual experience.

**Core Values**: Multi-protocol unified · Visual · Integrated · High-performance (persistent PowerShell pool + parallel) · Security-hardened (injection validation, boundary checks, isolation, transaction rollback) · Real-time.

**Target Users**: System administrators, small-team file-server maintainers, power users managing Windows shares.

---

## ✨ 功能特性 / Features

| 模块 / Module | 说明 / Description |
|---|---|
| 📊 仪表盘 / Dashboard | 共享总数、活动会话、打开文件、协议分布、Top 5 热门共享、系统状态、24h 趋势、需要关注项、PNG/CSV 导出 |
| 📁 共享管理 / Shares | 多协议共享 CRUD、新建向导（高度可自定义）、拖拽创建、批量操作、权限预设模板、配置导入导出（JSON） |
| 👥 用户权限 / Users | 本地用户/组 CRUD、共享权限（Full/Change/Read/Deny）、NTFS 权限查看、权限矩阵视图 |
| 🔄 会话监控 / Sessions | 多协议实时会话、打开文件、强制断开、可配置刷新间隔（1s/5s/10s/30s） |
| ⚙️ 协议配置 / Settings | SMB / NFS / FTP / WebDAV 服务器配置、服务启停、配置快照与回滚、协议能力探测与引导安装、一键诊断 |
| 🎛 应用设置 / App Settings | 版本与运行时、项目地址/反馈/下载页、检查更新、偏好与运维（使用模式/主题、开机自启、告警规则、防火墙组内规则、账号安全体检）、设置导入导出、应用日志与审计日志 |

**工程特性 / Engineering Highlights**：
- **多协议适配器架构**：`ProtocolAdapter` 统一接口，SMB / NFS / FTP / WebDAV 各自实现，`registry` 按协议路由
- **常驻 PowerShell 进程池**：N 个长期存活 worker 复用，命令执行从 ~300ms/条降至 ~30–80ms/条
- **并行 + 去重优化**：协议探测/共享列表/仪表盘并行加载，in-flight 请求缓存去重并发调用
- **命令注入防护**：`psBool` / `psNumber` / `psEnum` 运行时类型校验 + `-EncodedCommand` 编码，杜绝拼接注入
- **边界校验**：协议名 / 共享名 / 路径在 IPC 与 WPF 服务入口运行时校验
- **事务补偿**：`setPermissions` 备份→应用→失败回滚，`createShare` 失败清理孤儿共享/站点
- **Electron 安全**：`contextIsolation: true` + `nodeIntegration: false` + `sandbox` + 单实例锁
- **WPF 安全与健壮性**：asInvoker 清单 + UAC 重启路径、单实例、弱密码/空口令体检、事务补偿、JSON 兼容读取
- **审计日志**：轮转上限 5MB×10；崩溃捕获 + 本地错误日志轮转
- **窗口风格化**：无边框 + 自定义标题栏 + Win11 Acrylic/Mica 磨砂材质；浅色/深色主题
- **三架构对齐**：x86 / x64 / arm64 逐架构单独打包 + 产物 PE 头架构硬校验；x86 包经 `Sysnative` 使用原生 64 位 PowerShell，避免 32 位 PowerShell 的能力缺口
- **体积优化（Electron）**：依赖全部由 Vite 打包进 `out/`，故一律放 `devDependencies`（**不要**把 react/antd 搬回 `dependencies`，那会让 electron-builder 把整棵依赖树塞进 `app.asar`：实测 6.51 MiB → 147.9 MiB）；Electron 语言包只保留 `zh-CN` + `en-US`
- **全面测试**：1507 个单元测试（Vitest 763 + .NET/xUnit 744；含注入防护、事务回滚、进程池排队/超时/崩溃、架构路径解析、100 并发压测）

---

## 📸 界面截图 / Screenshots

截图来自 **WPF 2.3.x** 在 Windows 11 本机的实测画面（浅色主题）。

| 仪表盘 / Dashboard | 用户权限 / Users |
|---|---|
| ![仪表盘](docs/screenshots/dashboard.png) | ![用户权限](docs/screenshots/users.png) |
| **会话监控 / Sessions** | **服务配置 / Settings** |
| ![会话监控](docs/screenshots/sessions.png) | ![服务配置](docs/screenshots/settings.png) |

| 应用设置 / App Settings |
|---|
| ![应用设置](docs/screenshots/app-settings.png) |

---

## 🧭 双版本线 / Two Editions

本仓库同时维护两条独立版本线，代码、标签与 Release 产物互不干扰：

| 维度 | WPF/.NET 版（主线） | Electron 版 |
|---|---|---|
| 版本线 | `2.3.x`，tag 前缀 `wpf-v*` | `1.5.x`，tag 前缀 `v*` |
| 技术栈 | .NET 10 + WPF + WinForms 托盘（C#） | Electron 31 + React 19 + TypeScript 6 |
| 系统门槛 | Windows 10 1607+（含 Server / LTSC）；Win7/8.1 不可用 | Windows 10 / 11 |
| 发行产物 | `Setup-{x64,x86,arm64}.exe`、`portable-{arch}.exe`、`win-{arch}.zip` | `Setup-{arch}.exe`、`portable-{arch}.exe`、`{x86,x64}.msi` |
| 运行时依赖 | self-contained，免装 .NET 运行时 | 安装包自带 Electron 运行时 |
| 发版触发 | `wpf-v*` tag | `v*` tag |
| 适用场景 | 日常使用首选；追求原生轻量与冷启动 | 需要 Web 技术栈定制、HMR 开发体验或既有 Electron 部署 |

> 两条线的更新检查各自按 tag 前缀过滤 Release，不会互相误报升级。

---

## 🛠 技术栈 / Tech Stack

| 层级 / Layer | 技术 / Tech | 版本 / Version | 选型理由 / Rationale |
|---|---|---|---|
| Electron 桌面框架 | Electron | ^31 | Node.js 生态原生集成，打包成熟 |
| Electron 构建 | electron-vite | ^5 | Electron 专用 Vite 集成，HMR 快 |
| 前端框架 | React | ^19 | 生态丰富，组件化，类型友好 |
| 前端语言 | TypeScript | ^6 | 全栈类型安全（严格模式 + noUnusedLocals） |
| UI 组件库 | Ant Design | ^6 | 企业级组件齐全（按需加载 + Tree Shaking） |
| 样式 | TailwindCSS | ^3 | 原子化 CSS，快速布局 |
| 状态管理 | Zustand | ^5 | 轻量，无样板代码 |
| 路由 | React Router | ^7 | SPA 路由标准方案 |
| 图表 | ECharts | ^6 | 仪表盘可视化（按需引入 + Tree Shaking） |
| 前端测试 | Vitest | ^4 | 单元测试（注入防护 / 事务回滚 / 进程池） |
| Electron 打包 | electron-builder | ^25 | Windows NSIS 安装包 + 便携版 + MSI |
| WPF 运行时 | .NET / WPF | 10 | 原生桌面 UI、单文件 self-contained 发布 |
| WPF 测试 | xUnit | .NET 10 | 服务层 / ViewModel / 空读失败 / 并发契约 |
| 安装器 | Inno Setup | 6 | WPF 三架构 Setup 安装包 |
| 系统自动化 | PowerShell | 5.1 / 7 | SMB/NFS/IIS/本地用户管理（常驻进程池） |

---

## 🚀 快速开始 / Quick Start

### 环境要求 / Prerequisites

- **Node.js** `>=20`（engines 声明；vite 7 要求 `^20.19` 或 `>=22.12`，实测 Node 24 可用）
- **pnpm** `9.x`（`package.json` 的 `packageManager: pnpm@9.12.0` 为唯一真相源，CI 同源；engines `>=9 <10`）
- **.NET SDK 10**（仅构建/测试 WPF 版需要，`global.json` 固定 10.0.x）
- **Windows 10 / 11**（依赖 SMB/NFS PowerShell cmdlet 与 IIS FTP/WebDAV）
- **管理员权限**（打包版经 UAC 自动提权；**开发模式需以管理员终端启动**，否则共享写操作报「权限不足」）

### 安装与运行 / Install & Run

```bash
# 0. 克隆 / Clone
git clone https://github.com/Hermitweb/win-share-panel.git
cd win-share-panel

# 1. 安装依赖 / Install dependencies
#    首次安装会下载 Electron 二进制，已通过 .npmrc 配置 npmmirror 镜像加速
pnpm install

# 2. Electron 开发模式（HMR）/ Development mode —— 建议在【管理员终端】中运行
pnpm dev

# 3. Electron 打包（三架构）/ Package —— 产物在 release/
pnpm build:win            # x86 + x64 + arm64 全打（逐架构单独打包，产物名带架构标识）
pnpm build:win:x64        # 只打某个架构（等价：pnpm build:win --arch arm64）
pnpm build               # 只做 electron-vite 构建（main + preload + renderer），不打包

# 4. 质量门禁 / Quality gates（提交前全跑，与 CI 同链）
pnpm typecheck      # 类型检查（含测试代码，noUnusedLocals/Parameters 收紧）
pnpm lint           # ESLint（flat config，--max-warnings=0）
pnpm format:check   # Prettier 风格检查
pnpm test           # Vitest（Electron/TS 侧 763 例）
pnpm test:coverage  # 含覆盖率棘轮阈值
pnpm build:dotnet   # .NET / WPF 侧构建（net/WinShare.slnx）
pnpm test:dotnet    # .NET / WPF 侧测试（xUnit 744 例）

# 5. WPF 版（net/，主线）—— 与 Electron 版并行维护，CI 有独立门禁
dotnet build net/WinShare.slnx
dotnet test  net/WinShare.slnx
```

> `.NET` 侧构建在装有 Visual Studio 的 Windows 上不会踩 `MSB4126`：`net/WinShare.slnx`
> 已显式登记 `Any CPU` 与 `x64` 两个平台（装 VS 的机器普遍带 `Platform=x64` 环境变量），
> `global.json` 另把 SDK 固定在 10.0.x。
>
> **build 与 test 必须走同一条命令（都用 slnx）**：否则可能落到 `bin\Debug` 与
> `bin\x64\Debug` 不同产物目录，`--no-build` 会命中旧 dll，新增用例被静默跳过。

> **图标**：WPF 版与 Electron 版共用同一套图标（同源 `win-share-panel.png`）——
> exe 图标走 csproj `ApplicationIcon`（`resources/icon.ico`），窗口标题栏走内嵌的
> `resources/logo.png`，系统托盘走内嵌的 `resources/icon.ico`
> （`System.Drawing.Icon` 只接受 ICO，不接受 PNG）。加载逻辑见 `Shell/AppIcon.cs`。

---

## 💿 下载与安装 / Download & Install

### WPF 版（推荐）

| 文件 | 适用系统 | 说明 |
|---|---|---|
| `WinShare.Panel-<版本>-Setup-x64.exe` | 64 位 Windows 10 / 11 | ✅ 推荐：Inno Setup 安装包 |
| `WinShare.Panel-<版本>-Setup-x86.exe` | 32 位 Windows 10 | 安装包（32 位进程） |
| `WinShare.Panel-<版本>-Setup-arm64.exe` | Windows on ARM | 安装包 |
| `WinShare.Panel-<版本>-portable-<arch>.exe` | 全架构 | 单文件便携版，双击即用 |
| `WinShare.Panel-<版本>-win-<arch>.zip` | 全架构 | 自包含目录 zip，解压即用 |
| `SHA256SUMS-<arch>.txt` | 全架构 | 按架构提供的 SHA-256 校验和 |

### Electron 版

| 架构标识 / Label | 适用系统 / Target OS | 安装包 / Installer |
|---|---|---|
| `x64` | 64 位 Windows 10 / 11（绝大多数机器） | `WinShare.Panel-<版本>-Setup-x64.exe` |
| `x86` | 32 位 Windows 10，或需要在 32 位进程下运行 | `WinShare.Panel-<版本>-Setup-x86.exe` |
| `arm64` | Windows on ARM（骁龙 X 系列 / Surface Pro X 等） | `WinShare.Panel-<版本>-Setup-arm64.exe` |

每个架构另有免安装的 `-portable-<架构>.exe`；MSI 只提供 `x86` 与 `x64`
（**arm64 没有 MSI**：electron-builder 25 内置的 WiX 不支持 arm64，会静默把 arm64 请求
打包成 x64 MSI，那等于给用户一个架构标识错误的安装包，故不提供）。
`SHA256SUMS.txt` 是全部安装包的 SHA-256 校验和。

### 系统要求（WPF 版）

WPF 版（`net/`，.NET 10）与 Electron 版的系统门槛**不同**，以 .NET 10 官方支持矩阵为准：

| 系统 | WPF 版可用性 |
|---|---|
| Windows 10 1809+（build 17763+，含 LTSC） | ✅ 完整可用；Win11 专属亚克力视觉自动关闭，回退默认外观 |
| Windows 11 全版本 | ✅ 完整可用 + DWM 亚克力/系统圆角 |
| Windows Server 2019 / 2022 / 23H2 / 2025 | ✅ 可用（Server SKU 自动识别，IIS 恒视为可承载） |
| **Windows 10 1809 以下 / Windows 7 / 8.1** | ❌ 安装器拦截 / .NET 10 运行时已不支持（无 net48 后备构建） |

- 协议能力随系统如实降级：客户端 Windows 无 NFS 服务端 cmdlet、家庭版无 IIS、SMB QUIC 仅
  特定版本 —— 「服务配置」页的「版本适配」卡会逐项探测并给出安装引导
- PowerShell：优先系统内置 5.1（无需安装），装有 PowerShell 7 时自动识别（引擎版本探测）
- 长路径 / PerMonitorV2 DPI / 兼容性声明见 `net/WinShare.App/app.manifest`

> **架构标识是硬校验的**：`scripts/build-win.mjs` 在每个架构打包后读取解包主程序的 PE 头
> Machine 字段（0x014c=x86 / 0x8664=x64 / 0xaa64=arm64），不一致直接构建失败 ——
> 不会出现「文件名写 arm64、里面装 x64」的包。
>
> **x86 包在 64 位系统上会自动使用原生 64 位 PowerShell**（经 `Sysnative`）：
> 32 位 PowerShell 缺少 `Get-LocalUser`（本地用户页 / 账号体检）且 IIS 的 COM 组件未注册
> （FTP / WebDAV 站点管理），实测差异见 [electron/lib/nativePaths.ts](electron/lib/nativePaths.ts)。
> 应用启动时把「进程位宽 → 实际使用的 PowerShell」写进应用日志，可在「应用设置 → 日志」直接核对。

> **日志系统**：运行日志持久化于 `%APPDATA%\WinSharePanel\logs\app.log`（2MB×3 轮转），
> 渲染层错误/未捕获拒绝自动汇入；应用内查看：设置 →「应用日志」（复制/导出），
> 或托盘菜单「打开日志文件夹」；命令面板（Ctrl+K）亦有直达入口。

---

## 📂 目录结构 / Project Structure

```text
win-share-panel/
├── electron/                   # Electron 主进程 / Main process
│   ├── main.ts                 #   入口（窗口/UAC/单实例锁/IPC/托盘/进程池生命周期）
│   ├── preload.ts              #   contextBridge 安全 API（多协议路由）
│   ├── ipc/                    #   IPC 路由 + 边界校验
│   ├── services/               #   业务服务（share/user/group/session/smb/nfs/ftp/webdav/preset/system）
│   │   └── protocol/           #   多协议适配器层
│   │       ├── ProtocolAdapter.ts   # 统一接口
│   │       ├── registry.ts          # 协议路由
│   │       ├── detect.ts            # 协议能力探测
│   │       └── adapters/            # smb/nfs/ftp/webdav 适配器
│   └── lib/                    #   powershell 执行器 + 进程池 / audit / errors
├── src/                        # Electron 渲染进程 / Renderer (React)
│   ├── pages/                  #   Dashboard/Shares/Users/Sessions/Settings
│   ├── components/             #   Layout/TitleBar/各协议设置面板/详情抽屉/创建弹窗
│   ├── stores/ hooks/ utils/   #   Zustand 状态、hooks、工具函数
│   ├── api.ts / types.ts
├── net/                        # WPF/.NET 10 主线
│   ├── WinShare.App/           #   WPF 壳（Shell/Views/ViewModels/Services/installer）
│   ├── WinShare.Core/          #   核心服务与 PowerShell 执行/进程池
│   ├── WinShare.App.Tests/     #   xUnit（386 例）
│   └── WinShare.Core.Tests/    #   xUnit（358 例）
├── docs/                       # 文档 / Documentation
│   ├── README.md               #   文档导航（从这里开始）
│   ├── DEVELOPMENT.md          #   开发文档（架构/IPC/数据模型/安全/性能）
│   ├── UI_DESIGN.md            #   UI 设计规范
│   ├── COMPATIBILITY.md        #   兼容性矩阵
│   ├── screenshots/            #   README 展示截图
│   └── audit/                  #   审计与待办
├── .github/workflows/          # CI/CD（ci.yml、release.yml）
├── resources/                  # 静态资源（logo.png / icon.ico）
├── scripts/                    # 构建与发布脚本（build-win.mjs 等）
├── CONTRIBUTING.md             # 贡献指南
├── SECURITY.md                 # 安全策略
├── CHANGELOG.md                # 版本变更记录
├── vitest.config.ts            # 前端单元测试配置
├── electron-builder.yml        # Electron 打包配置
├── electron.vite.config.ts     # electron-vite 配置
├── global.json                 # .NET SDK 固定版本
└── package.json
```

---

## 📚 文档 / Documentation

- **[docs/README.md](./docs/README.md)** — 文档导航与阅读路径
- **[docs/DEVELOPMENT.md](./docs/DEVELOPMENT.md)** — 项目概述、技术架构、多协议适配器、PowerShell 进程池、IPC 通道、数据模型、安全设计、性能优化、测试
- **[docs/UI_DESIGN.md](./docs/UI_DESIGN.md)** — 浅蓝调磨砂玻璃风格、色彩/造型/光影、组件规范、Electron 窗口风格化
- **[docs/COMPATIBILITY.md](./docs/COMPATIBILITY.md)** — Windows/Server 兼容性矩阵
- **[docs/powershell-process-pool-design.md](./docs/powershell-process-pool-design.md)** — PowerShell 常驻进程池设计
- **[docs/multi-protocol-nfs-ftp-webdav-plan.md](./docs/multi-protocol-nfs-ftp-webdav-plan.md)** — 多协议 NFS / FTP / WebDAV 方案
- **[docs/create-share-customization.md](./docs/create-share-customization.md)** — 共享自定义
- **[docs/protocol-server-config-customization.md](./docs/protocol-server-config-customization.md)** — 协议服务配置自定义
- **[docs/user-permission-enhancement.md](./docs/user-permission-enhancement.md)** — 用户权限增强
- **[docs/deploy-windows.md](./docs/deploy-windows.md)** — Windows 部署说明
- **[docs/winshare-panel-stages-2-6.md](./docs/winshare-panel-stages-2-6.md)** — 阶段 2-6 计划
- **[docs/DATASOURCE-FINDING.md](./docs/DATASOURCE-FINDING.md)** / **[docs/ROOTCAUSE.md](./docs/ROOTCAUSE.md)** — 根因分析
- **[docs/audit/](./docs/audit/)** — 审计与待办
- **[CONTRIBUTING.md](./CONTRIBUTING.md)** — 本地开发、质量门禁、提交与发版流程
- **[SECURITY.md](./SECURITY.md)** — 安全策略与漏洞报告方式
- **[CHANGELOG.md](./CHANGELOG.md)** — 版本变更记录

---

## 📦 打包与发布 / Packaging & Release

### Electron 打包

```bash
pnpm build:win   # 生成 NSIS 安装包 + 便携版 + MSI（三架构），产物在 release/
```

打包配置见 [electron-builder.yml](./electron-builder.yml)：

- **NSIS 安装包**：含 UAC 提权（`requireAdministrator`）、开始菜单/桌面快捷方式
- **便携版 / Portable**：免安装单 exe，支持 U 盘运行
- **MSI**：仅 `x86` / `x64`
- **图标**：统一使用仓库根目录 `win-share-panel.png` 生成 `resources/icon.ico` 与 `resources/logo.png`
- **资源打包**：`resources/` 通过 `extraResources` 包含进最终产物

### WPF 打包

```bash
# 三架构发布由 release.yml 完成；本地可通过 dotnet publish 验证
dotnet publish net/WinShare.App/WinShare.App.csproj -c Release -r win-x64 --self-contained true -p:Platform=AnyCPU
```

### 自动发布 / Automated Release

推送对应前缀的标签即触发 [`.github/workflows/release.yml`](./.github/workflows/release.yml)：

```bash
# WPF 线（2.x）：先 bump net/WinShare.App/WinShare.App.csproj 的 <Version>，再打 tag
git tag wpf-v2.3.2 && git push origin wpf-v2.3.2

# Electron 线（1.x）：先 bump package.json 的 version，再打 tag
git tag v1.5.4 && git push origin v1.5.4
```

| 标签前缀 | 触发 Job | Runner 构建内容 | Release 资产 |
|---|---|---|---|
| `wpf-v*` | `wpf-release`（矩阵 x64 / x86 / arm64） | `dotnet publish`（zip + 单文件 portable）+ Inno Setup | `*-win-<arch>.zip`、`*-portable-<arch>.exe`、`*-Setup-<arch>.exe`、`SHA256SUMS-<arch>.txt` |
| `v*` | `release` | `pnpm install` → `pnpm typecheck` → `pnpm build:win` | `*-Setup-<arch>.exe`、`*-portable-<arch>.exe`、`*-<arch>.msi`、`SHA256SUMS.txt` |

[ci.yml](./.github/workflows/ci.yml) 对每次 push/PR 运行两套门禁：TS 侧（typecheck、lint、
format、Vitest + 覆盖率阈值）与 .NET 侧（build、test），两侧都通过才算绿灯。

### 检查更新 / Update Check

当前版本**只检查并提示，不自动下载/安装**：应用读取 GitHub Releases 列表并按版本线前缀
过滤最新版本，提供「打开下载页」动作。WPF 版启动时静默检查，Electron 版在「应用设置」中
手动触发。不引入 `electron-updater`，避免无签名/无 latest.yml 场景下的静默更新风险。

---

## ⚠️ 注意事项 / Notes

### 中文

1. **UAC 提权**：应用启动需管理员权限以调用 SMB/NFS PowerShell cmdlet 与 IIS FTP/WebDAV 配置，非管理员会触发 UAC 提示
2. **网络代理**：国内推送 GitHub 若被重置，可临时注入代理：
   ```bash
   git -c http.proxy=http://127.0.0.1:7890 -c https.proxy=http://127.0.0.1:7890 push
   ```
3. **依赖镜像**：`.npmrc` 已配置 `npmmirror.com` 加速 Electron / electron-builder 二进制下载
4. **PowerShell 执行策略**：通过 `-NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand` 调用，不依赖系统 Profile；常驻进程池经 stdin/stdout 标记协议复用 worker
5. **危险操作**：所有写操作（创建/删除/断开/重启服务/修改配置）均二次确认；系统特殊共享（ADMIN$/IPC$/C$）与内置用户/组受保护不可删
6. **PowerShell 失效排查（v1.4.0+）**：若装完应用后所有功能全瘫、日志里全是 `0x80070003` / `ENOENT`，
   多半是这台机器的 `powershell.exe` 被精简工具删了或被杀软/AppLocker 拦截。应用启动时会
   自动探测并把结果写进 `app.log`（`[psRuntime]` 前缀）；「服务配置 → 版本适配 / 一键诊断」卡也会
   给出可执行修复建议（`sfc /scannow` / 杀软白名单 / 以管理员运行）。详见 [`docs/DEVELOPMENT.md` §11.8](./docs/DEVELOPMENT.md)
7. **安装器注册项（v1.4.0+）**：NSIS 安装包会写入 ① 控制面板「程序和功能」条目（ARP）
   ② 登录快速启动（`HKCU\...\Run\WinSharePanel`，静默自启）③ Windows 服务预留标记
   （`HKLM\Software\WinSharePanel\ServicePending`，本版本不创建服务本体）；系统 PATH 条目
   **不**默认写，改由应用内「一键注册」入口写入用户级 `HKCU\Environment\Path`（卸载时由
   卸载器提示手动清理）
8. **两条版本线**：WPF 版与 Electron 版可共存；请按上表下载对应 Release 的安装包，不要混用版本号
9. **WPF 运行时**：Release 中的 WPF 安装包/zip/portable 均为 self-contained，无需另装 .NET 10 运行时

### English

1. **UAC**: Admin required for SMB/NFS cmdlets and IIS FTP/WebDAV config; non-admin triggers UAC prompt
2. **Proxy**: If GitHub push is reset, inject a proxy via `git -c http.proxy=... push`
3. **Mirror**: `.npmrc` uses npmmirror.com for Electron / electron-builder binary acceleration
4. **PowerShell**: Invoked with `-NoProfile -EncodedCommand`, independent of the system profile; a persistent pool reuses workers via a stdin/stdout marker protocol
5. **Destructive ops**: All writes require secondary confirmation; system shares (ADMIN$/IPC$/C$) and built-in users/groups are protected
6. **PowerShell failure triage**: if after install every feature is broken and the log is full of `0x80070003` / `ENOENT`,
   the machine's `powershell.exe` was most likely removed by a system "optimizer" or blocked by AV/AppLocker.
   The app probes on startup and records the result to `app.log` (`[psRuntime]` prefix); the
   "Version Compatibility / Diagnose" cards on the service-configuration page yield actionable fix suggestions
   (`sfc /scannow` / AV allow-list / run as admin). See [`docs/DEVELOPMENT.md` §11.8](./docs/DEVELOPMENT.md)
7. **Installer registration items**: the NSIS installer writes ① a Control Panel (ARP) entry
   ② a quick-launch login item (`HKCU\...\Run\WinSharePanel`, silent auto-start) ③ a Windows-service
   reservation marker (`HKLM\Software\WinSharePanel\ServicePending`, no service body created);
   the system PATH entry is **not** written by default — a "one-click register" entry writes to the
   user-level `HKCU\Environment\Path` instead (the uninstaller prompts for manual cleanup)
8. **Two release lines**: WPF and Electron editions can coexist; download assets from the matching
   Release tag (`wpf-v*` vs `v*`) and do not mix version numbers
9. **WPF runtime**: WPF release packages (Setup / zip / portable) are self-contained and require no separate .NET 10 runtime install

---

## 📄 License

[MIT](./LICENSE) © WinShare Panel

---

<div align="center">

**📚 详细文档见 [`docs/README.md`](./docs/README.md) · 变更记录见 [`CHANGELOG.md`](./CHANGELOG.md) · 问题反馈见 [Issues](https://github.com/Hermitweb/win-share-panel/issues)**

</div>
