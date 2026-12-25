# 安全策略 / Security Policy

## 支持的版本

| 版本线 | 当前支持版本 | 状态 |
|---|---|---|
| WPF/.NET（主线） | `2.3.x` | ✅ 接受安全报告与修复 |
| Electron | `1.5.x` | ✅ 接受安全报告与修复 |
| 更早版本 | `< 2.3.0` / `< 1.5.0` | ❌ 不再维护，请升级 |

## 报告漏洞

请**不要**通过公开 Issue 报告安全问题。请使用 GitHub 的私密漏洞报告：

- <https://github.com/Hermitweb/win-share-panel/security/advisories/new>

（仓库 Security 页面 → Report a vulnerability。若当前仓库设置未开启私密报告，请先通过
GitHub 联系维护者后再提交。）

报告中建议包含：

- 受影响的版本线与版本号（WPF `2.3.x` 或 Electron `1.5.x`）
- 复现步骤 / PoC（如有）
- 影响范围（权限提升、命令注入、任意文件读写、信息泄露等）
- 建议的修复方向（可选）

请避免在报告中附带真实凭据或用户敏感数据。

## 安全模型与边界

WinShare Panel 是**本机管理员工具**，按设计需要管理员权限来管理 SMB/NFS/FTP/WebDAV 与
本地用户/组。我们的安全目标是：**在已授予的管理员权限前提下，不因输入或外部数据引入额外
的注入、越权或持久化风险**。

已实施的主要加固：

- **命令注入防护**：PowerShell 调用经 `-NoProfile -NonInteractive -ExecutionPolicy Bypass
  -EncodedCommand`；动态值通过 `psBool` / `psNumber` / `psEnum` 运行时校验，避免字符串拼接
- **边界校验**：IPC 与 WPF 服务入口对协议名、共享名、路径等做运行时校验
- **Electron 隔离**：`contextIsolation: true`、`nodeIntegration: false`、`sandbox`、单实例锁
- **WPF 进程与清单**：`asInvoker` 清单 + 应用内 UAC 重启路径；单实例
- **事务补偿**：权限设置备份→应用→失败回滚；创建共享失败时清理孤儿共享/站点
- **危险操作保护**：写操作二次确认；系统特殊共享（ADMIN$/IPC$/C$）与内置用户/组受保护
- **更新机制**：仅检查更新并提示，不静默下载或自动安装
- **审计与日志**：关键操作写审计日志（轮转上限 5MB×10）；日志不含密码/令牌

## 不在范围内

- 需要本机管理员权限才能触发的、仅影响操作者自身机器的自损行为
- 依赖已停止维护的 Windows 版本（如 Windows 7 / 8.1）的问题
- 第三方依赖的上游问题（请同时向上游报告；我们会跟进升级）
- 社会工程学或物理接触攻击

## 使用建议

- 仅从官方 GitHub Releases 下载安装包，并核对 `SHA256SUMS*.txt`
- 生产文件服务器建议搭配防火墙白名单、SMB 加密/签名、最小共享权限与强口令
- 管理账号不要复用个人口令；开启账号安全体检并定期查看「需要关注」告警
- 日志目录：`%APPDATA%\WinSharePanel\logs\`（排查问题时请先脱敏再分享）
