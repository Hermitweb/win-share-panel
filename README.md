<div align="center">

# WinShare Panel

**Windows 多协议文件共享可视化控制面板（SMB / NFS / FTP / WebDAV）**
**A modern visual control panel for Windows multi-protocol file sharing**

![License](https://img.shields.io/badge/license-MIT-blue)
![Platform](https://img.shields.io/badge/platform-Windows-10%2F11-lightgrey)
![Electron](https://img.shields.io/badge/Electron-31-47848F)
![React](https://img.shields.io/badge/React-19-61DAFB)
![Tests](https://img.shields.io/badge/tests-1507%20passed-brightgreen)

</div>

---

## 📖 项目介绍 / Introduction

### 中文

**WinShare Panel** 是一个原生 Windows 桌面应用，通过可视化控制面板统一管理本机的**四种**文件共享协议——SMB、NFS、FTP、WebDAV，替代系统自带的 `fsmgmt.msc`、`fsmgmt` 零散的 `net share` / `New-SmbShare` / IIS 管理器等多套工具，提供现代化、集成化、可视化的管理体验。

**核心价值**：
- **多协议统一**：一套界面管 SMB / NFS / FTP / WebDAV，协议差异由适配器层屏蔽
- **可视化**：图形化管理共享、权限、会话，告别命令行
- **集成化**：共享管理 + 权限管理 + 会话监控 + 协议配置 + 用户/组管理，一站式
- **高性能**：常驻 PowerShell 进程池 + 并行执行，首屏与刷新从秒级降至百毫秒级
- **安全加固**：命令注入运行时校验、IPC 边界校验、contextIsolation 隔离、事务回滚
- **实时性**：会话与连接实时监控，异常即时告警

**目标用户**：系统管理员、小型企业/团队文件服务器管理者、需要频繁管理 Windows 共享的高级用户。

### English

**WinShare Panel** is a native Windows desktop app that manages local file sharing across **four** protocols—SMB, NFS, FTP, and WebDAV—through a unified visual control panel, replacing the legacy `fsmgmt.msc`, scattered `net share` / `New-SmbShare` / IIS Manager tools with a modern, integrated, visual experience.

**Core Values**: Multi-protocol unified · Visual · Integrated · High-performance (persistent PowerShell pool + parallel) · Security-hardened (injection validation, IPC guards, contextIsolation, transaction rollback) · Real-time.

**Target Users**: System administrators, small-team file-server maintainers, power users managing Windows shares.

---

## ✨ 功能特性 / Features

| 模块 / Module | 说明 / Description |
|---|---|
| 📊 仪表盘 / Dashboard | 共享总数、活动会话、打开文件、协议分布、Top 5 热门共享、系统状态、PNG/CSV 导出 |
| 📁 共享管理 / Shares | 多协议共享 CRUD、新建向导（高度可自定义）、拖拽创建、批量操作、权限预设模板、配置导入导出（JSON） |
| 👥 用户权限 / Users | 本地用户/组 CRUD、共享权限（Full/Change/Read/Deny）、NTFS 权限查看、权限矩阵视图 |
| 🔄 会话监控 / Sessions | 多协议实时会话、打开文件、强制断开、可配置刷新间隔（1s/5s/10s/30s） |
| ⚙️ 协议配置 / Settings | SMB / NFS / FTP / WebDAV 服务器配置、服务启停、配置快照与回滚、协议能力探测与引导安装 |
| 🎛 应用设置 / App Settings | 版本与运行时、项目地址/反馈/下载页、检查更新、偏好与运维（使用模式/主题、开机自启、告警规则、防火墙组内规则、账号安全体检）、设置导入导出、应用日志与审计日志 |

**工程特性 / Engineering Highlights**：
- **多协议适配器架构**：`ProtocolAdapter` 统一接口，SMB / NFS / FTP / WebDAV 各自实现，`registry` 按协议路由
- **常驻 PowerShell 进程池**：N 个长期存活 worker 复用，命令执行从 ~300ms/条降至 ~30–80ms/条
- **并行 + 去重优化**：`Promise.allSettled` 并行协议探测/共享列表/仪表盘，in-flight promise 缓存去重并发请求
- **命令注入防护**：`psBool` / `psNumber` / `psEnum` 运行时类型校验 + `-EncodedCommand` 编码，杜绝拼接注入
- **IPC 边界校验**：协议名 / 共享名 / 路径在 IPC 入口运行时校验
- **事务补偿**：`setPermissions` 备份→应用→失败回滚，`createShare` 失败清理孤儿共享/站点
- **Electron 安全**：`contextIsolation: true` + `nodeIntegration: false` + `sandbox` + 单实例锁
- **审计日志**：轮转上限 5MB×10
- **崩溃捕获**：electron crashReporter + 本地错误日志轮转
- **窗口风格化**：无边框 + 自定义标题栏 + Win11 Acrylic/Mica 磨砂材质
- **三架构对齐**：x86 / x64 / arm64 逐架构单独打包（不做内嵌多架构的"胖"安装包）+ 产物 PE 头架构硬校验；x86 包经 `Sysnative` 使用原生 64 位 PowerShell，避免 32 位 PowerShell 的能力缺口
- **体积优化**：依赖全部由 Vite 打包进 `out/`，故一律放 `devDependencies`（**不要**把 react/antd 搬回 `dependencies`，那会让 electron-builder 把整棵依赖树塞进 `app.asar`：实测 6.51 MiB → 147.9 MiB）；Electron 语言包只保留 `zh-CN` + `en-US`。合计 `Setup-x64` 96.5 → 69.2 MiB、`x64.msi` 106 → 79.0 MiB
- **全面测试**：1507 个单元测试（Vitest 763 + .NET/xUnit 744；含注入防护、事务回滚、进程池排队/超时/崩溃、架构路径解析、100 并发压测）

> 📸 截图 / Screenshots：**待补**。
> 素材规格：应用窗口整图（≈1250×860）、浅色主题、**必须是有真实数据的画面**
> （仪表盘上共享数/连接数非空、共享管理列表非空）——空态与加载态截图没有展示价值。
> 素材到位后放 `docs/screenshots/`，在此处引用。

---

## 🛠 技术栈 / Tech Stack

| 层级 / Layer | 技术 / Tech | 版本 / Version | 选型理由 / Rationale |
|---|---|---|---|
| 桌面框架 | Electron | ^31 | Node.js 生态原生集成，打包成熟 |
| 构建工具 | electron-vite | ^5 | Electron 专用 Vite 集成，HMR 快 |
| 前端框架 | React | ^19 | 生态丰富，组件化，类型友好 |
| 语言 | TypeScript | ^7 | 全栈类型安全 |
| UI 组件库 | Ant Design | ^6 | 企业级组件齐全（按需加载 + Tree Shaking） |
| 样式 | TailwindCSS | ^3 | 原子化 CSS，快速布局 |
| 状态管理 | Zustand | ^5 | 轻量，无样板代码 |
| 路由 | React Router | ^7 | SPA 路由标准方案 |
| 图表 | ECharts | ^6 | 仪表盘可视化（按需引入 + Tree Shaking） |
| 测试 | Vitest | ^4 | 单元测试（注入防护 / 事务回滚 / 进程池） |
| 打包 | electron-builder | ^25 | Windows NSIS 安装包 + 便携版 |

---

## 🚀 快速开始 / Quick Start

### 环境要求 / Prerequisites

- **Node.js** `>=20`（engines 声明；vite7 要求 `^20.19` 或 `>=22.12`，实测 Node 24 可用）
- **pnpm** `9.x`（package.json `packageManager: pnpm@9.12.0` 为唯一真相源，CI 同源；engines `>=9 <10`）
- **Windows 10 / 11**（依赖 SMB/NFS PowerShell cmdlet 与 IIS FTP/WebDAV）
- **管理员权限**（打包版经 UAC 自动提权；**开发模式需以管理员终端启动**，否则共享写操作报"权限不足"）

### 系统要求（WPF 版 / WPF shell requirements）

WPF 壳（`net/`，.NET 10）与 Electron 版的系统门槛**不同**，以 .NET 10 官方支持矩阵为准：

| 系统 | WPF 版可用性 |
|---|---|
| Windows 10 1607+（含 LTSB/LTSC） | ✅ 完整可用；Win11 专属亚克力视觉自动关闭，回退默认外观 |
| Windows 11 全版本 | ✅ 完整可用 + DWM 亚克力/系统圆角 |
| Windows Server 2012 / 2012R2 / 2016 / 2019 / 2022 / 23H2 / 2025 | ✅ 可用（Server SKU 自动识别，IIS 恒视为可承载） |
| **Windows 7 / 8 / 8.1** | ❌ **不可运行**（.NET 10 运行时已不支持，项目无 net48 后备构建） |

- 协议能力随系统如实降级：客户端 Windows 无 NFS 服务端 cmdlet、家庭版无 IIS、SMB QUIC 仅
  特定版本 —— 「服务配置」页的「版本适配」卡会逐项探测并给出安装引导
- PowerShell：优先系统内置 5.1（无需安装），装有 PowerShell 7 时自动识别（引擎版本探测）
- 发行版：WPF 走**独立版本线**（`wpf-v*` tag 触发，2.x 起，与 Electron 的 1.5.x 解耦），Release
  流水线提供 **self-contained win-x64** zip（免装 .NET 运行时，命名 `WinShare.Panel-{version}-win-x64.zip`）；
  本机构建需 .NET 10 SDK（`global.json` 钉 10.0.100）
- 长路径 / PerMonitorV2 DPI / 兼容性声明见 `net/WinShare.App/app.manifest`

### 安装与运行 / Install & Run

```bash
# 1. 安装依赖 / Install dependencies
#    首次安装会下载 Electron 二进制，已通过 .npmrc 配置 npmmirror 镜像加速
pnpm install

# 2. 开发模式（HMR）/ Development mode —— 建议在【管理员终端】中运行
pnpm dev

# 3. 打包（三架构）/ Package —— 产物在 release/
pnpm build:win            # x86 + x64 + arm64 全打（逐架构单独打包，产物名带架构标识）
pnpm build:win:x64        # 只打某个架构（等价：pnpm build:win --arch arm64）
pnpm build               # 只做 electron-vite 构建（main + preload + renderer），不打包

# 4. 质量门禁 / Quality gates（提交前全跑，与 CI 同链）
pnpm typecheck      # 类型检查（含测试代码，noUnusedLocals/Parameters 收紧）
pnpm lint           # ESLint（flat config，--max-warnings=0）
pnpm format:check   # Prettier 风格检查
pnpm test           # vitest（Electron/TS 侧用例）
pnpm test:coverage  # 含覆盖率棘轮阈值
pnpm build:dotnet   # .NET / WPF 侧构建（net/WinShare.slnx）
pnpm test:dotnet    # .NET / WPF 侧测试（xUnit）

# 5. WPF 重构版（net/）—— 与 Electron 版并行维护，CI 里有独立门禁
dotnet build net/WinShare.slnx
dotnet test  net/WinShare.slnx
```

> `.NET` 侧构建在装有 Visual Studio 的 Windows 上不会踩 `MSB4126`：`net/WinShare.slnx`
> 已显式登记 `Any CPU` 与 `x64` 两个平台（装 VS 的机器普遍带 `Platform=x64` 环境变量），
> `global.json` 另把 SDK 固定在 10.0.x。

> **图标**：WPF 版与 Electron 版共用同一套图标（同源 `win-share-panel.png`）——
> exe 图标走 csproj `ApplicationIcon`（`resources/icon.ico`），窗口标题栏走内嵌的
> `resources/logo.png`，系统托盘走内嵌的 `resources/icon.ico`
> （`System.Drawing.Icon` 只接受 ICO，不接受 PNG）。加载逻辑见 `Shell/AppIcon.cs`。

### 下载哪个安装包 / Which build to download

| 架构标识 / Label | 适用系统 / Target OS | 安装包 / Installer |
|---|---|---|
| `x64` | 64 位 Windows 10 / 11（绝大多数机器） | `WinShare.Panel-<版本>-Setup-x64.exe` |
| `x86` | 32 位 Windows 10，或需要在 32 位进程下运行 | `WinShare.Panel-<版本>-Setup-x86.exe` |
| `arm64` | Windows on ARM（骁龙 X 系列 / Surface Pro X 等） | `WinShare.Panel-<版本>-Setup-arm64.exe` |

每个架构另有免安装的 `-portable-<架构>.exe`；MSI 只提供 `x86` 与 `x64`
（**arm64 没有 MSI**：electron-builder 25 内置的 WiX 不支持 arm64，会静默把 arm64 请求
打包成 x64 MSI，那等于给用户一个架构标识错误的安装包，故不提供）。
`release/SHA256SUMS.txt` 是全部安装包的 SHA-256 校验和。

> **架构标识是硬校验的**：`scripts/build-win.mjs` 在每个架构打包后读取解包主程序的 PE 头
> Machine 字段（0x014c=x86 / 0x8664=x64 / 0xaa64=arm64），不一致直接构建失败 ——
> 不会出现"文件名写 arm64、里面装 x64"的包。
>
> **x86 包在 64 位系统上会自动使用原生 64 位 PowerShell**（经 `Sysnative`）：
> 32 位 PowerShell 缺少 `Get-LocalUser`（本地用户页 / 账号体检）且 IIS 的 COM 组件未注册
> （FTP / WebDAV 站点管理），实测差异见 [electron/lib/nativePaths.ts](electron/lib/nativePaths.ts)。
> 应用启动时把"进程位宽 → 实际使用的 PowerShell"写进应用日志，可在「应用设置 → 日志」直接核对。

> **日志系统**：运行日志持久化于 `%APPDATA%\WinSharePanel\logs\app.log`（2MB×3 轮转），
> 渲染层错误/未捕获拒绝自动汇入；应用内查看：设置 →"应用日志"（复制/导出），
> 或托盘菜单"打开日志文件夹"；命令面板（Ctrl+K）亦有直达入口。

---

## 📂 目录结构 / Project Structure

```
win-share-panel/
├── docs/                       # 文档 / Documentation
│   ├── DEVELOPMENT.md          #   开发文档（架构/IPC/数据模型/安全/性能）/ Development doc
│   └── UI_DESIGN.md            #   UI 设计规范 / UI design spec
├── .github/workflows/          # CI/CD
│   └── release.yml             #   tag 触发自动构建并发布 Release
├── electron/                   # 主进程 / Main process
│   ├── main.ts                 #   入口（窗口/UAC/单实例锁/IPC/托盘/进程池生命周期）
│   ├── preload.ts              #   contextBridge 安全 API（多协议路由）
│   ├── ipc/                    #   IPC 路由 + 边界校验
│   ├── services/               #   业务服务（share/user/group/session/smb/nfs/ftp/webdav/preset/system）
│   │   └── protocol/           #   多协议适配器层 / Protocol adapter layer
│   │       ├── ProtocolAdapter.ts   # 统一接口
│   │       ├── registry.ts          # 协议路由
│   │       ├── detect.ts            # 协议能力探测
│   │       └── adapters/            # smb/nfs/ftp/webdav 适配器
│   ├── lib/                    #   powershell 执行器 + 进程池 / audit / errors
│   │   ├── powershell.ts       #     runPowerShell（池化 + 回退 execFile）
│   │   └── powershellPool.ts   #     常驻进程池 / Persistent PowerShell pool
│   └── types.ts
├── src/                        # 渲染进程 / Renderer (React)
│   ├── pages/                  #   Dashboard/Shares/Users/Sessions/Settings
│   ├── components/             #   Layout/TitleBar/各协议设置面板/详情抽屉/创建弹窗
│   ├── stores/                 #   Zustand（uiStore 等）
│   ├── hooks/                  #   useTickEffect 等
│   ├── utils/                  #   工具函数
│   ├── api.ts                  #   preload API 封装
│   └── types.ts
├── resources/                  # 静态资源 / Assets（logo.png / icon.ico）
├── vitest.config.ts            # 单元测试配置
├── electron-builder.yml        # 打包配置 / Packaging
├── electron.vite.config.ts     # electron-vite 配置
└── package.json
```

### 📚 完整文档 / Full Documentation

- **[docs/DEVELOPMENT.md](./docs/DEVELOPMENT.md)** — 项目概述、技术架构、多协议适配器、PowerShell 进程池、IPC 通道、数据模型、安全设计、性能优化、测试
- **[docs/UI_DESIGN.md](./docs/UI_DESIGN.md)** — 浅蓝调磨砂玻璃风格、色彩/造型/光影、组件规范、Electron 窗口风格化
- **[docs/COMPATIBILITY.md](./docs/COMPATIBILITY.md)** — 兼容性
- **[docs/powershell-process-pool-design.md](./docs/powershell-process-pool-design.md)** — PowerShell 常驻进程池设计
- **[docs/multi-protocol-nfs-ftp-webdav-plan.md](./docs/multi-protocol-nfs-ftp-webdav-plan.md)** — 多协议 NFS / FTP / WebDAV 方案
- **[docs/create-share-customization.md](./docs/create-share-customization.md)** — 共享自定义
- **[docs/protocol-server-config-customization.md](./docs/protocol-server-config-customization.md)** — 协议服务配置自定义
- **[docs/user-permission-enhancement.md](./docs/user-permission-enhancement.md)** — 用户权限增强
- **[docs/winshare-panel-stages-2-6.md](./docs/winshare-panel-stages-2-6.md)** — 阶段 2-6 计划
- **[docs/DATASOURCE-FINDING.md](./docs/DATASOURCE-FINDING.md)** / **[docs/ROOTCAUSE.md](./docs/ROOTCAUSE.md)** — 根因分析
- **[docs/audit/](./docs/audit/)** — 审计与待办
- **[CHANGELOG.md](./CHANGELOG.md)** — 版本变更记录

---

## 📦 打包与发布 / Packaging & Release

### 安装包与便携版 / Installer & Portable

```bash
# 生成 Windows NSIS 安装包 + 便携版 exe
pnpm build:win
```

打包配置见 [electron-builder.yml](./electron-builder.yml)：

- **NSIS 安装包**：含 UAC 提权（`requireAdministrator`）、开始菜单/桌面快捷方式
- **便携版 / Portable**：免安装单 exe，支持 U 盘运行（满足 USB 携带场景）
- **图标**：统一使用仓库根目录 `win-share-panel.png` —— `resources/icon.ico`（Windows 应用/安装包图标）与 `resources/logo.png`（标题栏/托盘/favicon）均由它生成
- **资源打包**：`resources/` 通过 `extraResources` 包含进最终产物

### 自动发布 / Automated Release

推送 `v*` 标签即触发 [`.github/workflows/release.yml`](./.github/workflows/release.yml)：

```bash
git tag v1.0.0 && git push origin v1.0.0   # 触发 CI 构建 + 自动发布 GitHub Release
```

CI 在 `windows-latest` 上执行：`pnpm install` → `pnpm typecheck` → `pnpm build:win` → 上传 `release/*.exe` + `latest.yml` 到 Release。

### 自动更新 / Auto Update

按 [DEVELOPMENT.md](./docs/DEVELOPMENT.md) 规划，将集成 `electron-updater` 实现自动更新（v1.1 规划中）。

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
6. **PowerShell 失效排查（v1.4.0）**：若装完应用后所有功能全瘫、日志里全是 `0x80070003` / `ENOENT`，
   多半是这台机器的 `powershell.exe` 被精简工具删了或被杀软/AppLocker 拦截。应用启动时会
   自动探测并把结果写进 `app.log`（`[psRuntime]` 前缀）；渲染层「服务配置 → 系统环境」卡也会
   显示"PowerShell 缺失"红色标签，点「诊断」按钮即可拿到可执行修复建议（`sfc /scannow` /
   杀软白名单 / 以管理员运行）。详见 [`docs/DEVELOPMENT.md` §11.8](./docs/DEVELOPMENT.md)
7. **安装器注册项（v1.4.0）**：NSIS 安装包会写入 ① 控制面板"程序和功能"条目（ARP）
   ② 登录快速启动（`HKCU\...\Run\WinSharePanel`，静默自启）③ Windows 服务预留标记
   （`HKLM\Software\WinSharePanel\ServicePending`，本版本不创建服务本体）；系统 PATH 条目
   **不**默认写，改由应用内"一键注册"入口写入用户级 `HKCU\Environment\Path`（卸载时由
   卸载器提示手动清理）

### English

1. **UAC**: Admin required for SMB/NFS cmdlets and IIS FTP/WebDAV config; non-admin triggers UAC prompt
2. **Proxy**: If GitHub push reset, inject proxy via `git -c http.proxy=... push`
3. **Mirror**: `.npmrc` uses npmmirror.com for Electron binary acceleration
4. **PowerShell**: Invoked with `-NoProfile -EncodedCommand`, independent of system profile; a persistent pool reuses workers via a stdin/stdout marker protocol
5. **Destructive ops**: All writes require secondary confirmation; system shares (ADMIN$/IPC$/C$) and built-in users/groups are protected
6. **PowerShell failure triage (v1.4.0)**: if after install every feature is broken and the log is full of `0x80070003` / `ENOENT`,
   the machine's `powershell.exe` was most likely removed by a system "optimizer" or blocked by an AV/AppLocker.
   The app probes on startup and records the result to `app.log` (`[psRuntime]` prefix); the
   "System Environment" card on the service-configuration page shows a red "PowerShell missing" tag,
   and clicking "Diagnose" yields actionable fix suggestions (`sfc /scannow` / AV allow-list /
   run as admin). See [`docs/DEVELOPMENT.md` §11.8](./docs/DEVELOPMENT.md)
7. **Installer registration items (v1.4.0)**: the NSIS installer writes ① a Control Panel "Programs
   and Features" (ARP) entry ② a quick-launch login item (`HKCU\...\Run\WinSharePanel`, silent auto-start)
   ③ a Windows-service reservation marker (`HKLM\Software\WinSharePanel\ServicePending`, no service body
   created in this version); the system PATH entry is **not** written by default — instead a
   "one-click register" entry inside the app writes to the user-level `HKCU\Environment\Path`
   (the uninstaller prompts the user to clean it up manually)

---

## 📄 License

[MIT](./LICENSE) © WinShare Panel

---

<div align="center">

**📚 详细文档见 [`docs/`](./docs) · 详见 / See [`DEVELOPMENT.md`](./docs/DEVELOPMENT.md) · [`CHANGELOG.md`](./CHANGELOG.md)**

</div>
