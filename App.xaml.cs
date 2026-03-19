using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using SMonitor.Services;
using SMonitor.ViewModels;
using SMonitor.Views;
using Application = System.Windows.Application;

namespace SMonitor;

/// <summary>
/// App.xaml 的交互逻辑
/// </summary>
public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;

    public App()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // 注册服务
        services.AddSingleton<IStockService, StockService>();
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<ITrayService, TrayService>();

        // 注册 ViewModel
        services.AddSingleton<MainViewModel>();

        // 注册 View
        services.AddSingleton<MainWindow>();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 获取主窗口和托盘服务
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        var trayService = _serviceProvider.GetRequiredService<ITrayService>();

        // 初始化托盘
        trayService.Initialize(mainWindow);

        // 显示窗口
        mainWindow.Show();

        // 立即刷新一次股票数据
        var viewModel = _serviceProvider.GetRequiredService<MainViewModel>();
        await viewModel.RefreshStockDataCommand.ExecuteAsync(null);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        // 清理托盘服务
        var trayService = _serviceProvider.GetRequiredService<ITrayService>();
        trayService.Dispose();

        base.OnExit(e);
    }
}
