# 贡献指南 / Contributing

感谢你关注 WinShare Panel！本文说明本地开发、质量门禁、提交规范与发版流程。

## 开发环境

- **Windows 10 / 11**（依赖 SMB/NFS PowerShell cmdlet 与 IIS FTP/WebDAV）
- **Node.js** `>=20`（vite 7 要求 `^20.19` 或 `>=22.12`）
- **pnpm** `9.x`（`package.json` 的 `packageManager: pnpm@9.12.0` 为唯一真相源）
- **.NET SDK 10**（`global.json` 固定 10.0.x；仅 WPF 线需要）
- 验证共享写操作时请使用**管理员终端**；普通终端下 PowerShell 权限不足

```bash
git clone https://github.com/Hermitweb/win-share-panel.git
cd win-share-panel
pnpm install
```

## 项目结构速览

| 路径 | 说明 |
|---|---|
| `electron/` | Electron 主进程、IPC、服务层、多协议适配器、PowerShell 进程池 |
| `src/` | Electron 渲染进程（React 19 + Ant Design 6 + Tailwind） |
| `net/WinShare.App/` | WPF/.NET 10 主线壳（Shell / Views / ViewModels / installer） |
| `net/WinShare.Core/` | 核心服务与 PowerShell 执行/进程池 |
| `net/*.Tests/` | xUnit 测试（App 386 + Core 358） |
| `docs/` | 文档；入口见 [docs/README.md](docs/README.md) |
| `.github/workflows/` | CI（`ci.yml`）与双版本线 Release（`release.yml`） |

## 质量门禁（与 CI 同链）

提交前请在仓库根目录运行：

```bash
# TS / Electron 侧
pnpm typecheck       # tsc --noEmit（含测试代码）
pnpm lint            # ESLint flat config，--max-warnings=0
pnpm format:check    # Prettier 风格检查
pnpm test            # Vitest 763 例
pnpm test:coverage   # 含覆盖率棘轮阈值（CI 使用）

# .NET / WPF 侧
dotnet build net/WinShare.slnx --nologo
dotnet test  net/WinShare.slnx --no-build --nologo
```

注意事项：

- **build 与 test 必须使用同一条 slnx 命令**，否则可能落在不同产物目录（`bin\Debug` vs
  `bin\x64\Debug`），`--no-build` 会跑旧 dll 导致新增用例被静默跳过。
- 测试中**不要**使用 `.Wait()` / `.GetAwaiter().GetResult()` 等同步阻塞（xUnit1031）；
  改为 `async Task` + `await`。集合大小断言使用 `Assert.Single` / `Assert.Empty`（xUnit2013）。
- C# 开启 `<Nullable>enable</Nullable>`；新增代码不应引入新的可空性/未 await 警告。
- 格式化：TypeScript/TSX 走 Prettier（配置见 `.prettierrc`）；Markdown 与 `docs/` 不在 Prettier 范围。
- 提交前请确认 `git status` 中没有误入本机临时产物（`.repro/`、`release/`、`out/` 已被忽略）。

## 提交规范

采用约定式提交前缀，scope 可选（如 `fix(ui)`、`fix(net)`）：

| 前缀 | 含义 |
|---|---|
| `feat` | 新功能 |
| `fix` | 缺陷修复 |
| `docs` | 文档 / README / CHANGELOG |
| `test` | 测试补充或修正 |
| `refactor` | 不改变行为的重构 |
| `chore` | 依赖、构建、发布、杂项 |

提交说明建议同时写清「现象 / 根因 / 修法」，涉及行为变化时同步更新 `CHANGELOG.md`。

## 分支与 PR

1. 从 `main` 切出特性分支（如 `fix/nfs-session-null-adapters`）
2. 保持改动聚焦；行为变化附带测试；界面变化附带截图（浅色、真实数据）
3. 在 PR 描述中说明改动动机、验证命令与结果（列出实际运行的测试与数量）
4. 确保 CI 的 `quality`（TS）与 `dotnet` 两个 job 全绿

## 发版流程

两条版本线独立，互不混用版本号：

### WPF/.NET 线（2.x，主线）

1. 更新 `net/WinShare.App/WinShare.App.csproj` 的 `<Version>`
2. 在 `CHANGELOG.md` 添加版本条目（如 `## [WPF 2.3.2] - YYYY-MM-DD`）
3. 提交后打标签并推送：

   ```bash
   git tag wpf-v2.3.2
   git push origin wpf-v2.3.2
   ```

4. `release.yml` 的 `wpf-release` job 在 x64/x86/arm64 矩阵上构建 zip、单文件 portable 与
   Inno Setup 安装包，并上传 `SHA256SUMS-<arch>.txt` 到 GitHub Release

### Electron 线（1.x）

1. 更新 `package.json` 的 `version`
2. 在 `CHANGELOG.md` 添加版本条目
3. 提交后打 `v*` 标签：

   ```bash
   git tag v1.5.4
   git push origin v1.5.4
   ```

4. `release.yml` 的 `release` job 运行 `pnpm typecheck` → `pnpm build:win` 并上传三架构产物

> 发版前请先确认 `main` 上 CI 为绿。Release 资产必须与标签版本号一致。

## 安全相关

- 不要在 Issue、PR、日志或文档中粘贴密钥、访问令牌、真实密码
- 发现安全漏洞请按 [SECURITY.md](SECURITY.md) 私下报告，不要直接开公开 Issue
- 涉及 PowerShell 命令拼接的改动必须使用现有的 `psBool` / `psNumber` / `psEnum` 校验或
  `-EncodedCommand` 编码，禁止直接字符串拼接用户输入
