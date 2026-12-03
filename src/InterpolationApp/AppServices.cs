using InterpolationApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace InterpolationApp;

/// <summary>
/// 插补算法入口的服务注册（单一事实来源）。只注册插补相关的 VM/窗口，
/// 自包含插补算法库（InterpolationApp.Motion.Interpolation）与亮色主题。
/// </summary>
public static class AppServices
{
    /// <summary>注册插补算法入口的全部服务。</summary>
    public static IServiceCollection AddInterpolationApp(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<InterpolationViewModel>();
        services.AddSingleton<InterpolationMainViewModel>();
        services.AddSingleton<MainWindow>();

        return services;
    }
}
