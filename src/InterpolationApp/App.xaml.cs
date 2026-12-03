using System.Windows;
using InterpolationApp.Hosting;
using InterpolationApp.ViewModels;

namespace InterpolationApp;

/// <summary>
/// 插补算法独立入口：只装配插补相关服务与主窗口，不感知图谱解析。
/// Host 生命周期复用本仓库的 <see cref="StudioHost"/>；注册表见 <see cref="AppServices"/>。
/// </summary>
public partial class App : Application
{
    private readonly StudioHost _host = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host.Start(services => services.AddInterpolationApp());

        MainWindow = _host.Resolve<MainWindow>();
        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host.Dispose();
        base.OnExit(e);
    }
}
