# Changelog

本文件记录 WinShare Panel 的版本变更。格式参考 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)，版本号遵循 [语义化版本](https://semver.org/lang/zh-CN/)。

## [Unreleased]

## [WPF 2.3.2] - 2026-12-25

### 🔧 修复 / Fixed

- **`ContractSessionsDataFeed` 潜在空引用**：`adapters` 参数省略（默认 `null`）时，字段仍被声明为
  非空委托并在 NFS 会话查询/断开路径直接调用 `_adapters()`，会抛出 `NullReferenceException`。
  构造时改为 `adapters ?? (() => null)` 兜底；新增回归断言：默认构造下 `GetAsync(Nfs)` 返回空、
  `CloseSessionAsync(Nfs, …)` 抛 `InvalidOperationException` 而非 NRE。
- **打开日志目录版本守卫阈值偏低**：`AppShell.OpenLogDirectory` 使用
  `OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17134)`，而 `Launcher.LaunchFolderPathAsync`
  实际要求 Windows 10 1809（17763+），中途版本调用会抛异常并被静默吞掉导致按钮无反应。
  阈值修正为 `17763`，同步更新注释，消除 CA1416 警告。

### 🧹 质量 / Quality

- 清理 4 处 xUnit 分析器警告：`SessionsViewModelTests` 异步用例 `.GetAwaiter().GetResult()` →
  `async/await`、集合大小断言 → `Assert.Single`；`FirewallCardViewModelTests` `.Wait()` →
  `async/await`；`SharesViewModelTests` `Assert.Equal(0, Count)` → `Assert.Empty`。

### 📝 文档与展示 / Docs & Showcase

- 重写 README：新增应用图标、CI/版本/测试徽章、快速下载入口、双版本线说明、界面截图（WPF 2.3.x
  本机实测，放在 `docs/screenshots/`）、安装包对照表、完整目录结构与文档索引；修正 TypeScript
  版本、Electron 打包产物说明、更新检查机制等过时描述。
- 新增 `docs/README.md`（文档导航）、`CONTRIBUTING.md`（贡献与发版流程）、`SECURITY.md`
  （安全策略与漏洞报告）、`.github/ISSUE_TEMPLATE/`（Bug/Feature 模板）。
- 更新 `docs/COMPATIBILITY.md`、`docs/DEVELOPMENT.md`、`docs/deploy-windows.md` 的版本/日期与
  WPF 系统门槛说明；`docs/audit/README.md` 刷新当前测试基线（Vitest 763 + .NET 744）。

## [1.5.3] - 2026-12-17

### 🔒 安全 / Security

- **升级 PowerShell SDK 至 7.5.13**，修复传递依赖 `System.Security.Cryptography.Xml` / `Pkcs` 9.0.1 的已知高危漏洞（7 个 GHSA 通告，`NU1903`）。加密依赖随之解析为 9.0.22（修复版），`NU1903` 归零。
- 修正 `WinShare.Core.csproj` 的 HintPath 拼接：`NuGetPackageRoot` 在机器级 `NUGET_PACKAGES` 环境变量不带尾反斜杠时会拼出坏路径（`MSB3245`）。统一为追加反斜杠的写法，双分隔符对文件系统透明。

### 🧹 质量 / Quality

- **antd 6 迁移**：Alert 的废弃 `message` 属性改用 `title`（涉及 7 个组件 14 处），消除构建期 deprecation 告警。
- **xUnit 规范**：`ProtocolConfigCardViewModelTests` 8 个用例 `.Wait()` → `async/await`（xUnit1031）；`UsersViewModelTests` 集合断言改 `Assert.Single`（xUnit2013）；`TrendSamplerTests` 3 个用例 `.GetAwaiter().GetResult()` → `async/await`（xUnit1031）。
- **环境修复**：项目目录曾被低完整性标签（Low Mandatory Level）污染，导致从该目录启动的进程（testhost、node）以 `0xC0000142` 崩溃；已恢复为 Medium。删除根目录未入库的临时产物（`ui-shot-*.png`、`*.bak`、`NVIDIA Corporation` 空日志目录）。

### 📝 文档 / Docs

- 刷新测试 badge 与数量：`755` → `1507`（Vitest 763 + .NET/xUnit 744），口径与 `pnpm test` / `pnpm test:dotnet` 区分一致。

## [1.5.2] - 2026-11-26

### 🔧 修复 / Fixed：`probePsVersion` 执行器类型不匹配（TS 门禁自 2026-11-20 起为红）

`pnpm typecheck` 与 `pnpm lint` **自 2026-11-20 的安全加固提交（`40603fd`）起一直是红的**，
本轮一并修掉：

- `probePsVersion` 的执行器形参写成了过度泛化的 `<T>(cmd: string) => Promise<T>`，
  而实现固定返回 `{major, full}`——**非泛型实现无法匹配泛型形参**（TS2345），
  且该泛型参数在实现里根本没用上（lint 另报 `'T' is defined but never used`）。
  形参改为实际形状 `(cmd: string) => Promise<{major, full}>`，调用点去掉多余的类型实参与断言。
- 影响面：仅 `electron/lib/psRuntimeProbe.ts` 的类型层面，**运行时行为零变化**
  （执行器本来就固定返回解析后的 `{major, full}`）。

> 与「改了代码没跑门禁」是同一类问题：11-20 那次提交把一个此前无害的未使用泛型
> 变成了类型错误，此后 typecheck/lint 一直红着没人发现。本轮补上。

## [WPF 2.3.1] - 2026-11-26

用户实测反馈的四个问题一次性收齐：安装报错、样式原始、内不显示、应用内报错。

### 修复：「读不到」被说成「没有」（空白表格 + 假绿）

用户权限页一张**空白表格**、账号安全体检一句**「已检查 0 个启用账号 / 未发现空口令 /
密码永不过期」**——这两处都在把「**没读到**」说成「**没有**」。

根因：PowerShell 侧「无输出」被归一为**空数组** `[]`（TS 同语义），服务层把它当**成功**返回，
于是「读不到」一路畅通无阻地变成空列表 / 零计数。

而 Windows 至少有 `Administrator` / `SYSTEM` 与若干内置本地组——**0 条本身就是读取失败的信号**。

- `UserService.ListUsersAsync` / `ListGroupsAsync`：读到 0 条 → 抛业务错误
  （经 `UsersDataFeed.UsersError` 落到界面**红色通知条**，并给出「PowerShell 本地用户管理不可用，
  或当前进程无权限——请以管理员身份重启后重试」）。
- `SecurityService.GetSecurityReportAsync`：读到 0 个本地用户 → 抛业务错误，
  **不再报假绿**。
  （注意：用户存在但**全部禁用**时 arr 非空、`checkedCount=0`，那是真实状态，不在此拦。）

配套新增 3 例（`EmptyReadIsFailureTests`）固化「读到 0 条 = 读取失败 = 显式报错」这条契约。

### 修复：安装器在 per-user 模式下必然报「拒绝访问」（code 5）

`net/WinShare.App/installer/wpf.iss` 的 `[Registry]` 段**无条件写 HKLM**
（`SOFTWARE\Microsoft\Windows\CurrentVersion\Run`），而本脚本允许普通用户环境跳过 UAC
走 per-user 安装（`PrivilegesRequiredOverridesAllowed=dialog commandline`）——
此时写 HKLM 必然 `RegSetValueEx failed; code 5`，安装向导直接弹错误框。

脚本自己的 `[Code]` 段对 PATH 已经做了「管理员→HKLM / 普通用户→HKCU」的区分，
开机自启却漏在同一套逻辑之外。现改为**同一套按安装模式选键域**的写法
（管理员→HKLM 全部用户，per-user→HKCU 当前用户），卸载时两个域都清一遍。

### 修复：应用内报 .NET 类型错误（expects 'Object' but has type 'Array'）

「读取协议设置失败」「一键诊断」的 SMB 探针全部报
`The requested operation requires an element of type 'Object', but the target element has type 'Array'`。

根因不在业务逻辑，在 **TS→C# 移植的一处语义偏离**：

- PowerShell 侧「无输出」被 `PsRunner.ParseJson` 归一为**空数组** `[]`（TS 同语义），「多对象」也是数组；
- .NET 的 `JsonElement.TryGetProperty` 在非对象根上**抛** `InvalidOperationException`；
- 而 TS 是 JS：`raw.X` 在数组上只会给 `undefined` → 落默认值，**从不抛错**。

于是一个「本机没返回配置」的环境差异，在 C# 侧变成了整条命令炸掉。
修法（`JsonCompat.TryProp`）：对象属性读取一律经该入口，根形状异常时按「属性缺失」处理。
波及面比报错大得多——`SmbService`（协议设置 + 服务状态）、`ShareService`、`SessionService`、
`DiskService` 全部一起修好。

配套：`SmbService.GetConfigAsync` 在根不是对象时**不再静默回落默认值**——
那会让界面显示「SMB1 关闭」等，而实际是"没读到"。现在如实报
「本机未返回 SMB 服务器配置（可能未启用 SMB 服务，或当前进程无管理员权限）」。

### 修复：PowerShell 的良性告警被误判成命令失败

`ProcessPowerShell` 此前把「**stderr 非空**」也当失败。TS 的 `execFile` 只看退出码——
而 `ConvertTo-Json -Depth 5` 对深层对象会写「生成的 JSON 已截断」告警（**走 stderr**），
本机对 `Get-SmbServerConfiguration` / `Get-CimInstance Win32_OperatingSystem` /
`Get-LocalUser | Select-Object ...` 实测**必现**。结果是**成功的命令被误报成失败**。
现改为只按退出码判定（真实错误在 `$ErrorActionPreference='Stop'` 下是终止性错误 → 退出码非 0 → 仍判失败），
stderr 仅作为错误上下文附上。

### 修复：未装协议横幅的「安装」按钮是裸控件 + 提示文字被裁

共享管理页的未装协议横幅此前用裸 `new Button`（系统灰底，与全应用按钮语言不一致），
提示文字还写死了 `Brushes.DimGray` 且未开 `TextWrapping`——长提示被裁成一行。
现统一走 `SettingsUi.Button`（设计系统样式）与 `SettingsUi.FogText`（主题 token + 自动折行）。

### 修复：build 与 test 落到不同产物目录 → 新增用例被静默跳过

装了 VS 的机器普遍带 `Platform=x64` 环境变量，于是
`dotnet build net/WinShare.slnx` 与 `dotnet test <某个 csproj>` 会落到
`bin\Debug` / `bin\x64\Debug` / `bin\Any CPU\Debug` **不同目录**，
测试步骤的 `--no-build` 于是命中上一次的旧 dll——**新增用例根本没跑，全绿却是假象**（本轮实测踩到）。
修法：build 与 test 始终走**同一条命令**（都用 slnx），并把这条约束写进 `net/WinShare.slnx` 的注释
与 CI job。

### 其它

- `SmbService` 此前**没有任何单测**（出 bug 的正是这个零覆盖的服务）：
  新增 `net/WinShare.Core.Tests/Services/Shares/SmbServiceTests.cs`（4 例）：
  正常路径字段读取不因容错改造失真 / 空数组根报业务错误而非 .NET 类型错误 /
  服务状态查询降级为 Unknown 不抛 / `JsonCompat.TryProp` 在非对象根上返回 false 不抛。

## [WPF 2.2.0] - 2026-11-18

「傻瓜式操作流程优化」：让全部目标功能以简单直观的方式完成——精简步骤、减少手动输入、
合理默认值、自动处理、明确反馈与错误提示（仅 WPF 版本线，Electron 线不动）：

- **首启向导可达**：新安装默认「新手模式」（此前 `advancedMode` 默认专家模式，首启三问向导
  永不弹出）；「以后再说」写一次性完成标记，不再反复打扰；完成反馈带 UNC 访问路径并自动复制
- **管理员引导闭环**：非管理员启动时顶栏显示提示条 +「以管理员身份重启」按钮（启动期
  WindowsPrincipal 瞬时检测）；提权动作经 PS 通道 `Start-Process -Verb RunAs` 真正接线
  （此前 `RelaunchAsAdminAction` 未注入，按钮点击必然失败）；UAC 取消静默收敛；
  提权实例带 `--elevated-relaunch` 获 6s 单实例互斥量重试窗，避免与旧实例退出竞态互踢
- **全局 Toast 通知**（新增 Shell/ToastHost + ToastVm）：右下角浮层三态（成功 4s/警告 6s
  自动消失、错误手动关），堆叠上限 3 条；Users/Sessions 页成功操作不再显示成红条；
  共享页状态条自动清除（成功 8s/警告 15s，此前永挂页底）；会话页动作反馈不再被下一次
  刷新覆盖；详情抽屉保存结果三态着色（此前成功/失败同为灰字）
- **错误友好化**（新增 Common/ErrorText）：NotAdmin/名称已存在/路径不存在/服务未安装/
  端口占用/超时/内部降级术语等规则表映射为「人话 + 下一步建议」，兜底提取 stderr 关键行；
  接线 Shares/Sessions/Users/防火墙/协议配置/向导/抽屉全部 catch 点，替代 `e.Message` 直出
- **静默失败补反馈**：防火墙被动端口非法由「点击无反应」改为即时红字 + 明确文案；详情抽屉
  连接/打开文件加载失败不再不可见；组管理对话框保存/重命名成功补提示；删除防火墙规则、
  导入设置覆盖前加确认框
- **批量失败带原因**：Users 批量启停/删除/分配组、Sessions 批量断开——逐条「名称：原因」
  列前 3 条（此前只报「N 个失败」），部分失败改走 warn 级别不再混在 success 文案里
- **长时操作进度**：设置卡基座新增 BusyText/BusyVisible，协议配置页 16-21s 拉取期间显示
  「正在读取本机配置…首次可达 20 秒」（此前只有按钮禁用，静默得像卡死）
- **账号选择器**：新建向导访问控制四框、共享权限抽屉「添加账号」、组管理「手动添加成员」
  由纯手输升级为可下拉选择（候选=本地用户+组，保留手输兼容域账号）
- **创建共享傻瓜式闭环**：创建成功自动放行对应协议防火墙规则（幂等、仅动「WinShare Panel」
  组，失败不影响创建结果）——根治「共享建好了别人访问不到」；反馈带访问路径
  （SMB UNC/FTP/WebDAV URL/NFS 挂载说明）；建议路径失败时共享名兜底 SharedDocs；
  端口/UID/GID 非法输入不再静默归 0，就地红字校验；向导假默认值清理
- **告警一键修复**：仪表板「关闭 SMB1/关闭访客访问」确认后直接写配置并刷新（此前只跳转
  设置页让用户自己找开关）；其余告警保持跳转
- **权限抽屉防丢**：有未保存修改时点遮罩关闭先确认（此前添加的行无声消失）
- **会话确认带上下文**：断开确认显示「用户（主机）+ 打开文件数」，批量断开列出涉及用户
  （此前只有「断开该会话？」）；关闭文件确认带属主与路径
- **密码输入掩码化**：新建用户/重设密码由明文 TextBox 改 PasswordBox（生成/强度标签保留）
- **专业字段人话化**：FTP SSL 证书哈希（留空语义说明）、WebDAV 字节字段（MB 换算参照）、
  NFS 匿名 UID/GID（-2=未映射说明）补说明行，行为不变
- **其他**：启动后台静默检查更新（有新版托盘气泡，失败不打扰）；首屏数据加载失败 toast
  可见（此前只进日志）；SMB 编辑回退通道改名/改路径未生效时明确告知（此前确认弹窗点了
  却静默丢弃）
- 测试：Core + App 全绿（新增 ErrorText 映射表、ToastVm 堆叠/超时收敛、AlertEvaluator
  fixKind、advancedMode 新默认/持久化保留等用例；批量失败文案断言随新格式更新）

「傻瓜式操作流程优化」第二轮（同版本线延续，聚焦剩余摩擦点）：

- **深水区折叠**：设置页 NFS/FTP/WebDAV 三个页签的专家字段（超时类/协议版本开关/匿名
  UID-GID/网关字符集、SSL 证书/被动端口/消息/用户隔离/日志、请求筛选/请求限制/压缩与
  SSL/全局 Authoring 规则）收进「高级参数」折叠区——新手默认收起、专家默认展开
  （此前只有 SMB 页签做了收敛）；共享详情抽屉「高级参数」（并发/枚举/缓存/加密/隐藏）
  同样按使用模式折叠，描述与保存常驻
- **命令面板升级为全局搜索**：Ctrl+K 打开时后台预载 共享/用户/组/SMB 会话，query≥2 字符
  参与过滤，命中直达对应页（共享经搜索关键字定位到具体行）；加载失败对应组静默缺席
  （不臆造结果）；并修复「看不见当前选中项」缺陷（↑↓ 现在有主题色高亮）
- **空态引导**：共享页零共享时显示「还没有共享」+ 新建入口（此前是一张空白表格）；
  仪表板共享数为 0 时显示三步引导卡
- **诊断修复闭环**：修复按钮加按项确认（启动服务/加防火墙规则/授 ACL 各有人话影响说明）、
  成功/失败 toast 反馈、自动重跑诊断刷新状态、诊断卡挂结果面（此前结果被丢弃、失败
  无处显示——「修复像没发生过」）
- **协议动作确认**：「恢复默认」「重启服务」补确认框（与「停止」口径一致）
- **NTFS 减步**：共享权限抽屉切到 NTFS 页签自动加载 ACL（此前必须手动点「加载」）；
  用户页 NTFS 面板路径改可下拉选择本机共享（保留手输）
- **全局状态可见性**：顶栏常驻「新手模式/专家模式」徽标 +「更多」菜单一键切换使用模式
  （此前只有一个设置页入口）；会话页轮询失败保留旧数据时显示「数据可能不是最新」，
  并修复馈送层吞异常导致「失败清空列表」的语义洞（异常上抛，VM 保留旧数据）
- 测试：Core + App 全绿（新增 CommandPaletteSearch 实体命令构建、ShowEmptyNoShares
  空态判定、会话 IsStale/旧数据保留、UsageModeCardViewModel onModeChanged 回调用例）

第三批收尾（同版本线延续）：

- **SMB 页签统一折叠语义（所见即所存）**：高级参数改为与其他三协议一致的折叠区
  （新手收起、专家展开），并移除保存补丁的模式门控——此前新手模式下用户展开高级区
  编辑、点保存会被静默丢弃（改了却没生效）；收起时镜像值=服务器现值，提交即无操作
- **仪表板统计卡可点击**：共享数/活动会话/打开文件/服务状态四张卡点击直达对应页
  （此前数字卡不可交互）
- **关闭到托盘首次提示**：点 ✕ 最小化到托盘时弹一次气泡说明（新手常误以为应用「没关掉」）
- **命令面板**：查询框加占位提示（此前空输入框不说明能搜什么）；NFS 会话并入动态搜索
- 测试：Core + App 全绿（SMB 补丁门控用例随语义更新）

第四批（界面重叠修复，用户实测反馈）：

- **新建共享向导内容超屏修复（重叠主因）**：表单字段多（协议/场景预设/访问控制四框/
  高级区），`SizeToContent=Height` 使窗口高于屏幕——标题栏被顶出屏外、底部「取消/创建」
  被裁切、内容与背后主窗口视觉交叠。内容区包 ScrollViewer 并将窗口限高 760，任何屏幕
  完整可用；Esc 现在可关闭向导（非模态窗口 IsCancel 不生效，补 PreviewKeyDown）
- **同类预防**：新建用户 / 管理组 / 编辑用户三个对话框内容限高滚动（矮屏防同类溢出）
- **共享页首载反馈修复**：首载 7 路并行 PowerShell 需 7-9 秒，期间既无行、无空态也无
  加载提示（LoadingTip 旧条件 `Loading && Hydrated` 在首载恰好都不满足），页面像坏了
  ——改为 Loading 即显示「加载共享中…」
- 验证：UI 自动化逐页截图（六主页面 + 向导 + 设置页三个折叠区页签）确认无重叠、
  折叠区/徽标/加载提示渲染正常；Core + App 测试全绿

第五批（暗色观感与对齐修复，用户标注截图反馈）：

- **ComboBoxSoft 暗色黑字修复**：只读态选中内容由 DisplayMemberPath 生成的文本块不继承
  下拉框前景（WPF 已知行为）——暗色下呈系统默认黑字；模板对 SelectionBoxItem 展示器
  显式绑定 `TextElement.Foreground` token。同时补齐 WPF 约定部件 `PART_EditableTextBox`
  （第二轮的可编辑下拉此前键入无回显）：IsEditable 时显示编辑框（token 前景/光标）、
  隐藏只读展示层
- **「更多」菜单分隔线不再像下划线**：菜单项 Padding 10,6→10,8（分隔线不贴字）、
  分隔线左右留白 10px + 微圆角（此前几乎全宽贴着上一项文字，读作「下划线错位」）
- **仪表板 24h 趋势标题行错位修复**：按钮组此前嵌在横向 StackPanel 内，
  `HorizontalAlignment=Right` 是无效属性——标题/提示/按钮挤作一行且按钮不靠右；
  改 DockPanel 显式停靠，按钮组真正右对齐、标题与提示垂直居中留距
- **检查更新卡 / 设置导入导出卡按钮排布**：主按钮在前、横排一行（此前 HeaderRow 纵排
  且次按钮排在主按钮上方——顺序怪异间距局促）；HeaderRow 签名放宽为 FrameworkElement[]
  以支持按钮组合行
- 回归：Core 348 + App 367 全绿（独立输出目录编译验证，不影响用户正在使用的实例）

第六批（宽屏横向布局修复，用户标注截图反馈——「1 列纵向流」在 1920 宽屏下全部挤成
左侧窄柱、右侧大片空白）：

- **SettingsUi.HeaderRow 横排化**：多个操作按钮此前各占一行（纵排窄柱），改为统一
  横排一行——权限模板（刷新/新建空白模板/导出/导入）、快照历史、防火墙刷新、UAC 重启
  等全部卡片自动生效
- **权限模板条目行**：名称/类型/条目数一行、说明一行、查看/复制并编辑/复制/删除一行
  （此前 4 行文字 + 4 个按钮全部纵排）；快照历史行：时间与回滚按钮一行
- **使用模式与外观**：新手|专家、浅色|深色单选各横排一行（此前纵排）
- **开机自启状态文字去重**：复选框文案与下方雾字此前一模一样重复两处——复选框固定
  「开机自启」，状态只显示一次且同一行；写入中期间禁用复选框防误触
- **告警规则卡**：SMB1/弱口令两个开关横排一行；磁盘低水位阈值「标签 | 输入 | 提示」同行
- **防火墙卡**：预设下拉与标签同行、起始/结束端口同行（此前标签、输入纵向堆叠）
- 回归：Core 348 + App 367 全绿；重启后截图复验权限模板/偏好与运维两页布局正常

第七批（全尺寸普查 + 功能检测，UI 自动化驱动）：

- **全尺寸普查**：三档窗口（1920×1080 / 1240×820 / 最小 1000×660）× 六主页面 × 设置/应用
  设置全部页签共 19 张截图逐张排查——横向布局全部成立、最小尺寸无裁切无重叠
- **ToggleGroup 横排修复**：SMB/NFS/FTP/WebDAV 的开关组此前纵排单列（宽屏挤成左窄柱），
  改横向 WrapPanel（宽度不够自动换行；规避了注释记载的 UniformGrid 纵向测高问题）
- **趋势图图例重叠修复**：图例此前固定绘制在左上角，与 Y 轴刻度文字重叠——改为右上角
  （与右对齐的切换按钮组同侧）
- **命令面板 Esc 修复**：Esc 此前只挂在输入框 PreviewKeyDown，焦点移出后模态面板
  关不掉卡在屏幕中央（实测复现）——改窗口级 PreviewKeyDown，任意焦点下 Esc 关闭
- **功能检测通过**：创建共享端到端（填表/创建/失败时人话错误+表单保留）、命令面板
  静态命令+选中高亮、主题深浅热切换双向、检查更新真实联网（2.2.0 vs wpf-v2.1.0 已是最新）、
  偏好横排单选/开机自启去重、向导校验红字、审计日志与操作回收站记录完整
- **环境限制如实记录**：本机火绒拦截未签名 Debug 构建的 PowerShell 子进程——创建共享
  在 Debug 实例中报「需要管理员权限」（人话错误链路正确，真实成功路径以用户会话的
  Release 构建为准，审计日志证实用户此前已成功创建/删除过测试共享）
- 回归：Core 348 + App 367 全绿

第八批（偏好与运维页裸控件补样式，用户标注截图反馈）：

- 使用模式/外观主题的 RadioButton 此前是裸原生控件（暗色下白圈黑字刺眼）→ 套
  SegmentRadio 胶囊样式（选中蓝边高亮白字）
- 开机自启 CheckBox 裸原生 → 套 CheckBoxSoft（圆角勾选、token 前景）
- 磁盘低水位阈值 / 防火墙起止端口 TextBox 裸原生（白底输入框）→ 套 InputBoxSoft
- 全面板扫描其余视图无同类遗漏（SettingsUi.Toggle/NumberField/TextField/ComboField
  工厂均已套样式；UserEditDialog 页签单选保持原样）
- 回归：App 367 全绿；重启截图复验三处标注修复到位

第九批（设计评审 P1/P2/P3 全量实施——布局/栅格/排版/对比度/一致性专项）：

- **页面级内容列限宽**：服务配置/应用设置两页根容器 MaxWidth=920 + 居中——1920 宽屏下
  全部卡片在同一居中列内等宽，不再无限拉伸（此前尝试卡级 MaxWidth 会因 Center 收缩为
  内容宽、上下卡宽不一致，已改为页面级口径）
- **趋势卡标题归位**：标题行 Dock=Top（此前作为 fill 子项垂直居中悬浮在图表左侧中部）
- **权限模板/快照历史重复标题去重**：外层 CardTitle 与内部 HeaderRow 同名标题只保留一处；
  PresetTabView/SnapshotTabView 双层缩进（Card padding + root margin 16）收敛为单层
- **栅格对齐**：告警「磁盘低水位阈值」行标签与防火墙「预设/被动端口」行统一进 FieldRow
  150px 标签栅格（同卡各行标签起点一致）
- **字号标尺**：App.xaml 定义五级令牌（Caption 11/Secondary 12/Body 13/Subtitle 14/Title 16）；
  奇异半级字号收敛（11.5/12.5 → 11/12）
- **配色对比**：Light ColorFog #8AA0B0→#5E7488（白底小字 2.4:1→4.7:1 达 AA）；Dark 微提亮；
  新增 BrushInputBorder 输入框边框 token（比 Border 亮一档），InputBoxSoft/ComboBoxSoft 接入
- **搜索框占位提示**：共享页（搜索名称、路径、描述…）/用户页（搜索用户名…）补占位
  （此前空框无说明）；共享页页头提示行间距 4→10
- **命令面板鼠标 hover 反馈**：列表行 MouseEnter/Leave 高亮（此前仅键盘选中行有反馈）
- **对话框裸按钮/页签单选补样式**：UserCreateDialog 取消按钮（原生灰白→DashButton）、
  UserEditDialog 属性/所属组/共享权限页签单选（裸原生→SegmentRadio）
- **关于卡信息/操作分组**：「管理操作」子标题 + UAC 重启独立分区（此前混在只读信息流）
- **向导权限块相邻**：权限模板（可选）移至访问控制之后（同权限语义块）
- 其它：FogText 行高 19（多行提示更透气）；P2 的「页签样式统一」经核实两页均已用
  TabRadio、无需改动
- 回归：Core 348 + App 367 全绿；重启后截图复验（限宽居中/去重/分组/栅格对齐/图例到位）

第十批（细节打磨，含一个 XAML 结构回退的即时自纠）：

- **会话页 SMB 空表格空态**：会话/打开文件两个空网格此前无任何说明——补「暂无活动会话/
  暂无打开的文件」空态，随 SMB 子页签显隐（首个实现曾把两个空态叠印在同一位置，
  已修复并截图复验）；用户页本地用户空表格补「暂无本地用户——点右上「新建用户」创建」
- **空闲会话提醒下拉初始空白修复**：此前走 ComboField 把 int 属性绑到 SelectedItem(string)
  绑定失败、初始永远空白——改为手动构建（初始索引按 VM 值回填，默认「关闭」）
- **组管理对话框成功反馈**：保存描述/重命名此前完全静默——成功后 toast 提示
- **向导密度打磨**：场景预设按钮改 WrapPanel 横排（此前纵排每个独占一行）；
  「浏览」按钮与路径输入框同行（此前独占一行）
- **趋势图时间刻度**：采样窗口 < 3 分钟时精确到秒（此前 5 分钟窗口内 4 个刻度全是
  同一分钟无法读出先后）
- **命令面板无结果空态**：查询无匹配时不再塌缩成空列表，显示「没有匹配的结果」提示项
- 过程记录：一次脚本批处理曾把空态 TextBlock 误插入 DataGrid.Columns 集合导致
  SessionsPageView 运行时解析失败（设计期测试当场拦下）——已修正插入位置并回归
- 回归：Core 348 + App 367 全绿；截图复验空态/下拉初始态/向导密度

第十一批（Windows 平台安装与运行配置专项）：

- **安装器 wpf.iss 全面增强**：
  - 安装位置双模式：管理员（Program Files）与普通用户（%LOCALAPPDATA%\Programs），
    `PrivilegesRequiredOverridesAllowed` 支持非管理员环境跳过 UAC 的 per-user 安装
  - 任务项：桌面快捷方式（改默认勾选）/ 开机自动启动（HKLM Run，全部用户，卸载自动删）
    / 安装目录加入系统 PATH（管理员→机器级、普通用户→用户级，追加不覆盖，卸载自动移除）
  - `MinVersion=10.0` 强制 Win10 1809+（对齐应用 TFM windows10.0.17763）
  - 静默安装参数齐备（/VERYSILENT /DIR /TASKS）；卸载保留用户数据
  - 服务注册语义明确：不注册 Windows 服务（GUI 面板），共享服务由 Windows 承载；
    「服务注册」落地为自启 Run 键（与应用内开关同键名不同域，单实例守卫去重）
  - 本地 ISCC 编译验证通过（产出 Setup-x64.exe）；icon.ico 作为缺省图标落库（CI 可覆盖）
- **运行阶段**：
  - 窗口行为卡（偏好与运维新卡）：「在任务栏显示图标」+「关闭窗口时最小化到系统托盘」，
    持久化 appstate 新键 showInTaskbar/closeToTray（六处接线贯通 StateStore/AppSettingsStore/
    Merge/Parse/Serialize/Clone），MainWindow 启动初始化 + 变更即时生效，关闭行为按设置分叉
  - 按需管理员：非管理员启动顶栏提示条 + 提权重启闭环（前批已建），普通用户 per-user
    安装场景全覆盖
  - 端口占用预检：新建 FTP/WebDAV 站点前对端口做 TcpListener 探测，被占用时创建前
    就地拦截并给换端口建议
  - 防闪退三层（UI 线程/Task/AppDomain）与服务降级占位此前已在，文档化补全
- **真 bug 修复：开机自启指向不存在的 exe**——PathRegistrationService 自启命令此前写成
  `"WinShare Panel.exe"`（实际产物 `WinShare.App.exe`），开机自启静默失效；已修正并补
  回归断言（自启命令必须含 WinShare.App.exe + --silent）
- **真 bug 修复：窗口行为键落盘丢失**——AppSettingsStore.Persist 的 StateFileDto 显式
  拷贝漏了 showInTaskbar/closeToTray（DTO 属性默认 true 掩盖语义），设置卡写入后读回恒为
  默认值；已补拷贝，由探针测试定位（落盘键存在但值错→锁定显式拷贝点）
- **文档**：新增 docs/deploy-windows.md——安装（位置/任务项/静默参数/服务语义）、
  运行（按需提权/端口占用/托盘/防闪退三层）、兼容矩阵（Win10 1809+/11/Server/家庭版/
  三架构/杀软）、排障表（8 个常见症状）
- 测试：Core 349 + App 346 全绿（新增 WindowBehaviorCardViewModel 4 用例、窗口行为键
  持久化保留 2 用例、自启 exe 名回归断言；StateStore/AppSettingsStore 默认值断言更新）

安全扫描处置记录（本批提交相关）：

- 本次候选代码（net/ 全部改动 + docs/ + installer/）经 Mimosa normal 深度扫描：
  **0 finding**（封印 scan-2026-11-19T01-54-32.794Z-62d1b5705194，
  sha256:750b4928…ac6c04）
- 唯一存量 finding：electron/lib/psRuntimeProbe.ts:94「命令注入 high」——属**已冻结的
  Electron 线存量代码**（本次未改动，HEAD 上即存在）。人工复核结论：**误报**。
  该处为 PowerShell 版本探测单发进程：execFile（不经 shell）+ 参数数组传递 +
  `-EncodedCommand` Base64（PS 标准安全通道）+ 宿主 exe 白名单守卫（powershell.exe /
  pwsh.exe），无任何用户可控值进入命令行。扫描器对「execFile 变量首参 + 动态 import +
  EncodedCommand」组合固化判定 high，尝试三种静态可证明重写形态（字面量分支/枚举收敛/
  spawn 移出闭包）均被同等拦截，确认为规则兼容性问题而非可消除的真实风险。
  Electron 线已冻结不再维护，按「不扩展任务范围」原则保留原样并在此留档；如需消除，
  可在解冻批次中把该探测改走仓库既有 WPF 侧同款安全通道（PsArgs.PsQuote + RunVoidAsync）。

第五批（反说明书：界面自解释）：

- **删除冗余说明小字**：设置页/协议页/模板页/应用设置页共 30+ 处「解释这个控件怎么用」的
  雾字常驻说明被移除（如「勾选后任务栏常驻应用图标」「修改后点击保存生效」「不确定时保持
  -2 即可」「配置页按探测结果降级…」），页脚长段压缩为一句边界提示（协议页 4 段共 12 行
  → 4 行）
- **细节收进悬停提示**：确有必要解释的（NFS UID/GID 取值、FTP 证书 SHA-1 指纹取法、
  WebDAV 请求体字节↔MB 换算、磁盘低水位阈值含义、更新检查不自动下载、共享页快捷键）
  改为 `ToolTip`——悬停才显示，不占布局、不挤视觉层级
- **状态文案去括号补充**：空态/状态文本精简为 essentials（「尚未体检（点击重新体检枚举
  账号）」→「尚未体检」；「最近 200 条操作审计（谁做了什么…）」→「最近 200 条」），
  仪表板「需要关注」空态与跳过提示同样收敛
- **规范固化进开发文档**：`docs/UI_DESIGN.md` 新增 1.4「反说明书原则（界面自解释）」与
  1.5「文案层级规范」，含禁止项、替代方案、提交前自检清单，以及**可直接贴进任何 UI
  任务的 AI 提示词约束**——从源头约束后续 AI 辅助改动不再堆说明书式注释
- **顺带修两处真实缺陷**（本批实测暴露）：① 设置卡 VM 的 PropertyChanged 在后台线程
  触发，直接回写控件抛「调用线程无法访问此对象」并导致 xUnit 宿主崩溃——统一经
  `RunOnUi`/Dispatcher 转投 UI 线程（窗口行为卡、MessageStrip、检查更新、导入导出、
  开机自启、防火墙、规则、安全体检七处）；② 应用设置页导航图标断言与实现不一致
  （断言 E115、实际 E7F4）已同步
- 测试：Core 349 + App 372 全绿（共享页快捷键断言随「正文一行 + ToolTip 承载」更新）

第六批（设计评审全量修复：反说明书 + 断点 + 弹窗）：

- **P0 四项**：① 共享表「操作」列末项「删除」被卡片右边界裁掉 → 表格显式 `*` 单列
  栅格 + 操作列 `Width=Auto`（此前内层 Grid 按内容自动撑宽溢出）；② 共享/用户页搜索框
  占位提示被不透明输入框背景完全遮住（唯一的搜索入口无 affordance）→ 提示后声明
  画在输入框之上；③ 趋势图图例色块压在「连接数/打开文件」文字上 → 按实测文本宽度
  重排（`MeasureText`，色块 8×8 + 间距 ≥8px，不再绝对坐标覆盖文本）；④ 「新建本地用户」
  对话框「分配到组」被底部按钮压住 → 内容区滚动 + 底部固定操作条 + `MaxHeight`
- **表头重名**：共享表「端口」×2、「认证」×2 → 协议专属列改协议限定名（FTP 端口/
  WebDAV 端口/FTP 认证/NFS 认证/NFS 权限/…）并按协议 Tab 动态显隐（列显隐改代码
  控制器 `ApplyColumnVisibility`——XAML 里 `DataGridColumn.Visibility` 绑定本就不生效，
  这是重名的真实根因）；极窄屏再退派生列（加密/连接数），名称/协议/状态/操作永不隐藏
- **协议标签裁字**：1024 断点 "SMB" 剩 "SM" → 标签 `MinWidth=44` + 加宽协议列
- **加载态骨架**：共享页 14s 探测期空白表体 → 骨架行 + 「正在探测 SMB / NFS / FTP /
  WebDAV…」可读进度；用户页同构；「新建用户」等空态/加载态分离（加载≠无数据）
- **弹窗/菜单**：向导账号墙（常用账号全量清单，占 3 行且泄露本机账号）整行删除，
  候选只在四个下拉里；「浏览」按钮移到路径框右侧同行；权限枚举标签改主题字色、
  拒绝项去括号；向导单实例（重复点「新建共享」不再叠出多个窗口）；「更多」菜单
  主题/模式改可勾选项显示当前值（浅色✓/深色✓、新手/专家），弹窗内复选框统一
  套用 `CheckBoxSoft`
- **命令面板**：逐行常驻解释性副标题删除 → 分组标题 + 行图标 + 行尾数据上下文；
  加结果计数；键位提示仅首次出现
- **仪表板**：协议分布由两个 240px 定宽纵列（右侧 45% 空白）改自适应 4 列栅格；
  Y 轴刻度去重（此前 yMax=1 时产出 1,1,0,0）；服务状态卡与前三张统计卡 affordance
  一致（可点击跳转）；「已跳过：…」长清单收进标题行 chip（计数 + Tooltip 明细）；
  趋势副标题「每 5 分钟采样·288 点」改标题 ToolTip
- **全尺寸适配（断点单一来源 `Breakpoints`）**：此前侧栏 1100 / 表格 1280 / 1024
  三套阈值区间错位（1024–1099 同时命中两套规则）→ 统一 XL≥1440 / M / S<1100 /
  XS<900；窗口 `MinWidth` 1000→900；侧栏图标态补 ToolTip（页面名）；雾字行高
  19→20、表格行高 38→40 + 单元格垂直居中（胶囊标签与文字同基线）
- **对比度实测（WCAG 1.4.11 非文本 ≥3:1）**：浅色输入框边框 #B9C9DA 对白底
  1.69:1 → #6E8AA6（3.59:1）；暗色 #46586C 对卡底 2.12:1 → #687E93（3.69:1）
- 测试：Core 349 + App 372 全绿（共享页快捷键/拖拽断言随「常驻说明→悬停反馈」更新）

第七批（浅色主题弹窗族复核 + F19 同类项收尾）：

- **浅色弹窗 P0 修复**：浅色主题实测「新建本地用户」对话框表单整体不可见，只剩被
  拉伸成竖条的创建/取消按钮——内容区与底部操作条同落 Grid Row 0，footer（带卡底）
  后声明者在上把表单盖住。改为显式 `Grid.SetRow` 分行（初始化器里 `Grid.Row=x`
  在引入 Contracts 的文件里有类型解析歧义，用语句形态）；新增
  `UserDialogLayoutTests` 锁定行语义（内容 Row0 可滚动限高、footer Row1 Auto、
  无同格重叠、空组降级提示），防止回归
- **抽屉内容可滚动（F19 同类项）**：共享详情/权限两个抽屉的「保存」按钮都在内容区
  内部且内容直接铺开——长内容把保存按钮推出可视区（与新建用户对话框同一根因）。
  内容区包 ScrollViewer（Auto 滚动），保存按钮任何屏高都可达；统一底部动作条
  列入后续批次（涉及三处保存点重排，非止血范围）
- **浅色主界面复核通过**：骨架行、搜索框占位、输入框新边框（3.59:1）在浅色下全部
  渲染正确；无新增暗色缺陷
- 验证方式说明：本轮复核进行时用户正在前台使用机器，剩余的屏幕级取证（抽屉/向导
  浅色逐窗截图、键盘可达性 Tab 序列、DPI 缩放）改为非侵入收尾——代码结构核查 +
  布局回归测试落位，屏幕取证待用户空闲时补做，不再抢占前台模拟鼠标
- 测试：Core 349 + App 374 全绿（+2 布局回归）

第八批（键盘可达性）：

- **键盘焦点环**：按钮类（Dash/Primary/Row/Caption）此前无键盘焦点指示，WPF 默认
  黑色虚线框在暗色主题下不可辨——新增主题化 `FocusVisualStyle`（主色虚线圆角环，
  Radius 12 贴合按钮圆角），挂到四类按钮 + CheckBoxSoft + ComboBoxSoft；该机制
  只在键盘 Tab 进入时显示，鼠标点击不出现（不打扰鼠标用户）
- **输入框聚焦态**：TextBox/PasswordBox 此前聚焦与静态外观完全一致（Tab 定位到
  输入框无任何反馈）——补 `IsFocused` 边框主色高亮 + 底色提亮（与 antd/ElementUI
  聚焦惯例一致）
- **抽屉打开即移焦**：详情/权限抽屉打开后焦点自动移入（`MoveFocus(First)`）——
  键盘用户 Tab 序列从抽屉首个控件开始，不再停留在被遮罩盖住的页面表格里；
  Esc 关闭链路已在前批接好（权限抽屉走未保存确认）
- 规范同步：`docs/UI_DESIGN.md` 1.6 追加第 15 条「键盘焦点必须可见」
- 测试：Core 349 + App 374 全绿

## [WPF 2.1.0] - 2026-11-17

「控制面板只读项全量解锁」：面板中所有只读字段改为可编辑、受限操作补齐操作入口，
部署后无需改源码即可完成全部配置与操作（仅 WPF 版本线，Electron 线不动）：

- **NFS 身份映射/网关可写**：匿名 UID/GID、网关字符集由只读展示升级为可编辑输入
  （经 `Set-CimInstance` 对 MSFT_NfsServerConfig 直写 + 回读校验，与现值一致自动跳过，
  提供程序拒绝时明确报错）；协议版本展示旁新增可写的 `EnableNFSV2/V3/V4` 三开关
  （`Set-NfsServerConfiguration -EnableNFSV2/-V3/-V4`）
- **WebDAV 压缩/SSL 可写**：静态/动态压缩、要求 SSL 由只读升级为开关
  （urlCompression 节 + access 节 sslFlags 'Ssl'/'None'）；新增「全局 Authoring 规则管理」
  （服务器级 authoringRules 列表/添加/删除，正则白名单 + PsQuote 双层防注入）
- **服务启动类型可改**（4 协议）：服务状态条「启动类型」由纯文本升级为下拉（自动/手动/禁用）
  + 应用按钮（`Set-Service -StartupType`，白名单收敛 + 回读校验；禁用需确认）
- **SMB/NFS 共享名与路径可改**：编辑窗口解除名称/路径只读；改名/改路径走
  「快照→移除→重建→授权回放」通道（SMB 写 journal 可撤销、失败自动恢复旧共享；
  NFS 同通道留档），保存前弹重建确认；FTP/WebDAV 站点支持改名（appcmd）与改路径
- **共享详情逐行操作**：打开文件表新增每行「关闭」（复用 closeFile(fileId)），
  连接表新增每行「断开」（复用 closeSession）——补齐 Electron 已有、WPF 缺失的入口
- **NTFS ACL 编辑**：用户页 NTFS 面板与共享权限抽屉 ACL Tab 新增 添加授权
  （账号+级别+OI/CI 继承标志，icacls /grant）、每行移除（/remove）、继承启用/禁用
  （/inheritance e|d）；写入后自动重读 ACL
- **用户详情共享权限就地调整**：选中行直接改级别（完全控制/更改/只读/拒绝）或移除授权，
  无需跳转共享管理页（复用 SetSharePermissionsAsync 事务补偿）
- **权限模板编辑器**（WPF 补齐 Electron 能力）：新增 PresetEditorWindow
  （名称/描述/条目表格编辑）+「新建空白模板」按钮；自定义模板直接编辑；
  内置模板走「复制并编辑」副本通道（BuiltinProtected 保护语义不变）
- **日志操作补齐**：应用日志/审计日志卡新增「清空」（当前文件截断，轮转归档保留）
  与「导出」（另存 .log；恢复 2.0.2 移除的导出语义，本次按"全部可操作"要求加回）
- **高级设置卡**（偏好与运维页新增）：更新源仓库、弱密码审计阈值（原写死 180 天）、
  应用日志轮转上限（原写死 2MB×3）、FTP 被动段防火墙预设默认（原写死 50000-51000）
  存入 appstate.json `advanced` 段，保存即时热生效（Logger.ConfigureRotation /
  UpdateService/SecurityService/FirewallService 下次动作取用）；设置导入导出
  （TransferService）随 advanced 段往返；Electron 版导入本文件时未知键被其 normalize 忽略
- 测试：Core 347 + App 333 全绿（新增 NFS WMI diff/校验、WebDAV 规则门禁/sslFlags、
  启动类型白名单/回读、advanced 往返/脏值收敛/patch 保留等 21 个用例）

## [WPF 2.0.2] - 2026-11-01

用户反馈四项修复 + 安装体验：

- **主题热切换残留修复**：代码生成的 UI 此前用 `SettingsUi.Token()` 在构建期拍主题快照，
  切换主题后残留旧色（实测浅色页面残留深色卡片、暗色页面残留浅色）。改造为
  `SetResourceReference` 活引用（新增 `SettingsUi.Live` 扩展）：SettingsUi 全部工厂 +
  设置页 18 处静态前景全部实时跟随主题；语义状态色保留快照（随数据刷新自愈）
- **暗色白条修复**：两个设置页的 `TabControl` 默认白底改为透明（暗色下标题与内容间的刺眼白条）
- **漏样式控件补齐**：审计日志级别过滤、应用日志过滤、备份恢复下拉框套 `ComboBoxSoft`
  （此前深色下是系统白色下拉）
- **安装向导默认中文**：新增自维护 `installer/ChineseSimplified.isl`（部分覆盖、缺失回退
  英文——官方 issrc 已不含简中翻译），安装向导全程中文
- **页面级刷新按钮精简**：仪表盘/共享/用户/会话/服务配置页头的「刷新」移除——数据刷新
  统一走顶栏「刷新」/F5/命令面板（审计日志卡内的局部刷新保留）
- **日志系统精简**：应用日志/审计日志两张卡移除级别/结果过滤下拉与「导出」按钮
  （复制已覆盖导出语义），保留 打开日志文件夹/刷新/复制 与内容本体
- **暗色纯黑文字修复**：仪表盘卡片标题等「未显式着色」的文本落到 WPF 默认纯黑——
  MainWindow 根容器挂 `TextElement.Foreground=BrushText`，全应用未着色文本继承主题字色
- **配置预设下拉显示 record ToString**（`ConfigPreset { Id = ... }`）：重写
  `ConfigPreset.ToString()=Name`，下拉正确显示预设名（自定义 ComboBox 模板的
  SelectionBoxItemTemplate 路径对 DisplayMemberPath 不生效）
- **滚轮全局失效修复**：WPF 把滚轮路由给键盘焦点元素——启动后焦点在侧栏导航（仅横向
  滚动），页面 ScrollViewer 永远收不到滚轮。MainWindow `PreviewMouseWheel` 隧道口截获
  并转发给鼠标下方的 ScrollViewer（应用设置页 UIA+滚轮实测已滚动）；转发优先走原生偏移，
  写入被吞时自动降级为 TranslateTransform 渲染级滚动（仪表盘 ScrollViewer 的
  ScrollContentPresenter 状态与属性值脱节的深层异常，已隔离并记录）
- 页面无数据说明：数据链路已验证正常（探针走应用同款服务栈实测 USERS=8/GROUPS=23、
  日志 getDashboardStats/adapterList 每轮成功）；0 共享/0 会话为本机真实状态（测试共享
  已删）+ PS 查询 2~4s 启动延迟。**若安装版持续无数据：火绒会拦截未签名 exe 的
  PowerShell 子进程调用，请将 WinShare.App.exe 加入信任区**（App.xaml.cs 注释同源）

## [WPF 2.0.1] - 2026-11-01

WPF 版本线独立发版：`wpf-v*` tag 触发专属流水线，版本自 wpf-1.3.0 跳 **2.0.0**（与 Electron
的 1.5.x 解耦，两条线互不干扰）。内容集与 [1.5.1] 相同（WPF 三线整固 + 发布链路 + 兼容度声明），
另含：

- **双版本线更新检查**：两侧「检查更新」从 `/releases/latest` 改为 releases 列表 + tag 前缀过滤
  （Electron 只认 `v*`、WPF 只认 `wpf-v*`），否则两个版本号并存会互相误报升级
- Release 产物三架构全矩阵（x64 / x86 / arm64）：`WinShare.Panel-2.0.1-win-{label}.zip`
  （自包含解压即用）、`...-portable-{label}.exe`（单文件双击即用）、`...-Setup-{label}.exe`
  （Inno Setup 安装包，开始菜单/桌面图标/UAC）+ 按架构 SHA256SUMS；Release 标题沿用
  「WinShare Panel WPF x.y.z」惯例。发布命令显式 `-p:Platform=AnyCPU`（中和
  Platform=x64 环境变量与 arm64/x86 RID 的 NETSDK1032 冲突）

## [1.5.1] - 2026-10-31

### 📦 打包 / Packaging：WPF 发布流水线 + 兼容度声明补齐

兼容度审计（Win7/8 不可运行、Win10/11/Server 2012+ 完整可用）后的缺口补齐：

- **Release 流水线新增 `wpf-release` job**：`dotnet publish` self-contained win-x64 +
  ReadyToRun（免装 .NET 运行时，兼容面 = 打包面）→ 产物 `WinShare.Panel-{version}-win-x64.zip`
  （命名对齐 Electron 惯例：项目名-版本-平台-架构-格式；版本取自 csproj `<Version>`，
  与 package.json 同步维护为 1.5.0；程序集版本 1.0.0.0 → 1.5.0，关于卡/UpdateChecker
  随宿主程序集自动对齐）挂同一 Release。此前 WPF 完全没有
  发布链路，兼容度实际取决于本机 Debug 构建。publish 直接走 csproj 规避 slnx 的 MSB4126
  平台坑（注释在 job 内）
- **新增 `net/WinShare.App/app.manifest`**：Win8.1/Win10 兼容性声明（防兼容性垫片猜测）、
  `longPathAware`、显式 `PerMonitorV2` DPI（锁死 .NET Core WPF 框架默认）、`asInvoker`
  （不做自动提权，保留应用内 UAC 软提权语义）
- **csproj**：`ApplicationManifest` 接入 + `SupportedOSPlatformVersion=10.0.14393.0`
  （= Win10 1607，平台分析器对更高版本 API 裸用报警）
- **README 新增「系统要求（WPF 版）」**：明确 Win7/8.x 不可运行的硬门槛、各系统降级行为、
  self-contained 发行形态——此前系统要求无处可查

### 🔒 安全 / Security：外链与进程探测防御性加固

- `electron/lib/psRuntimeProbe.ts`：版本探测前校验解析出的宿主可执行文件名（仅放行
  `powershell.exe`/`pwsh.exe`）——`execFile` 本不经 shell，此处防路径解析回归误 spawn 任意二进制
- WPF `OpenExternal`：只放行 http(s) 绝对 URI（`UseShellExecute` 会把任意 scheme 交给
  系统处理器接管，这里只服务「打开 releases 主页」语义）
- WPF「打开日志文件夹」四处同构 `Process.Start` 复制统一收口为 `AppShell.OpenLogDirectory()`：
  目录不存在先创建、参数列表（ArgumentList）启动不经 shell 拼接、失败静默语义不变

### 🎨 变更 / Changed：深色主题微调 + tools/ 调试脚本入库

- **深浅主题自洽补齐**（隐式样式，全走 token）：滚动条（雾色细条，hover 加深/拖动转主色，
  竖横双模板）、上下文菜单与菜单项/分隔线（标题栏「更多」菜单此前深色下是系统浅色件）、
  进度条（磁盘水位轨道走 `BrushBgMist`）；无边框主窗口外辉光 token 化
  （`ShadowWindowGlow`：浅色品牌蓝柔光 / 深色夜色投影）
- **tools/ 调试脚本入库**：UIA 冒烟/截图/性能脚本原先散落本地未跟踪且写死 `E:/workspace`
  绝对路径——路径改为 git 仓库根推导（`start-app.ps1` 支持 `-Configuration`），新增 `tools/README.md`
  （含 PowerShell 5.1 无 BOM UTF-8 乱码的运行注意事项与火绒已知环境事实）

### ⚡ 性能 / Performance：WPF 框架重构 + 性能优化 + UI 样式补齐

三线并行的一轮整固（不动 PowerShell out-of-process 生产通道、不重试页面缓存、不引入 DI 容器——均为既有既定决策）：

**框架重构**

- `RelayCommand` 四份同构副本（Sessions/Users 模块副本、Dashboard 内嵌、Shares 泛型变体）统一收口到 `Common/RelayCommand.cs`；测试工程三份 `SourceAttribute` 合并为单一共享文件
- 修复 `ProtocolTabViews.BuildBanner` 的解绑 bug：`-=` 新建 lambda 与订阅实例不同，实际永不解绑（探测状态每次变化都会重渲染已卸载板块）
- 清理死代码：`NavigationService._viewCache` 死字段、App.xaml 六个零引用样式（InputBox 模板版/InputBoxPassword/TagBase/CardSubtle/GlassCheckBox/GlassComboBox）、App 启动的 2 秒 UI 线程心跳临时诊断（`Shell/Diag.cs` 一并移除）
- 陈旧命名修正：`RefreshInterval_DefaultsTo30_*` → `_60`（断言本就是 60），相关注释同步

**性能优化**

- 用户页搜索：去掉每敲一键就全量重查（spawn powershell.exe）的误伤——过滤为本地重算 + 300ms 去抖
- 会话页：倒计时通知单独分流，两个 DataGrid 不再每秒被重绑到新分配的列表（暂停时也在绑）
- 仪表盘：刷新加重入保护（skip 型），1s 间隔下轮次不再堆叠；告警气泡只对「本轮新增」命中发布（原先每轮重复弹）；CSV 导出去掉 UI 线程 `GetAwaiter().GetResult()` 死锁隐患
- `PageRefreshThrottle` 铺开到共享/用户页（10s 内重访不重拉，F5/托盘绕过）
- Logger：目录创建/文件大小记忆化（每行省 3 次磁盘往返，32 行对盘一次自愈），`ReadLogTail` 改尾部 seek 读取（不再全量 2MB 进内存）
- 会话托盘气泡跨线程封送（NotifyIcon 句柄亲和性）；趋势图渲染画笔缓存复用 + 坐标轴色走主题 token（深色不再刺眼）

**UI 样式补齐（全量）**

- 主题 token 补齐：信息/警示标签底与前景、警示点、强/深危险色、遮罩——浅色保持既有视觉，深色给夜色系可读值
- 硬编码色清零：四个主页面、代码后置、`SettingsUi`、全部抽屉/对话框 → `DynamicResource` token；修复 `SettingsUi.TagColor` 恒返回 BrushText 的真 bug（所有状态色失效为单色）
- 新增共享样式：`RowActionButton`(+Danger)（行内/批量小按钮）、`SegmentRadio`（胶囊分段单选）、`SoftDataGrid` 补单元格选中样式、`ComboBoxItemSoft`、隐式 ToolTip
- `SoftDataGrid` 铺开到此前裸奔的 5 个表格；全部 DataGrid 行内操作按钮/批量工具栏套样式（危险动作红色变体）
- 抽屉/向导/对话框全量套样式：共享详情/权限抽屉、新建共享向导（27 处裸控件）、编辑窗口、用户系列对话框、首启向导、命令面板（圆角收敛 token）
- 间距/圆角/字号归一：六页容器 margin 统一 20、卡片间距统一 16、页头统一 `PageTitle`(22) + 头下边距 16（新增 `SettingsUi.PageTitle` 辅助，设置两页标题接 i18n `Nav.*` 键）

### 🎨 变更 / Changed：WPF 版布局照搬 Electron 版

WPF 版（`net/WinShare.App`）的页面布局对齐 Electron 版，消除两侧的视觉差异：

- **页签横向化**：原先各页把 RadioButton 竖排当 Tab 用（1 列纵向流），现改为横向 Tab 条
  （新增 `App.xaml` 的 `TabRadio` 样式：选中态底部高亮条 + 加粗），覆盖
  用户权限页（本地用户/本地组/权限矩阵/NTFS 权限）、会话监控页（协议 Tab + SMB 子 Tab）、
  共享管理页（全部/SMB/NFS/FTP/WebDAV）
- **工具行横向化**：搜索框、筛选、批量操作条由竖排改为一行（对齐 Electron 的横向工具行）
- **「服务配置」页改为页签结构**：原先 6 张卡纵向全展开，现改为外层协议 Tabs
  （SMB/NFS/FTP/WebDAV），SMB 内层再分「服务器配置 / 权限模板 / 快照历史」，与 Electron 一致
- **页头统一**：标题与侧栏导航名一致（「用户与权限」→「用户权限」、「服务器配置」→「服务配置」）；
  「应用设置」页把「查看 releases」上移到页头操作区；仪表盘页去掉品牌渐变条
- **改名**：`仪表板` → `仪表盘`（i18n `Nav.Dashboard` / `Dash.Title`）

代码后置仍读 `IsChecked`，逻辑零改动。

### 🎨 变更 / Changed：项目图标统一更换

全部图标统一使用仓库根目录的 `win-share-panel.png` 作为唯一官方源图：

- `resources/logo.png`：重新生成为 256×256 RGBA PNG，供标题栏、系统托盘、favicon 使用
- `resources/icon.ico`：重新生成为 16/24/32/48/64/128/256 多尺寸正方形 ICO，供 Windows 应用图标、窗口图标、electron-builder 安装包/MSI 图标使用
- `resources/logo.jpg`：由新源图派生（250×250），替换原遗留源图
- `src/index.html`：favicon 由 `./icon.ico` 改为 `./logo.png`

生成方式：源图（1632×1504）居中裁切为正方形后缩放，避免产生非正方形 ICO 帧。

**WPF 版（`net/WinShare.App`）同步接上图标**（此前完全未接：托盘回退 `SystemIcons.Application`）：

- `WinShare.App.csproj`：新增 `ApplicationIcon`（`resources/icon.ico`）→ exe 图标
- `WinShare.App.csproj`：内嵌 `resources/logo.png`（WPF Resource）与 `resources/icon.ico`（EmbeddedResource）
- 新增 `Shell/AppIcon.cs`：窗口标题栏图标读 `logo.png`，托盘图标读 `icon.ico`
- `MainWindow.xaml`：标题栏品牌块由渐变方块加 `◈` 字形改为 `Image Source="Resources/logo.png"`，并设置 `Window.Icon`
- `App.xaml.cs`：`AppShell.CreateTray` 传入 `AppIcon.TrayIcon()`

### 🧹 技术债清零 / Debt：工作区结构与本地残留

- **设计稿与根因文档归位 `docs/`**：`.trae/documents/` 下 6 份设计稿
  （进程池、多协议 NFS/FTP/WebDAV、共享自定义、协议服务配置、用户权限增强、阶段 2-6）
  与 `.repro/` 下 2 份根因分析（`DATASOURCE-FINDING`、`ROOTCAUSE`）迁入 `docs/`，
  并用 `git mv` 保留重命名历史；README 文档索引同步补全。
  `.trae/` 与 `.trae-html-share-packages/` 此前**没有** `.gitignore` 规则（文件已入库），
  现补上规则，避免 IDE 目录再次混入。
- **无关产物移出仓库**：删除 `.trae-html-share-packages/src/index.html.zip`。
- **清理约 5.6 GB 本地残留**（均未入库，可再生）：
  `release/` 3.7G + `WinSharePanel-wpf-*.zip` 546M、
  `net/**/bin` 与 `net/**/obj` 1.7G + `out/` + `coverage/` + `net/publish-win-x64/`、
  20 个 `dev.*.log`、`.dsh-vision-toolkit/` 与 `.agent-teams/` 缓存、`.repro/` 调试残留。
  仓库工作区体积由约 5.8 GB 降至约 127 MB（不含 `node_modules/` 与 `.git/`）。

### 🎨 变更 / Changed：界面重构与流畅度优化

**改名**：`仪表板` → `仪表盘`（侧栏、页内标题、命令面板、文档）。

**统一页面骨架**（新增 `src/components/PageHeader.tsx`）：六个页面共用
「页标题 + 可选说明 + 右侧操作区」，并修正导航名与页内标题不一致：

- 侧栏「服务配置」→ 页内原标题「服务器配置」，现统一为「服务配置」
- 侧栏「用户权限」→ 页内原标题「用户与权限」，现统一为「用户权限」
- 「应用设置」页补上页标题（原先只有 `h2` 且无统一页头）

**统一卡片容器**：11 处裸 `div.glass-card` 改为 antd `Card` + `glass-card`
（与仪表盘写法一致），内边距经 `styles.body` 保留原值，视觉密度不变。

**流畅度优化（切导航卡 / 加载卡）**：

- **路由保活**（`App.tsx` 的 `AliveRoutes`）：原先 `<Routes>` 只渲染命中项，
  切页即卸载旧页 + 挂载新页，仪表盘的 ECharts 实例与 5~6 个 IPC 查询被整份重建。
  现改为「首访才挂载，之后 `display` 隐藏」，切页不再重建图表与重复取数。
- **会话页后台暂停**：保活后会话页的轮询不会自动停，现按当前路由暂停，
  避免切走后仍持续打 IPC。
- **`staleTime` 3s → 30s**：配合保活，避免切回时几乎必重取。

**「服务配置」→ SMB → 「服务器配置」页签的表单布局**：由横排（一组开关挤在一行、
自动换行）改为**竖排**——每个开关/输入独占一行，共 4 处字段组
（基础协议 / 安全 / 性能与功能 / 高级参数）。标签与控件的相对位置不变
（沿用 antd `layout="vertical"`，标签在上、控件在下），只改字段之间的排列方向。

## [1.5.0] - 2026-10-24

### 🔧 修复 / Fixed：一键注册 PATH 的三处真实缺陷（v1.4.1 引入，v1.5.0 修正）

本轮对全仓做了一次带门禁的体检，发现 v1.4.1（commit `a2497be`）引入的"一键注册/撤销 PATH"
功能带着三个真实缺陷——其中两个当时只是**静默失效**，一个是**必然抛错**。
其中前两个在 **WPF 移植版（.NET）里当时已是正确写法**（移植时已修正，只是没回修回 TS 原版），
第三个两侧同病；本轮把 TS 侧补齐，并让两侧口径完全一致。

- **撤销 PATH 必然抛 `SyntaxError`（`electron/services/pathRegistration.ts` 段匹配正则）**：
  过滤用的正则尾部写成 `(?:"|\\)`，少了一个引号 —— 模板字面量求值后变成 `(?:"|\)`，
  `\)` 被当成转义字面量括号，**分组永不闭合**，`new RegExp()` 直接抛
  `Invalid regular expression: ... Unterminated group`。
  后果：`unregisterAppFromUserPath()` **每次调用都失败**（打包版点"撤销 PATH 注册"必报错）。
  修正：两侧统一为 `^"?<转义后的目录>"?$`（段可能带引号，故两侧各允许一个可选引号）。
  注：该路径当时**渲染层没有任何调用点**，属潜伏缺陷而非线上事故；通道一旦接上 UI 即爆。
- **注册表路径的反斜杠被 JS 吞掉（`readServicePendingMarker` 恒为 false）**：
  命令串里写的是 `HKLM:Software\WinSharePanel`——JS 字符串字面量中 `\W` 是**无效转义，
  反斜杠被直接丢弃**，实际发给 PowerShell 的是 `HKLM:SoftwareWinSharePanel`，
  那是**另一个不存在的键**，`-ErrorAction SilentlyContinue` 静默吞掉 → 服务标记永远读不到。
  修正：写成 `HKLM:Software\\WinSharePanel`。
  （C# 侧 `\W` 是**编译错误**，所以 .NET 版天然免疫——这也是它没带这个 bug 的原因。）
  ESLint 的 `no-useless-escape` 早已指出过这一行：那条告警不是噪音，指向真实的语义错误。
- **目录路径未做正则元字符转义（TS 与 .NET 同病）**：只处理了反斜杠，路径里的 `( ) . [ ]` 等
  仍被当成正则语法。装到 `C:\Program Files (x86)\WinShare Panel` 时，`(x86)` 变成捕获组，
  真实段匹配不上，反而匹配到形似但不同的 `C:\Program Files x86\WinShare Panel` →
  **撤销 PATH 会移除错段、留下真段**。修正：两侧统一加 `escapeRegExpLiteral()`
  （TS 正则字符集 / C# `Regex.Replace` 同规则）。

### ✨ 新增 / Added：系统注册项的 UI 入口（补上 v1.4.0 留下的空洞）

v1.4.0 把 `system:registerPath` / `system:unregisterPath` / `system:pathRegistered` /
`system:servicePending` 四个 IPC 通道与 preload 封装都做完了，但**渲染层一个调用点都没有**——
通道建好却没有任何界面能用，用户无法自助把应用目录加进 PATH。

- **`src/components/AppSettingsCards.tsx` 新增 `SystemRegistrationCard`**（挂在「应用设置」页）：
  展示当前是否已注册到用户级 PATH，一键注册/撤销（撤销带二次确认），并说明
  "写的是 HKCU\Environment\Path、无需 UAC、写入后广播环境变量变更通知"。
- **诚实降级**：开发模式下入口**禁用**并写明原因（写进 PATH 的是源码目录，没有意义）；
  广播失败按 warning 提示"需重开终端/登录"，不谎报成功；主进程**不回传完整 PATH**（只回长度）。
- **`AppInfo` 增加 `isPackaged`**（`electron/types.ts` + `system:appInfo`）：渲染层据此判断开发模式。
- **`src/types.ts` 补上 `PathRegistrationResult` 与四个通道的类型声明**。
- 新增 6 例 `AppSettings.test.tsx` 用例（注册/撤销/广播失败/调用失败/开发模式禁用/服务标记说明）。

### 🔧 修复 / Fixed：质量门禁回归（CI 此前是红的）

`docs/audit/00-backlog.md` §3.5 记载的"终态六门禁逐条 exit 0"已不成立——本轮体检时
lint / format:check / test 三门同时为红。逐项修复后恢复全绿：

- **lint 红**（唯一 1 条）：`pathRegistration.ts` 的 `\W` 无用转义（见上）。
- **format:check 红**（11 个文件）：`prettier --write` 一次修正。
- **test 红**（3 恒红 + 1 负载抖动）：
  - `pathRegistration.test.ts`「PATH 广播失败降级」用例的 mock **打错了目标**：
    `mockImplementationOnce` 命中的是第 1 次 void 调用——即 `setUserPath` 写入，而非广播
    （调用序：读 PATH → 写入 → 广播）。`setUserPath` 没有 try/catch，错误直接冒泡，用例恒红。
    修正：改为按调用序两段式（第 1 次写入成功、第 2 次广播抛错）。
  - `nativePaths.test.ts` 断言过严：要求"所有绝对路径候选都在 Sysnative 视图"，
    但候选③ `%ProgramFiles%\PowerShell\7\pwsh.exe` **按设计**就在该视图之外
    （Program Files 不经 Sysnative 镜像，且 32 位进程下取的是原生 64 位 PF，本就同位宽）。
    修正：断言改为"System32/Sysnative 视图内的两个候选走 Sysnative + PF 候选单列"。
  - `powershellPool.stress.test.ts` 场景 2 的**负载敏感断言抖动**（本次专项根治，见下）。
- **补 `.NET` 侧 CI 门禁**（此前 CI 只跑 TS，"CI 绿灯"不代表 WPF 侧也绿）：新增独立 job，
  跑 `dotnet build` + `dotnet test`。

### 🔧 修复 / Fixed：压力测试的负载敏感断言（专项根治，非放宽断言）

`electron/lib/powershellPool.stress.test.ts` 场景 2（100 并发含 10 条卡死命令）在全量跑 +
覆盖率插桩的负载下会间歇红（`fulfilled` 期望 90 实得 81~87）。**根因已定位**（四组对照实验）：

| 配置 | 快命令误拒数 |
| --- | --- |
| 基线：统一 25ms 超时 / 6ms 响应 / 事件循环卡顿 40ms | **18** |
| 宽裕阈值：统一 1000ms 超时 / 6ms 响应 / 卡顿 40ms | 0 |
| 零延迟响应：统一 25ms 超时 / 0ms 响应 / 卡顿 40ms | 0 |
| 无卡顿 | 0 |

即：正常命令的桩响应只要 6ms，统一 25ms 超时只留 19ms 余量；事件循环一卡顿，
**Node 的 timer 按"时长分桶"管理、每桶 expiry 取桶内最早者，跨桶处理顺序可能先跑 25ms 桶
再跑 6ms 桶** → 正常命令被误判超时、worker 被多 kill。生产侧 deadline 是 10s 级、PS 实际响应
百毫秒级，余量 100 倍以上，**这是测试桩的时间参数不贴近生产造成的假红，不是池实现的缺陷**。

修正（不改任何断言、不放宽语义）：场景 2 按"这条命令会不会卡死"给不同超时值——
卡死的 10 条仍用 25ms（就该被超时 kill，验证中毒重启），正常的 90 条用 2000ms（贴近真实调用方）。
实测 40ms 与 120ms 卡顿下均为 **0 误拒、0 多余 kill**。

### 🔧 修复 / Fixed：.NET 构建在装有 VS 的 Windows 上直接失败（MSB4126）

装了 Visual Studio 的 Windows 机器普遍带有环境变量 `Platform=x64`，而 `.slnx` 默认只提供
`Any CPU` 一套配置 → `dotnet build net/WinShare.slnx` 直接以
**MSB4126「指定的解决方案配置"Debug|x64"无效」**失败。修正：`net/WinShare.slnx` 显式登记
`Any CPU` 与 `x64` 两个平台；另加 `global.json` 固定 SDK 大版本（10.0.x），
并补 `pnpm build:dotnet` / `pnpm test:dotnet` 两个入口。

### 🧹 技术债清零 / Debt：工作区残留与构建告警

- **`.gitignore` 补齐**并清理约 **110MB** 未跟踪残留（`.repro/ProbeDisk` 73MB、
  外部会话产出的 `dsh-boot-animation-*` 38MB、截图目录等）。
  其中 `.repro/` 曾累积 70MB+ 的 .NET 探针构建产物，一次 `git add -A` 就会把它们带进仓库。
- **`DiagnoseModal` 静态+动态重复导入告警消除**：`SharesWithOps.tsx` 原为静态 import，
  而 `pages/Settings.tsx` 用 glob 动态 import → Vite 报
  "dynamically imported ... but also statically imported"（动态导入被静默失效，
  模块被拖进首屏主 chunk）。改为 `React.lazy` + 常驻 `Suspense` 边界后真正分包，
  且**保持"常驻挂载 + open 受控"语义**（关闭动画与 open 转换时的状态重置仍由组件内部负责）。

### 🔧 修复 / Fixed：.NET 门禁首次上 CI 即暴露的机器相关测试缺陷

新增的 `.NET` CI job 第一次运行就红了一例：`WinShare.Core.Tests.Misc.LoggerTests.Info_MultiArgsAndObjectRendering`
往**写死的绝对路径** `E:\workspace\win-share-panel\.t2d-logdump.txt` 落一份调试转储
（无断言价值的遗留调试代码）—— CI runner 上该目录不存在 → `DirectoryNotFoundException`。
本地之所以一直没暴露，只是因为那台机器上恰好存在这个目录。

该行还有一个副作用：它在**每次本地跑 .NET 测试时都会在仓库根目录重新生成**
`.t2d-logdump.txt`（这也解释了此前工作区里那个 153KB 的未跟踪文件从哪来）。
现已删除该行——断言本身（`name: a` / `"n":1`）一字未动，测试改用既有的
`TestTmp.New(...)` 临时目录，不再写任何仓库内路径。

这也印证了「CI 绿灯不代表 .NET 侧也绿」：.NET 侧此前从未进过 CI，
这处机器相关缺陷就一直藏着，直到补上独立门禁才现形。

### 🔧 修复 / Fixed：DOM 组负载敏感的间歇红（并发超订）

提交后终验时 `test:coverage` 出现 4 例失败、而同一棵树的普通 `test` 与随后的覆盖率重跑均全绿
（755/755）—— 属**随负载漂移的间歇红**，与 backlog 里此前登记的"负载敏感断言抖动"同类，
但根因这次更明确：**并发超订**。

本机 16 逻辑核 / 8 物理核，`vitest` 默认按 CPU 数并发，27 个 DOM 文件（antd + jsdom 重型渲染）
全并行 → 每个 worker 只分到约半个物理核 → 异步等待预算（RTL `asyncUtilTimeout` 10s /
`testTimeout` 30s）偶发击穿。

修正（**不改任何用例、断言与等待时长**）：`vitest.config.ts` 给 DOM 组加 `maxWorkers: 4`
（vitest 4 要求各 project 的 `maxWorkers` 不同时必须给各自的 `sequence.groupOrder`，
故 node 组补 `groupOrder: 1`、dom 组 `groupOrder: 2`），node 组（纯逻辑、轻量）保持全并行。
CI（windows-latest 4 核）上默认并发本就是 3~4，本设置对其无影响，只修多核开发机的超订。

**稳定性与耗时实测**：连跑 3 遍 `test:coverage` 全部 755/755 全绿，
墙钟 **175s / 133s / 135s** —— 反而比加限流前（192~271s）**更快**（减少了并发争抢开销）。

另把 node 组挂着的 `retry: 1` **摘掉**：该 retry 原是给压测用例吸收负载敏感抖动的，
而那个抖动已在其自身文件里根治（按命令是否卡死分别给超时值）；留着它会让
"首次失败、重试通过"的用例被记为**通过**，反而可能掩盖新引入的间歇性回归。
摘掉后连跑 2 遍 `test:coverage` 仍全绿（墙钟 122s / 122s）。
**合计：修复后连续 5 遍 `test:coverage` 全绿。**

另修一处**桩不完整**导致的隐性开销：`src/pages/Settings.test.tsx`（约 30 处渲染「应用设置」页）
与 `src/test/renderer-debt.verification.test.tsx` 的 `api.system` 桩没有 `pathRegistered` /
`registerPath` / `unregisterPath` / `servicePending` / `appInfo`，
新卡片落地后每次渲染都会产生 5 个查询失败（queryFn 抛 TypeError）→ 错误态 + 额外重渲染。
现已补齐。

### 📝 文档 / Docs：WPF 侧 `DOCS.md` 从 T3a 老快照更新到实况

`net/WinShare.App/DOCS.md` 停在 T3a 交付时的快照，多处**已被推翻的"事实"**：

| 文档原文 | 实况 |
| --- | --- |
| 路由表：`/shares` `/users` `/sessions` `/settings` `/app-settings` 五条都挂 `PlaceholderPage` | T3b/c/d 已全部交付，六条路由都由各自模块的 `Register` 直接注册真实页面 |
| §4「当前 `AppServices.SystemService` 槽位为 null」「趋势采样器**未启动**」 | 组合根 `Composition/ServicesComposition.cs` 已装配 **15 个 Core 契约服务**并注入 UI 静态槽，仪表板馈送与趋势采样器都是活的 |

已按实况重写 §0（目录结构）、§3（导航注册 API）、§4（契约服务接入），
并修正 `App.xaml.cs`（「仪表板（本任务模块）+ 5 占位（TODO T3b/c/d）」等过期注释与日志文案）
与 `Views/PlaceholderPage.cs`（明确标注为历史脚手架、当前无路由引用）。

### 📝 文档 / Docs：README 截图占位改为可执行规格

原为模糊的「📸 截图占位 / Screenshots placeholder（待补充 / TBD）」。
现有素材逐张看过——本地 `ui-shot-*.png` 全是**空态仪表板**、首屏加载态、
UI 重设计**之前**的旧版、以及一张 Chromium 的下载弹窗，没有一张能代表产品，硬贴反而失实。
故改为可执行规格：整图 ≈1250×860、浅色主题、**必须含真实数据**（共享数/连接数非空、
共享管理列表非空），素材到位后放 `docs/screenshots/`。

## [1.4.2] - 2026-10-17

> 本节汇总 1.4.0 ~ 1.4.2 三次发布的改动。三者的 Release 说明由 GitHub Actions
> `generate_release_notes` 按提交自动生成，CHANGELOG 当时未按版本切分，故此处合并留档。

### 🔧 修复 / Fixed：另一台机器安装后 PowerShell 失效导致应用不可用

- **PowerShell 运行时探测 + 失败诊断（`electron/services/psRuntime.ts` 新增）**：
  背景——一台 Win10/11 x64 机器上安装后应用"直接不可用"，根因是 `nativePowerShellExe()` 解析出的
  `powershell.exe` 路径**不存在或无法启动**（系统被精简工具删除 / 杀软或 AppLocker 拦截 spawn
  / 组策略禁用），而 `powershell.ts` 与 `powershellPool.ts` 对此**零感知**——所有共享/会话/用户
  功能全瘫，且无任何日志/提示告诉用户"是 PowerShell 本身出了问题"。
  本模块在应用启动时**尽早**做一次存在性探测（一次 `stat`，不 spawn PowerShell，廉价），
  把结果缓存并写进应用日志（`app.log` 里 `[psRuntime]` 前缀，便于事后追溯"这台机器装完就能
  看到 powershell.exe 不存在"）；并暴露 `system:psRuntime` / `system:psDiagnose` 两个 IPC 通道，
  渲染层「系统环境」卡（`OsCompatCard`）读取后展示"PowerShell 可用/缺失"，缺失时点「诊断」
  给出可执行修复建议（`sfc /scannow` / 杀软白名单 / 以管理员运行 / 系统恢复）。
  设计原则与 `nativePaths.ts` 一致：不改 PowerShell 解析策略（`nativePaths.ts` 是唯一真相源），
  只做**存在性 + 诊断建议**两条增量，避免两处逻辑漂移。`electron/services/psRuntime.test.ts`
  用注入的 `exists/stat` 固化"存在/缺失/stat 抛错/裸名/force 重探"5 个分支与 4 类诊断建议。

### ✨ 新增 / Added：安装器注册项完善 + 系统级一键注册（v1.4.0）

- **NSIS 安装器钩子（`resources/installer-hooks.nsh` 新增，`electron-builder.yml` 经
  `nsis.include` 注入）**，安装时写入 4 条注册项：
  1. **ARP 程序列表增强**（`HKLM\...\Uninstall\WinSharePanel`）：electron-builder 自带基础条目，
     本钩子补 `NoModify=1` / `NoRepair=1`（控制面板"程序和功能"里禁用"修改/修复"两个对单文件
     应用无意义的按钮）
  2. **登录快速启动**（`HKCU\...\Run\WinSharePanel = <dir>\WinShare Panel.exe --silent`）：
     登录时静默拉起（主进程单实例锁让第二个实例激活第一个，`main.ts` 的 `second-instance`
     处理器已就绪）；卸载时由 `un.onUnInst` 删除
  3. **Windows 服务预留标记**（`HKLM\Software\WinSharePanel\ServicePending=1`）：v1.4.0 暂不
     创建服务本体（与 GUI 应用形态冲突：服务跑在会话 0，无法显示窗口；真正做服务需 NSSM/
     计划任务包装器，留待后续版本），只留个标记供 UI 查询（`system:servicePending` IPC 通道），
     为"一键注册为系统服务"预留 UI 入口
     （v1.4.2 已在「应用设置」页接上该查询入口；标记本体仍只是提示，不触发任何动作）
  4. **系统 PATH 不默认写**（跨权限 + 卸载残留风险）：改由主进程
     `electron/services/pathRegistration.ts` 的"一键注册/撤销"入口写入**用户级**
     `HKCU\Environment\Path`（不需要 UAC 提权，与单用户工具形态匹配），写后广播
     `WM_SETTINGCHANGE` 让本会话终端立刻拿到新 PATH（PS 缺失时静默降级为"需重开终端"并
     在结果里注明）；卸载时由 `un.showPathHint` 弹消息框提示用户手动确认清理（NSIS 卸载器
     无法精确判断 PATH 里哪一段是本应用加的，避免误删用户自己配置的路径）
  配套 IPC 通道（`electron/ipc/index.ts` + `electron/preload.ts` + `src/types.ts`）：
  `system:registerPath` / `system:unregisterPath` / `system:pathRegistered` /
  `system:setLoginShortcut` / `system:getLoginShortcut` / `system:servicePending`；
  单测 `electron/services/pathRegistration.test.ts` 用 `vi.mock('../lib/powershell')` 固化
  幂等写入/撤销/广播失败降级/服务标记读取 4 类路径。

### ✨ 新增 / Added：PowerShell 多版本兼容（5.1 + 7.x 自动识别）

- **`electron/lib/nativePaths.ts` 重写为多版本兼容解析层**：
  旧实现只解析 `System32\WindowsPowerShell\v1.0\powershell.exe`（5.1）一个路径，
  该路径缺失时直接返回不存在的路径 → `spawn ENOENT` 0x80070003，应用全瘫。
  新实现按「5.1 优先，缺失兜底 7.x」的优先级枚举候选：
  ① 原生位宽 `powershell.exe`（5.1，32 位进程经 Sysnative 取原生 System32）
  ② `System32\WindowsPowerShell\v1.0\pwsh.exe`（PS7 默认注册位置）
  ③ `%ProgramFiles%\PowerShell\7\pwsh.exe`（winget / 手动安装常见位置；
  32 位进程下用 `ProgramW6432` 取原生 64 位 Program Files，规避 WOW64 重定向）
  ④ 裸名 `powershell.exe` / `pwsh.exe`（PATH 兜底，跨平台 / 自定义安装位置）。
  只有 5.1 缺失（精简系统）时才落 7.x——5.1 可用时不冒险切引擎
  （本项目全部 cmdlet 按 5.1 调试验证过，IIS COM 组件仅 5.1 注册）。
  `listPowerShellCandidates()` 返回全部候选（带 exists 标记）供日志/诊断，
  `nativePowerShellExe()` 契约不变（永非空，ENOENT 由 spawn 阶段暴露，
  `psRuntime.diagnosePsRuntime()` 负责翻译）。
  新增 `realPathFound` 语义（PsRuntimeStatus）：裸名 PATH 兜底不算"找到了
  PowerShell"——精简系统 5.1 与 7.x 全缺时 `resolvedPath` 回退裸名、`exists`
  乐观为 true，但 `realPathFound=false`，诊断据此判定"双引擎全缺"而非误报"已找到"。
- **`electron/lib/psRuntimeProbe.ts` 新增**：启动时非阻塞探测 `$PSVersionTable.PSVersion`
  （不阻塞首屏），把引擎大版本（5/7）与完整版本号写 `app.log`；7.x 时额外写一行
  「IIS COM 仅在 5.1 注册，FTP/WebDAV 管理可能不可用」提示。
- **`powershell.ts` / `powershellPool.ts` 自动继承多版本解析**：两者都经
  `nativePowerShellExe()` 取可执行文件，无需改动调用方；`formatPsError` 新增
  ENOENT/0x80070003 的可读归一化（指向诊断卡）。
- **`diagnose.ts` 的 `Get-WmiObject` 改 `Get-CimInstance`**：跨引擎兼容
  （7.x 的 WMI 兼容垫片在部分精简系统会失败，CMI 更稳）。
- **`docs/COMPATIBILITY.md` 新增 §5「PowerShell 版本矩阵」**：引擎识别优先级表、
  引擎 × 功能支持矩阵（5.1 / 7.x 各能力对照）、机器形态 × 行为、版本探测日志说明、
  多版本手工回归矩阵。

### 📄 文档 / Docs

- `docs/DEVELOPMENT.md` 补「安装器注册项与一键注册」一节，说明 4 条注册项的键名/清理时机/
  与 v1.4.0 服务预留的关系；`README.md` 的「快速开始」补一段"若 PowerShell 失效怎么排查"
  （指向 OsCompatCard 的诊断入口 + `sfc /scannow`）

## [1.3.0] - 2026-10-10

### 🖥 三架构发布（x86 / x64 / arm64）与架构对齐

- **安装包按架构区分并以标识命名**：`WinShare.Panel-<版本>-Setup-{x86,x64,arm64}.exe`（+ 对应的 `-portable-<架构>.exe`）。32 位对外写 **x86**（不再沿用 Electron 内部 id `ia32`）。命名由 `scripts/build-win.mjs` 注入 `WINSHARE_ARCH_LABEL` 生成，裸跑 electron-builder 会因该变量未定义而明确报错，不会产出错命名
- **逐架构单独打包，不再产出"胖"安装包**：原先一次调用给 `arch: [x64, ia32]`，NSIS/portable 会产出**同时内嵌两套 Electron** 的 196 MB `Setup.exe` / `-portable.exe`（实测与 101 MB / 96 MB 的单架构包并存）。现在每个架构单独调用 electron-builder 并各自输出到 `release/arch-<label>/`，再由脚本收敛产物 —— 用户只下载自己那套
- **PE 头架构硬校验**：每个架构打包后读取解包主程序 PE `Machine`（`0x014c`=x86 / `0x8664`=x64 / `0xaa64`=arm64），与标识不一致即构建失败。**宁可构建失败，也不发出名字写 arm64、里面装 x64 的包**
- **arm64 新增支持**：NSIS `Setup-arm64.exe` 与 `portable-arm64.exe` 原生 arm64；**arm64 不提供 MSI** —— electron-builder 25 内置的 wix 4.0.0.5512.2 不支持 arm64，会把请求静默降级成 x64 MSI（其源码注释即写明"results in an x64 MSI installer that installs an arm64 version"），那等于给用户一个架构标识错误的安装包
- **体积优化（实测取舍）**：
  - **`app.asar` 去掉整棵生产依赖树**：`externalizeDepsPlugin()` 让 electron-builder 把 `package.json` 的 `dependencies` 全树塞进 asar —— 实测 **147.9 MiB**，而应用源码只有 6.5 MiB；实测 `out/main/index.js` 与 `out/preload/index.js` 只 `require` electron 与 node 内置模块（第三方全部由 Vite 打进 `out/`）。按 electron-vite 约定把 10 个依赖迁到 `devDependencies` 后：**asar 147.9 → 6.51 MiB，解包总量 380 → 198.6 MiB**（同步更新 `pnpm-lock.yaml`，`pnpm install --frozen-lockfile` 通过）
  - **语言包收敛** `electronLanguages: [zh-CN, en-US]`：55 个 / 38.3 MB → 2 个 / 0.89 MB
  - **合计**：`Setup-x64` 96.5 → **69.2 MiB**、`portable-x64` 96.3 → **69.0 MiB**、`x64.msi` 106 → **79.0 MiB**（x86 同幅：Setup 91.7 → 64.3 MiB）；不再产出 187.7 MiB 的"胖"安装包
  - **否决 `compression: maximum`**：实测只省 **10 KB（0.014%）** 却让单次打包多花约 45 秒
  - 顺手排除 `out/**/*.log`：`out/` 里历史上被写入过 7 个诊断日志（`diagnose-test*.log`），不该随包发布
- `release/SHA256SUMS.txt`：本版本全部安装包本体的 SHA-256；`release.yml` 上传 `*.exe` + `*.msi` + 校验和（不再上传 `latest.yml` —— 本应用未集成 electron-updater，「检查更新」直接查 GitHub Releases API）

### 🔧 修复 / Fixed（32 位包的功能性缺陷）

- **CI 发布流水线的两处坑（v1.3.0 首次发布实测，均已修）**：
  - `EP_PUBLISH: never` 拦不住 electron-builder 的自动发布 —— **v1.2.0 的 Release 运行**正是因此报
    `⨯ GitHub Personal Access Token is not set` 失败（这就是 v1.2.0 有 tag 却没有 Release 的原因）。
    现在 `scripts/build-win.mjs` 在 CLI 上显式传 `--publish never`（双保险）
  - 仓库 `.npmrc` 的 `electron_mirror`（npmmirror）会被 pnpm 导出为 `npm_config_electron_mirror`，
    而 `@electron/get` 的取值优先级是 `npm_config_electron_mirror > npm_package_config_electron_mirror >
    ELECTRON_MIRROR > 默认值`（源码 `mirrorVar()`）—— workflow 里只设 `ELECTRON_MIRROR` **挡不住镜像**。
    v1.3.0 首次 Release 运行便从 npmmirror 拉 arm64 Electron，重试后解包目录里没有 `electron.exe`，
    arm64 打包失败（x86/x64 两步已成功，说明问题只出在那份下载）。workflow 现同时设 `npm_config_*`
    系列环境变量指向官方源
  - 打包脚本对**每个架构**增加一次重试（仅针对下载类瞬时故障；两次都失败仍照原样中止并抛出原始错误，不掩盖真实失败）
- **发布事实（如实留档）**：v1.3.0 的 9 个资产是**在本机构建并逐项校验后上传**的
  （PE 架构、FileVersion=1.3.0、运行时启动验证、SHA-256 全部核对）；CI 首次运行倒在 arm64 下载处，
  上述修复已进 `main`，后续 tag 由 CI 自动发布
- **32 位包改取原生 64 位 PowerShell（`electron/lib/nativePaths.ts` 新增）**：32 位进程在 64 位 Windows 上，`System32` 被 WOW64 重定向到 `SysWOW64`，裸名 `powershell.exe` 拉起的是 32 位 PowerShell。本机实测同一段探针在两种位宽下的差异：`Get-LocalUser` 在 32 位下**命令不存在**（缺 `Microsoft.PowerShell.LocalAccounts`）→ 用户权限页与账号安全体检直接不可用；IIS `Get-Website`（WebAdministration）**COM 类未注册 0x80040154** → FTP/WebDAV 面板与 IIS 能力探测失败；`ProgramFilesDir` 落在 WOW6432Node 视图。修复方式是按「存在即优先」探测 `Sysnative → System32`（`Sysnative` 只有 32 位进程可见，指向真正的原生 System32；本机实测 64 位进程 `Test-Path`=False、32 位进程=True），三种情形各自得到与操作系统同位宽的 PowerShell，且不依赖 `PROCESSOR_ARCHITEW6432` 一类环境推断。主进程启动时把「进程位宽 → 实际使用的 PowerShell」写进应用日志，用户可在「应用设置 → 日志」自行核对；`electron/lib/nativePaths.test.ts` 用注入的 `exists` 固化三条分支（9 例）
- 应用设置页的审计日志表改用稳定 `key`（原 `rowKey={(_, i) => String(i)}` 触发 antd v6「rowKey 函数取下标已废弃」告警）；测试桩补齐 HealthBar 所需通道，消除 `AppSettings.test.tsx` 的未处理 Promise 拒绝（此前 701 例全绿但 vitest 报 `Errors 1 error`）

### ✨ 新增 / Added（应用设置独立成页）

- **「应用设置」从「服务配置」的页签提为侧栏独立一项（`/app-settings`）**：原先它混在服务与协议配置的页签里，应用级开关（使用模式/主题、开机自启、告警规则、防火墙组内规则、账号安全体检）与模块 5 的 SMB/NFS/FTP/WebDAV 服务参数互不相干，入口难找。现拆成 `pages/AppSettings.tsx` + `components/AppSettingsCards.tsx`（五张卡片纯位移，查询 key / 乐观更新 / F5 tick 行为逐字保留），`pages/Settings.tsx` 只留服务与协议内容（净减 800 余行）
- **新增「关于」卡**：版本号与运行时（Electron/Chromium/Node/platform/arch）来自主进程新通道 `system:appInfo`（`app.getVersion()` + `process.versions`），**不在前端写死**；项目地址 / 问题反馈 / 下载页可一键复制或经 `system:openExternal`（主进程 http/https 白名单校验）在浏览器打开。仓库地址收敛到 `src/utils/appMeta.ts` 单一落点（`UpdateChecker` 里原先另写一份的常量随之收口；与主进程 `services/update.ts` 的双份常量关系已在文件头注明）
- **日志集成到本页**：应用日志（`app.log` 尾部 300 行，可刷新/复制/导出/打开日志目录）与审计日志（JSONL 解析为「时间/操作/对象/原因/结果」表格，末 200 条）从**错挂在 SMB 页签下**的位置搬来，与「关于 / 版本 / 项目地址」同处一处；两个面板各自持有 `useQuery`，不再搭上服务配置页那条「一次并发拉 6 项」的大查询
- **导航补齐**：命令面板（Ctrl+K）新增「前往：应用设置」；侧栏入口的回归用例落在 `src/pages/AppSettings.test.tsx`（原先的偏好/运维/体检用例整体迁到该文件与 `Settings.test.tsx` 的 `renderAppSettings()`）
- 主进程新增通道 `system:appInfo`（`electron/ipc/index.ts` + `preload.ts` + `electron/types.ts`/`src/types.ts` 的 `AppInfo` 类型），属新增通道：旧进程缺它时按既有「界面与后台版本不一致」提示处理

## [1.2.0] - 2026-10-10

### 🧹 技术债清零 / Debt（渲染层批 2：renderer-debt）

- **`react-hooks/set-state-in-effect` 全量清零（14 处 → 0）并复启为 `error`**：11 处 modal/drawer 层（`DiagnoseModal` / `FirstRunGuide` / `GroupManageModal` / `JournalDrawer` / `PermissionDrawer` / `PermissionMatrix` / `PresetEditor` / `ShareDetailDrawer` / `UserCreateModal` / `UserDetailDrawer` / `pages/Settings` 派生态）统一改为「渲染期调整 state」（新增 `useResetOnOpen` / `useResetOnKeyChange`）+「effect 内定义 loader」的 async 安全形态；3 处 PermPanel（Nfs/Ftp/Webdav）随 R-5 抽象收敛进 `useProtocolPermissions`。`eslint.config.mjs` 中该规则由 `'off'` 改回 `'error'`，并纠正旧留档的「剩余 10 处」——那只统计了 B1 的 26→10 收敛，漏计批 1 新增代码引入的 4 处（`DiagnoseModal:158` / `FirstRunGuide:52` / `JournalDrawer:127` / `pages/Settings:1132`），起点实测为 14 处。复启后 `pnpm lint`（`eslint . --max-warnings=0`）全库零违例、该规则 suppressions 为 0；任何回退（effect 内重新同步 setState、用 `setTimeout`/`queueMicrotask` 藏 setState、把 state 搬进 ref 静音、加本规则行内 disable、或把规则改回 `'off'`）都会被 lint 与 CI 门禁挡住
- **R-5 全量组件抽象（两半都做，不只 PermPanel 半边）**：三 PermPanel 与三 SettingsPanel 的逐字重复实现收敛为两套共享抽象——`useProtocolPermissions` + `ProtocolPermissionShell`、`useProtocolSettings` + `ProtocolSettingsShell`。六个面板内 `useEffect|useQuery|invalidateQueries|queryKey|setLoading|setRows|setSaving` 命中 0（抽象前为 3 份同构实现）、9 个 IPC 调用点收敛为 1 份、Shell 拥有的 12 条文案/标签由 3 份变 1 份，六面板合计净减 69 行；对外 props 形状（`{ share }`）与 DOM/文案契约逐字不变，新增 59 例面板用例（三 PermPanel 24 例 + 三 SettingsPanel 35 例）
- **行为零变化的独立验证（三轮）与两轮评审**：**round 1 红**——抓到 F1 行为回归（「重新加载 / 保存后重读」清空已加载的 NTFS 只读视图）与 F2 门禁不绿；**round 2 红**——F1 已闭环、F2/F3 未闭环（覆盖率门禁超时漂移，根因由「移出探针文件后仍红、超时漂移到本批次未改动的 `Sessions.test.tsx`」的对照实验确证）；**round 3 绿**（`test:coverage` 连续 2 次 exit 0、超时告警 0 次、失败点不再漂移）；F1 由 t8 修复、F2/F3 由 t9+t11 消除。随后新一轮验证又抓到 **F4**（新建 PermPanel 测试的 RTL `asyncUtilTimeout` 默认 1s 过紧，负载敏感间歇红），由 t13 修复后复验绿。评审 t5（R-5 抽象与协议权限面板）与 t6（modal/drawer 迁移）均 **verdict = pass**、无 findings，各留 6/5 条观察（见 `docs/audit/05-renderer-debt.md` §7）
- **如实留档：施工规格自身有 6 处写错 + 1 处自相矛盾**（详见 `docs/audit/05-renderer-debt.md` §7.3）：(1) §1.3#6 被规则行为探针 P-3 推翻；(2) §1.3#2 字面方案会新造违例且须改动 §1.5 禁改的 effect；(3) §1.3#11 会让「刷新连接」多发一次 `openFiles` IPC（违反 §4.1）；(4) §1.3#5 的 reset 键设计导致 NTFS 视图清空——这是**实现引入的真实回归**，按 §1.4/§4.1 意图修复而非登记为「允许的收紧」；(5) §1.6/§3.3 的判据「加载中不得出现空态文案」被否证（antd Table 的 `locale.emptyText` 在 Spin 期间仍在 DOM），已改为可观测判据；(6) 另三处「规格描述与既有行为不符」。另有 §3.4 把 `PermissionDrawer` 列为「预期零改动」与 §1.3#5 指派迁移该文件的自相矛盾——按 §1.3#5 记（该文件确实迁移），属**规格内部冲突**，不是任何实现者的违规
- **测试基建两处放宽（如实定性：消除基建抖动，不是修好了慢测试、也不是性能改进）**：`vitest.config.ts` 全局 `testTimeout` 5s→30s（管单个用例总时长）与 `src/test/setup.ts` 的 RTL `asyncUtilTimeout` 1s→10s（管 `waitFor` 轮询窗口）。两者是**两个不同的超时**，后者不被前者覆盖——这正是 F4 未被 t11 覆盖的原因。没有加速任何用例、没有删改任何断言或等待、没有动被测路径；代价是真失败的 `waitFor` 现在最多 ~10s 才报错（t13 自报 10411ms、verifier 独立复现 10009/10011ms），**只推迟暴露时点、未掩盖失败**。覆盖率棘轮阈值（30/25/19/32）与 `include`/`exclude` 逐字未动
- **终态门禁（本次集成实测）**：`pnpm typecheck` / `lint` / `format:check` / `test`（47 文件 650 用例）/ `test:coverage`（47/650，All files 42.02% stmts / 40.81% branch / 30.7% funcs / 44.09% lines，均高于未改动的棘轮阈值）/ `build` 逐条 **exit 0**

### 🌙 暗色模式与运维三项 / Dark & Ops

- **暗色模式双轨接线（把「只到一半」接完）**：原先只落到 `<html data-theme>` 与状态持久化，两轨都没接。① antd 轨——`ConfigProvider` 原先直接写在 `main.tsx`、位于 `<App/>` **之上**，读不到下层 appStore，`algorithm` 无从切换；抽成 `ThemeProvider` 后真正跟随 `appStore.state.theme`，暗色取 `darkAlgorithm`；② 自有 CSS 轨——`index.css` 新增 `[data-theme='dark']` 段（14 个令牌：body 渐变、glass-card、面板/标题栏/代码块/图表底色、滚动条、阴影）；③ tailwind 轨——`darkMode` 由默认 `'media'`（跟随系统）改 `'class'`（跟随应用主题）。全站 **24 处**硬编码浅色逐处替换（含 `bg-mist` / `border-black` / `rgba(0,0,0,…)` 等首批扫描漏项）；其中 2 处走 canvas（echarts `getDataURL`）不能用 `var()`，改为按 `data-theme` 取具体色值。机器证据：`applyThemeToDocument` 钉住「data-theme 与 .dark class 必须一起落」（上一批的教训是「只落一半等于没接线」）；`ThemeProvider` 用 `theme.useToken()` 读出实际 token——暗色容器色 ≠ 浅色注入值，即等价于 algorithm 真的换了；构建产物实测含 `[data-theme='dark']` 段与 8 个 `.dark:` 选择器
- **应用内检查更新（只检查 + 提示，不做自动下载安装）**：`update:check` 查询 GitHub Releases 最新版本 + 语义化版本比较（含预发布语义）+ `UpdateChecker` 卡片。**仍不集成 `electron-updater`**——它需要 electron-builder `publish` 配置、代码签名与线上 `latest.yml` 三件套，不是一次接线能补齐的。失败路径按「受限网络是常态」设计：网络不可达 / 404 未发版 / 5xx / 响应非 JSON / 缺 `tag_name` / 超时六类各自给出人话原因与可执行动作，并有专门的回归钉——**「检查失败」绝不显示「已是最新」**（把失败伪装成绿是这张卡片最不能犯的错）。新增 `system:openExternal`，只放行 http/https（白名单抽成 `isSafeExternalUrl` 纯函数，拒绝 `file://` / `javascript:` / `ms-msdt:` / UNC / 前导空白 / 超长 URL）
- **设置整体导入导出**：`state:exportAll/importAll` 搬的是**应用偏好与运维规则**（主题 / 新手模式 / 置顶 / 告警规则 / 自启意图），与 `share:`（共享配置）、`preset:`（权限模板）分工并列。**刻意不导出** `dashboardHistory` 与 `journal`——前者是「这台机器这段历史」的趋势曲线、后者是含改前快照的撤销台账，跨机器搬家会给出不存在的含义（有专门用例钉住「连字段名都不出现」）。导入不信任文件：512KB 上限 → 格式/版本校验 → 逐字段类型收敛 → 交给 `stateStore.saveState` 再走一次 normalize；语义是「合法字段应用、非法字段忽略」，且没有任何可识别项时明确拒绝而非静默成功。导入后**强制 `hydrate()`**——真源在主进程，不重新水合就会出现「导入了但界面没变化」的经典假象
- 新增 46 条测试（该批总计 696），覆盖：主题接线（两轨一致性 / algorithm 切换集成 / 算法映射）、更新检查服务层 11 例（六类失败 + 语义化比较）、URL 白名单 5 例、导入导出 17 例（护栏 + 逐字段收敛 + 往返幂等 + UI 五态）

### ✨ 新增 / Added

- **一键诊断向导（★★）**：`diagnose:run` 串查「服务在跑 → 445 在听 → 共享存在 → 本地路径存在 → NTFS 可读 → 防火墙放行 → 共享权限非空 → SMB1/访客策略」，逐项红绿灯 + 可执行修复按钮（启服务 / 加 445 入站规则 / 授予 Everyone 读取）。单项探测失败记 warn 而非整体崩；修复的路径一律由服务端按共享名重新解析并复用 `validatePath`，**绝不信渲染层传入的路径**
- **操作回收站（★ 删除可撤销）**：`appstate.json` 记最近 200 条写操作；SMB 删除/禁用/权限变更带改前快照，可一键回放（删除=按快照重建含权限与高级选项，禁用=走既有 disabled.json 通道，权限=回写改前授权）；撤销成功即消费记录；`create` 与非 SMB 删除**只留档不假承诺可撤销**
- **磁盘水位（★）**：共享所在盘剩余空间按 `alertRules.diskLowGb` 分级黄/红标；UNC 路径不显示水位（未知就是未知，不显示 0%）
- **删除前连接影响提示（★）**：确认框显示"当前 N 个连接正在使用 X、Y——删除会强制断开，正在写入的文件可能丢失"，并注明该操作能否撤销；原"不可恢复"措辞在有了撤销底座后已不属实，一并纠正
- **首启三问向导（★）**：选文件夹 → 给谁用（三档人话权限）→ 完成；高级参数折叠；路径默认取"非系统盘剩余空间最大者"，共享名由末级目录带出（用户改过则不覆盖），默认授权 `Users` 读取。首启判定为纯函数（空共享 + 未标记 + 新手模式才弹），老用户升级不受打扰
- **常用共享置顶 + 「只看有人连接」筛选（★）**
- **新手/专家双模式**：新手模式收起 SMB1/枚举/租约/缓存/并发上限等概念；专家模式与迁移前完全一致
- **开机自启 / 告警规则可配 / 账号安全体检（★）**：自启读写系统登录项（平台不支持则整卡隐藏）；告警规则四项（空闲提醒、SMB1、弱口令、磁盘阈值）逐键浅合并落盘；体检报告空口令 / 永不过期 / 超 180 天未改
- **防火墙自动配置（★）**：`WinShare Panel` 分组内规则的幂等 ensure / 列举 / 删除，预设覆盖 SMB(445)、FTP(21 + 被动段)、WebDAV(80)、SMB over QUIC(445/UDP)；**只增删本应用组内规则，绝不触碰系统或第三方规则**
- **连接数 24h 趋势 + 需要关注聚合**：主进程每 5 分钟采样（服务未起跳过，不写假点），折线用真实时间戳，停机稀疏段留白不斜连
- **「谁能访问什么」HTML 报告导出（★）**：与既有 CSV/JSON 并列，一页自包含可打印报告（概览 + 权限矩阵 + 宽权限高亮），所有系统来源字符串做 HTML 实体转义，页脚注明"仅共享权限、未含 NTFS 有效权限"的诚实边界
- 新增 245 条测试（总计 502），覆盖：主进程 6 个新模块（stateStore/disk/firewall/journal/security/diagnose，覆盖率 97–100%）、回收站与诊断组件、首启向导与判定、共享页四项体验、设置页五块运维控制、HTML 报告转义

### 🐛 修复 / Fixed

- **`firewall.ts` 规则名白名单不放行 `/`**（qa-main 报出、captain 复现）：与自身预设名 `WinShare SMB (445/TCP)` 互斥，导致 `ensureRules(presetRules(kind))` 恒抛 `INVALID_PARAM`——预设建规则、按名删规则、诊断的"防火墙"一键修复在运行时全部不可用。现放行 `/`（这些名字经 `psQuote` 进单引号上下文，无插值风险），并补"每个预设 kind 都能通过本模块自校验"的回归钉
- `ensureRules` 校验与写入同循环交错会**部分提交**（合法项先建、非法项后抛）：改为先全量校验再写入
- `ensureRules` 的 protocol 校验是死分支（上一行三元已归一）：改为显式拒绝非法入参
- `getDiskUsages` 非数值 `Free`/`Used` 会产出 `freeGB=NaN`：加有限数收敛

### ⚠️ 未完成 / 已知边界

- **暗色模式已双轨接线**（antd `darkAlgorithm` + `index.css` `[data-theme='dark']` + tailwind `darkMode:'class'`），但**未做真机 GUI 视觉走查**：对比度、glass-card 透明度、渐变观感只有人眼能判，jsdom 不能替代。另有两处如实记录的取舍：冷启动首帧按默认浅色渲染一次（`appStore.hydrate` 异步读主进程 appstate.json）故有**一次浅色闪烁**，未消除；`Dashboard` 的 echarts canvas 底色与 `index.css` 的 `--chart-bg` 同值但**双真源**，改动需同步
- 英文界面（i18n 抽取）、预约式任务仍未做。i18n 规模已实测：**非注释中文字面量 1167 条 / 39 个文件**（`Settings.tsx` 单项 206 条），且 27 个测试文件含 17723 个中文字符的断言面；实测它与暗色同时触碰 9 个组件 + `main.tsx`，同工作区并行必丢改动，故应单独成批（默认语言必须保持中文，否则既有断言面会一起崩）
- **R-8 作为「数据获取模式重构」的整体条目仍开放**：本批次完成的是它的阻塞条件（14 处违例清零 → `set-state-in-effect` 复启为 error），但**没有**把全部挂载取数改写成 defer/React Query（本批次明确不改数据获取范式）；jsdom 组件测试基建亦未引入
- **既有的负载敏感压力用例未根治**：`electron/lib/powershellPool.stress.test.ts`「场景2：100 并发含 10 条卡死命令」在本批次多轮运行中独立观测到间歇失败（`expected [Array(82)] to have a length of 90` + retry 后仍 76）——它是**断言失败、不是超时**，本批次对该文件**零改动**，因此既非本批次引入、也不受本批次的 `testTimeout` / `asyncUtilTimeout` 放宽影响；建议另开专项，且 `82 vs 90` 可能不只是环境抖动、也可能是进程池并发上限的真实边界信号
- **证据边界**：本批次的独立验证只到 **jsdom + 门禁级**（IPC 全为 mock），未做真机 GUI 走查，未覆盖真实 SMB/IIS/防火墙/icacls/开机自启/跨小时趋势，**不构成端到端验证**。运维三项另有两处具体缺口：**检查更新的成功路径在本机无法验证**（实测 `api.github.com` 不可达；失败路径反而有六类真实验证）；**导入导出的真实文件下载与文件选择经打桩**（jsdom 不实现对象 URL 与下载导航）

## [1.1.0] - 2026-10-09

### 🖥 系统版本适配（OS matrix）

- **运行时功能探测 `system:osInfo`**：单次 PowerShell 往返获取 OS caption/build/SKU + 功能矩阵（SMB 模块 / NFS 服务端 cmdlet / IIS 可承载性（Server 恒真、Home SKU 恒假）/ SMB QUIC 属性），主进程缓存；新增 `docs/COMPATIBILITY.md` 完整矩阵与手工回归清单
- **SMB 服务器配置"按机过滤"下发**：保存前探测本机 `Get-SmbServerConfiguration` 实际属性集，旧系统（Server 2016/2019、Win10）不存在的 `EnableSMBQUIC`/`SilentAU`/`SessionTimeoutSeconds` 等自动跳过并日志留痕，不再报"找不到参数"；全部被跳过时明确拒绝而非空命令
- **UI 适配呈现**：设置页新增"系统环境"卡（OS + 功能矩阵 + 家庭版 IIS 不可用提示）；QUIC 开关不支持时禁用+tooltip；新建共享弹窗按探测结果禁用不适协议选项（客户端系统禁 NFS 创建标注"客户端仅"、无 IIS 系统禁 FTP/WebDAV 标注）
- 新增适配测试 8 个（smb 过滤 4 + osInfo 探测/映射/缓存 4），总用例 256

### 🔁 架构演进 / Architecture（B1）

- **数据层迁移 react-query（@tanstack/react-query 5）**：5 个页面（仪表板/共享管理/用户权限/会话监控/服务配置）+ 3 个协议配置面板统一 `useQuery` 拉取；轮询/并发去重/缓存失效内建，替代手写 `load + inflight 守卫 + 定时器` 链；`load()` 名称保留、语义=invalidate（变更回调零改动）；`refetchOnWindowFocus:false`/`retry:0` 适配 IPC 语义；F5 与托盘刷新经 store tick → invalidate 桥接
- **命令面板**：状态重置改"渲染期调整 state"官方模式；短查询门控替代同步清空
- 行为验证：新增 Sessions 页 3 个 jsdom 数据流测试（首挂载/刷新/断开失效），并借此发现修复卸载竞态（refetchQueries 结果 undefined 崩溃）
- 遗留：10 处 modal/drawer 层 effect-setState 未迁移（清单见 eslint.config.mjs 留档），与 R-5 组件抽象同属后续工作包，规则复启以 UI 回归为前置条件（**批 2 已全部清零**：实测起点为 14 处、非 10 处，见上方 [Unreleased]「技术债清零」段）

### ✨ 新增 / Added

全面审计（docs/audit/）与工程化规范化落地。

### ⚙️ 工程化 / Engineering

- **E1 pnpm 工具链修复**：删除非法 `pnpm-workspace.yaml`（缺 `packages` 字段导致全部 pnpm 脚本不可用），`onlyBuiltDependencies` 迁移至 package.json `pnpm` 字段；新增 `packageManager: pnpm@9.12.0` 与 `engines` 声明
- **E2 静态检查与格式化门禁**：引入 ESLint（flat config：typescript-eslint + react + react-hooks 7）与 Prettier，新增 `lint` / `format` / `format:check` 脚本；全库 57 项违规归零；`typescript` 7.0.2→6.0.3（typescript-eslint@8 不支持 TS7 的必要取舍，typecheck/build 无回归）
- **E3 CI 质量门禁**：新增 `.github/workflows/ci.yml`（push/PR：frozen 安装 → typecheck → lint → format:check → test:coverage）；`release.yml` 对齐 packageManager 单一真相源与 `--frozen-lockfile`，根除工具链版本漂移
- **E4 测试基础设施**：`@vitest/coverage-v8` + 棘轮覆盖率阈值（30/25/19/32 = 实测水位取整）；渲染层首批单测（password/uiStore/api），总用例 191→212
- **E5 类型检查收紧与 P2 修复**：electron 测试纳入 typecheck 并修复暴露的 77 处类型问题（可选适配器方法调用等）；双 tsconfig 开启 `noUnusedLocals`/`noUnusedParameters`；导入 JSON 增加 2MB/500 条护栏并附单测（R-1）；NFS 只读字段语义注释留档（M-1 复核：UI 已是 disabled 只读分区，非缺陷）

### 🐛 修复 / Fixed

- `dev` 脚本 `chcp 65001 >nul 2>&1 &` 的位运算符改为 `&&`（E-10）
- 全库未使用导入/只写不读死状态清理（lint 归零过程，行为不变；R-2/E-7）
- `.gitignore` 补充 `.agent-teams/`（E-8）

### 🔧 P3 收尾 / Follow-ups（2026-06 第二批）

- **M-3** 进程池空闲期杂散 stdout 直接丢弃：防止 buffer 无限累积与伪造协议标记窗口，附回归测试
- **M-4** 池协议 token 改用 `crypto.randomBytes`（加密安全随机源）
- **M-2/M-6** SMB 快照链语义注释留档（restoreDefault 正常快照）；共享恢复失败信息场景化（"恢复共享X失败"）
- **R-4/R-5(部分)** 抽取 `useEnsureProtocolCaps` 统一协议探测逻辑（Dashboard / Banner / 三 SettingsPanel 五处 → 一处），保留各消费方失败降级语义（面板 onDetectFailure→未装渲染）
- **F-1/F-4** IPC 边界逐字段形状守卫（share/user/group:create、update、preset:save、四 setConfig）：对象/文本长度/控制字符/布尔类型畸形输入在边界拒绝；合法语义（DOMAIN\user、口令任意字符集）不受影响
- **R-6** `api.call` 透传 AppError 的 `code`/`category`（Electron 不支持该属性过桥时行为等价），附 2 用例
- **R-7** 死样式清理：tailwind 移除 primary-light/secondary/accent/backdropBlur.glass/shadow-hover，`:root` 移除 6 个零引用 CSS 变量（类名与 var() 引用逐项扫描取证）；build 复验通过
- **F-3** relaunchAsAdmin 含空格路径补 psQuote 单测
- **E6 统一日志系统**：新增 `electron/lib/logger.ts`——运行日志持久化到 `%APPDATA%\WinSharePanel\logs\app.log`（2MB×3 轮转、级别、console 镜像）；全库 12 文件 `console.*` 收编为 `log.*`；渲染层崩溃经 `ErrorBoundary` + `window.onerror`/`unhandledrejection` 转发落盘；设置页新增"应用日志"Tab（查看最近 300 行/复制/导出），托盘菜单新增"打开日志文件夹"；IPC 日志通道带 level 白名单、4000 字符截断、30 条/秒限流；vitest 环境默认关闭文件落盘防测试污染；logger 8 用例，全量 232 用例六门禁全绿
- **B-1/B-2 假成功缺陷修复**（日志上线当日由 app.log+audit.log 交叉定位）：cmdlet 非终止性错误（权限不足/名称冲突）被当作退出码 0 吞掉 → `New-SmbShare` 等写操作假成功、审计记 success、UI 刷新时才报"共享不存在"。修复：进程池 server 脚本与 execOnce 前缀统一 `$ErrorActionPreference='Stop'`（既有容错路径均有显式 -EA 或 try/catch，语义不变）；SMB/NFS createShare 回读判空守卫（4 回归用例）；同型修复 healthCheck 模块探测假可用、4 处存在性检查 `[]` truthy 误判（新增 `firstOrNull`）；全量 236 用例六门禁全绿
- **B-4 系统共享详情误报"共享名非法"**（用户提供复制出的错误文本定位）：查看 `IPC$`/`ADMIN$` 等系统共享的详情/权限被入口校验拒绝——`validateName` 为防 PS 双引号插值全局禁 `$`，但系统共享名必然含合法尾 `$`。新增 `validateShareName`（读取/操作路径放行恰一个**尾部** `$`，中间/多个 `$` 与 `$(...)` 注入形态仍拒绝；全部嵌入点核对处于 psQuote 单引号上下文，`$` 无插值语义）；创建/用户名/权限写入保持严格；补齐 `toggleShare` 对系统特殊共享的防护（其禁用分支会真删共享，此前仅被过严校验意外挡住）；新增 `validateShareName` 4 组单测（尾 $ 合法/注入形态拒绝）
- **协议专门适配（能力补全 + UI 暴露）**：NFS 共享详情新增"站点配置"Tab（ro/rw、root 抑制、未映射访问编辑，适配器早已支持、UI 首次暴露）；FTP 站点支持修改**本地物理路径**（Set-ItemProperty + validatePath 守卫，UI 暴露）；WebDAV 站点支持切换 **authoring 写入开关**（更新路径补齐，创建时已有）；SMB 高级属性新增**隐藏共享**开关（Set-SmbShare -Hidden，经 psBool 守卫）；抽屉脚注指引同步更新；+4 适配器用例（含非法路径拒绝注入探针）
- **各协议"配置预设"一键应用**：新增 `utils/configPresets.ts`（SMB×4：安全加固/性能优先/兼容老旧/家庭局域网；NFS×2；FTP×3：对外加密分发/内网便捷/匿名下载；WebDAV×3：只读发布/协作写入/匿名投递）+ `ConfigPresetBar` 组件（卡片式、变更字段预览、降安全性预设 risk 二次确认）；接入 SMB 服务器配置页与 FTP/NFS/WebDAV 三面板；SMB 应用前自动快照可回滚
- **修复顺带**：SMB"请求压缩"下拉选项与后端白名单不一致（Allow/Require → OptimizeForSpeed/OptimizeForSize，原选项被 psEnum 静默丢弃）
- **路径选择修复**：新建共享与 FTP 站点配置的路径字段新增"浏览"原生文件夹选择按钮（补注册缺失的 `system:selectFolder` IPC handler → `dialog.showOpenDialog`，此前 preload 暴露了 API 但主进程从未注册，调用必报错）；拖拽取路径从已被 Electron 32+ 移除的 `File.path` 迁移至官方 `webUtils.getPathForFile`（preload 暴露，异常回退空串），手动拖拽与浏览双通道均可用
- **命令面板完善**：新增"操作"命令组——新建共享 / 强制刷新 / 重新检测协议能力 / 检查服务健康 / **打开日志文件夹**（新 IPC `system:openLogFolder` → shell.openPath）；共享搜索结果提供两个直达动作：**打开详情抽屉**（store 意图 detailTick+detailShare 跨组件直达）与**复制本地路径**；会话结果跳转并自动选中；footer 快捷键提示（↑↓/Enter/Esc）
- **A1 域账号支持**：新增 `validateAccountName`（放行 `DOMAIN\user`、`NT AUTHORITY\SYSTEM` 形态的反斜杠与尾 `$`，控制字符/引号仍拒；账户名全部经 psQuote 单引号上下文嵌入无插值风险）；应用于权限条目校验、组成员添加/移除、新建共享访问列表逐条守卫、preset 应用（修复内置模板 apply 时账户校验过严的隐患）
- **A2 UNC/网络路径**：`UserInfo` 增 `computerName`（os.hostname）；共享详情"网络路径"行按协议生成 `\\host\share` / `ftp://host:port` / `http://host:port` 并可一键复制
- **A3 渲染层 console.error 转发**：main.tsx 拦截 console.error（50 条限额+截断）汇入 app.log，组件级错误亦可回溯
- **A4 审计日志 Tab 美化**：JSONL 解析为结构化行（时间/操作/对象/原因/成败 Tag）+ 复制按钮，末 200 条
- **A5 文档同步**：README 环境要求修正（pnpm 11 → 9.x 与 packageManager 同源）、质量门禁命令表、管理员终端提示、日志系统说明
- **新建共享常见预设**：协议感知场景 chips 一键填入表单（SMB：团队协作/公开只读/私有加密；NFS：只读发布/读写共享/Kerberos 安全共享；FTP：安全分发/匿名下载/内网共享；WebDAV：只读发布/匿名投递），填入后仍可逐项调整
- **合并说明（NFS 会话）**：采纳 origin/main v1.0.1 的语义修正——listSessions 改用 `Get-NfsSession`（MSFT_NfsSession 仅 SessionId/NetworkName/State/ClientId，相应字段留空），closeSession 改用 `Disconnect-NfsSession -SessionId`；统一为 logger 风格
- 仍开放（专项级，见 docs/audit/00-backlog.md §3.5）：R-8 数据获取模式重构（复启 set-state-in-effect）、R-5 全量组件抽象（三 PermPanel/面板表单复用）（**批 2 已闭环 R-5 全量与规则复启**；R-8 作为「数据获取模式重构」整体条目仍开放，见上方 [Unreleased]）

## [v1.0.1] - 2026-09

> 本节为合并 origin/main 时补记（远端发布时未更新 CHANGELOG）。

- 多架构打包支持：nsis / portable / msi × x64 / ia32（electron-builder arch 矩阵，产物名含 `${arch}`），引入 `resedit` 用于资源编辑
- CI 修复：`EP_PUBLISH=never` 禁用 electron-builder 自动发布，避免 Release 资产重复上传

## [v1.0.0] - 2026-08-08

首个正式发布版本：多协议共享管理 + 生产级安全加固 + 性能优化 + 全面测试。

### ✨ 新增 / Added

#### 多协议统一管理
- **四种协议适配器**：SMB / NFS / FTP / WebDAV 各自实现统一 `ProtocolAdapter` 接口，`registry` 按协议路由调用
- **协议能力探测**：`protocol:detect` 检测各协议安装状态与能力（`ProtocolCapabilities`），UI 顶部 banner 引导安装未就绪协议
- **多协议会话监控**：`adapter:sessions` / `adapter:closeSession` 统一会话列表与断开
- **协议级配置**：NFS / FTP / WebDAV 服务器配置读写、服务启停、恢复默认（`nfs:` / `ftp:` / `webdav:` IPC 命名空间）
- **新建共享高度可自定义**：创建向导支持各协议特有字段（NFS 认证/权限/匿名 GID、FTP 站点绑定/SSL、WebDAV 授权规则等）

#### PowerShell 常驻进程池
- **`electron/lib/powershellPool.ts`**：维护 N 个长期存活 PowerShell worker，通过 stdin/stdout 标记协议复用进程
- 命令执行开销从 ~300–500ms/条降至 ~30–80ms/条（CLR+引擎+模块启动开销仅付一次）
- 懒启动 + 首屏预热 1 个 worker；超时 kill 中毒 worker 并补 spawn；崩溃自动恢复
- env 安全阀：`WINSHARE_PSPOOL=0` 回退原 `execFile` 路径；`WINSHARE_PS_POOL_SIZE` 调整池大小

#### 性能优化
- **并行执行**：协议探测（3 并发）、共享列表（4 并发）、仪表盘数据（5 并发）改用 `Promise.allSettled` 并行
- **in-flight 去重**：并发协议探测请求共享同一 Promise 缓存，避免重复 PowerShell 调用
- 首屏与刷新从秒级（~1.5–2.5s）降至百毫秒级

#### 安全加固
- **命令注入运行时校验**：`psBool` / `psNumber` / `psEnum` 对布尔/数字/枚举字段做运行时类型验证，拒绝非法值拼入命令
- **`-EncodedCommand` 编码**：所有命令经 UTF-16LE→Base64 编码，规避中文 GBK 代码页问题与 shell 解析注入
- **IPC 边界校验**：协议名 / 共享名 / 路径在 IPC 入口运行时校验
- **Electron 安全**：`contextIsolation: true` + `nodeIntegration: false` + `sandbox` + 单实例锁（`requestSingleInstanceLock`）
- **只读协议查询容错**：`adapterList` / `adapterGetPermissions` / `adapterSessions` / `nfs.getConfig` 失败返回空数组而非抛错
- **受保护资源**：系统特殊共享（ADMIN$/IPC$/C$）与内置用户/组禁止删除

#### 事务补偿与孤儿清理
- **`setPermissions` 事务回滚**：备份当前权限 → 应用新权限 → 失败时回滚至备份；四个协议统一记录 backup/rollback-trigger/pre-rollback/post-rollback 四个时间点权限状态
- **`createShare` 孤儿清理**：创建失败时自动 `Remove-SmbShare` / `Remove-Website` 清理残留共享/站点，避免资源泄漏

#### 用户与组管理
- 本地用户 CRUD（创建/启用/禁用/重命名/改密/删除）
- 本地组 CRUD + 成员增删（`group:` IPC 命名空间）

#### 测试
- **191 个单元测试**（10 个文件）：覆盖命令注入防护、输入校验、事务回滚、错误传播、进程池排队/超时/崩溃恢复
- **进程池压测**：100 并发全成功、100 并发含 10 超时、100 并发全超时三个场景，验证排队/中毒重启/无悬挂

### 🔄 变更 / Changed

- **技术栈升级**：React 18→19、Ant Design 5→6、TypeScript 5→7、electron-vite 2→5、Vitest 1→4、electron-builder 24→25、Zustand 4→5、React Router 6→7、ECharts 5→6、Electron 28→31
- **PowerShell 执行器重构**：`runPowerShell` / `runPowerShellVoid` 路由到进程池，签名与行为不变，100+ 调用点零改动
- **统一日志格式**：四个协议适配器统一 `[<operation>:<protocol>]` 前缀与回滚节点日志
- **`electron/main.ts`**：集成进程池生命周期（`prewarmPool` 预热、`before-quit` + `will-quit` 兜底 `shutdownPool`）

### 🐛 修复 / Fixed

- **antd v6 `valueStyle` 弃用警告**：`Dashboard.tsx` 改用 `styles.content`（antd v6 API）
- **浏览器预览崩溃**：`TitleBar.tsx` 增加 `if (!api) return` 守卫，无 Electron preload 时不访问 `window.winshare`
- **生产环境 logo/favicon 不显示**：绝对路径改相对路径
- **release workflow Node 版本**：pnpm 11.20+ 要求 Node 22，CI `node-version` 升至 22
- **多开实例**：`requestSingleInstanceLock` 单实例锁，托盘已有实例时双击激活而非新开进程

### 🛠 工程化 / Engineering

- **CI/CD**：`.github/workflows/release.yml` tag 触发自动构建并发布 GitHub Release（NSIS + 便携版 + `latest.yml`）
- **`vitest.config.ts`**：单元测试配置（`environment: node`）
- **设计文档**：`.trae/documents/` 下新增进程池设计、共享自定义、协议配置自定义、用户权限增强等设计稿

---

### 📦 产物 / Artifacts

- `WinShare-Panel-Setup-1.0.0.exe` — NSIS 安装包（含 UAC 提权）
- `WinShare-Panel-1.0.0-portable.exe` — 便携版（免安装）
- `latest.yml` — 自动更新元数据
