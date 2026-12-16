using WinShare.App.Settings;
using WinShare.Core.Contracts;

namespace WinShare.App.Tests.Settings;

/// <summary>
/// 协议配置卡 VM 测试（纯逻辑；stub adapter 驱动）。
/// [Source: src/hooks/useProtocolSettings.ts 能力门控/保存语义 + src/pages/Settings.tsx 新手/专家模式高级参数收敛]
/// </summary>
public class ProtocolConfigCardViewModelTests
{
    [Fact]
    public void 补丁始终含高级字段_新手折叠可编辑所见即所存()
    {
        // v2.2.0 第二轮：高级键不再按模式门控——新手折叠区展开后可编辑并提交（所见即所存）；
        // 收起时镜像值=服务器现值，提交即无操作。此前新手不提交会让展开编辑保存被静默丢弃。
        var (svc, _) = StubProtocolService.BuildAllInstalled();
        var vmNovice = new SmbConfigCardViewModel(svc, advancedMode: false);
        var patchNovice = vmNovice.BuildPatchForTesting();
        Assert.Contains("sessionTimeoutSeconds", patchNovice.Keys);
        Assert.Contains("requestCompression", patchNovice.Keys);
        Assert.Contains("enableSMB1Protocol", patchNovice.Keys);

        var vmExpert = new SmbConfigCardViewModel(svc, advancedMode: true);
        var patchExpert = vmExpert.BuildPatchForTesting();
        Assert.Contains("maxWorkItems", patchExpert.Keys);
    }

    [Fact]
    public void 专家模式补丁含高级字段()
    {
        var (svc, _) = StubProtocolService.BuildAllInstalled();
        var vm = new SmbConfigCardViewModel(svc, advancedMode: true);
        var patch = vm.BuildPatchForTesting();
        Assert.Contains("maxWorkItems", patch.Keys);
        Assert.Contains("requestCompression", patch.Keys);
    }

    [Fact]
    public async Task 服务缺席时整卡降级_命令报降级说明()
    {
        var vm = new NfsConfigCardViewModel(null, advancedMode: true);
        Assert.NotNull(vm.DegradedNote);
        Assert.Null(vm.Capabilities);
        await vm.LoadAsync();
        Assert.Equal(vm.DegradedNote, vm.Error);
        await vm.SaveAsync();
        Assert.Equal(vm.DegradedNote, vm.Error);
    }

    [Fact]
    public async Task 保存合并语义_未改字段保留服务器现值()
    {
        var (svc, adapters) = StubProtocolService.BuildAllInstalled();
        var current = new NfsServerConfig
        {
            gracefulUnmount = true,
            logActivity = true,
            tcpConnectionTimeout = 240,
            udpConnectionTimeout = 240,
            restartConnectionTimeout = 60,
            maxConcurrentConnectionsPerUser = 0,
            directoryCacheExpiry = 60,
            anonymousUid = -2,
            anonymousGid = -2,
            gatewayCharacterSet = "UTF-8",
            protocolVersion = "4.1",
        };
        adapters[Protocol.Nfs].ConfigSource = current;
        var vm = new NfsConfigCardViewModel(svc, advancedMode: true);
        await vm.LoadAsync();
        Assert.Equal(240, vm.TcpTimeout); // 服务器值回填镜像
        vm.DirectoryCacheExpiry = 120;    // 只改一项
        await vm.SaveAsync();
        Assert.Null(vm.Error);
        Assert.Equal("已保存", vm.Success);
        var written = Assert.IsType<NfsServerConfig>(adapters[Protocol.Nfs].LastSetConfig);
        Assert.Equal(120, written.directoryCacheExpiry);
        Assert.Equal(current.gracefulUnmount, written.gracefulUnmount);   // 未改字段原值
        Assert.Equal(240, written.tcpConnectionTimeout);
        Assert.Equal(current.gatewayCharacterSet, written.gatewayCharacterSet); // 只读字段不参与补丁但克隆保留
        Assert.Equal("已保存", vm.Success);
    }

    [Fact]
    public async Task 预设应用_枚举字面量收敛到枚举_失败值保留现值()
    {
        var (svc, adapters) = StubProtocolService.BuildAllInstalled();
        adapters[Protocol.Smb].ConfigSource = new SmbServerConfig();
        var vm = new SmbConfigCardViewModel(svc, advancedMode: true);
        await vm.LoadAsync();
        var preset = ProtocolPresets.Smb.First(p => p.Id == "smb-perf");
        await vm.ApplyPresetAsync(preset);
        var written = Assert.IsType<SmbServerConfig>(adapters[Protocol.Smb].LastSetConfig);
        // 契约枚举域内字面量正常收敛
        Assert.Equal(2048, written.maxWorkItems);
        Assert.Equal(300, written.sessionTimeoutSeconds);
    }

    [Fact]
    public async Task 预设应用_枚举域外字面量跳过该字段不写脏值()
    {
        var (svc, adapters) = StubProtocolService.BuildAllInstalled();
        var current = new SmbServerConfig { requestCompression = RequestCompression.Require };
        adapters[Protocol.Smb].ConfigSource = current;
        var vm = new SmbConfigCardViewModel(svc, advancedMode: true);
        await vm.LoadAsync();
        // 「性能优先」预设含 requestCompression=OptimizeForSpeed（不在契约枚举域内）→ 跳过，保留现值
        var preset = ProtocolPresets.Smb.First(p => p.Id == "smb-perf");
        await vm.ApplyPresetAsync(preset);
        var written = Assert.IsType<SmbServerConfig>(adapters[Protocol.Smb].LastSetConfig);
        Assert.Equal(RequestCompression.Require, written.requestCompression);
    }

    // v2.3：选预设后下方字段按预设勾上——预设值进入下发参数（下发成功后重载读回=预设），
    // 且立即回填镜像（Config=merged + 重绑）保证表单即时响应
    [Fact]
    public async Task 预设应用_预设值进入下发参数且成功提示()
    {
        var (svc, adapters) = StubProtocolService.BuildAllInstalled();
        adapters[Protocol.Smb].ConfigSource = new SmbServerConfig();
        var vm = new SmbConfigCardViewModel(svc, advancedMode: true);
        await vm.LoadAsync();
        var preset = ProtocolPresets.Smb.First(p => p.Id == "smb-sec-hardened");
        await vm.ApplyPresetAsync(preset);
        var written = Assert.IsType<SmbServerConfig>(adapters[Protocol.Smb].LastSetConfig);
        Assert.False(written.enableSMB1Protocol);          // 安全加固：SMB1 关
        Assert.True(written.enableSMB2Protocol);           // SMB2 开
        Assert.True(written.requireSecuritySignature);     // 强制签名
        Assert.True(written.auditSmb1Access);              // SMB1 审计
        Assert.Equal(30, written.unauthenticatedUsersTimeLimit);
        Assert.Equal("已应用预设「安全加固（内网服务器）」", vm.Success);
    }

    [Fact]
    public async Task 服务控制_重启计数且成功文案对齐()
    {
        var (svc, adapters) = StubProtocolService.BuildAllInstalled();
        adapters[Protocol.Ftp].ConfigSource = new FtpServerConfig();
        var vm = new FtpConfigCardViewModel(svc, advancedMode: true);
        await vm.LoadAsync();
        await vm.RestartAsync();
        Assert.Equal(1, adapters[Protocol.Ftp].RestartCalls);
        Assert.Equal("FTP 服务已重启", vm.Success);
    }

    [Fact]
    public async Task 保存失败_错误面文案且重试可恢复()
    {
        var (svc, adapters) = StubProtocolService.BuildAllInstalled();
        adapters[Protocol.Webdav].ConfigSource = new WebdavServerConfig();
        adapters[Protocol.Webdav].ThrowOnSet = new InvalidOperationException("IIS 锁定写入失败");
        var vm = new WebdavConfigCardViewModel(svc, advancedMode: true);
        await vm.LoadAsync();
        await vm.SaveAsync();
        // v2.2.0：ErrorText 人话化（IIS 规则命中）
        Assert.StartsWith("保存协议配置失败：IIS 配置异常", vm.Error);
        adapters[Protocol.Webdav].ThrowOnSet = null;
        await vm.SaveAsync();
        Assert.Equal("已保存", vm.Success);
    }

    [Fact]
    public void 安装三态注入_驱动门控()
    {
        var (svc, _) = StubProtocolService.BuildAllInstalled();
        var vm = new NfsConfigCardViewModel(svc, advancedMode: true);
        Assert.Null(vm.Installed);
        vm.SetInstalled(false);
        Assert.False(vm.Installed);
        vm.SetInstalled(true);
        Assert.True(vm.Installed);
    }

    [Fact]
    public async Task 停止态判定_驱动启停按钮显隐()
    {
        var (svc, adapters) = StubProtocolService.BuildAllInstalled();
        adapters[Protocol.Smb].ServiceSource = new ServiceStatus { name = "LanmanServer", status = ServiceState.Stopped, startType = "Automatic" };
        adapters[Protocol.Smb].ConfigSource = new SmbServerConfig();
        var vm = new SmbConfigCardViewModel(svc, advancedMode: true);
        await vm.LoadAsync();
        Assert.True(vm.IsServiceStopped);
        await vm.StartAsync(); // stopped 态经 restart 达成启动
        Assert.Equal(1, adapters[Protocol.Smb].RestartCalls);
    }
}

