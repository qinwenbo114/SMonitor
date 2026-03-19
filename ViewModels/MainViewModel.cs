using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SMonitor.Models;
using SMonitor.Services;

namespace SMonitor.ViewModels;

/// <summary>
/// 主窗口视图模型
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly IStockService _stockService;
    private readonly ISettingsService _settingsService;
    private readonly System.Threading.Timer _refreshTimer;
    private readonly TimeSpan _refreshInterval = TimeSpan.FromSeconds(3);

    [ObservableProperty]
    private Stock? _currentStock;

    [ObservableProperty]
    private string _stockCode = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isRefreshing;

    [ObservableProperty]
    private double _windowLeft;

    [ObservableProperty]
    private double _windowTop;

    [ObservableProperty]
    private double _windowWidth;

    [ObservableProperty]
    private double _windowHeight;

    public MainViewModel(
        IStockService stockService,
        ISettingsService settingsService)
    {
        _stockService = stockService;
        _settingsService = settingsService;

        // 加载设置
        _settingsService.Load();
        StockCode = _settingsService.Settings.StockCode;
        WindowLeft = _settingsService.Settings.WindowLeft;
        WindowTop = _settingsService.Settings.WindowTop;
        WindowWidth = _settingsService.Settings.WindowWidth;
        WindowHeight = _settingsService.Settings.WindowHeight;

        // 创建定时器
        _refreshTimer = new System.Threading.Timer(
            async _ => await RefreshStockDataAsync(),
            null,
            TimeSpan.Zero,
            _refreshInterval);
    }

    /// <summary>
    /// 刷新股票数据
    /// </summary>
    [RelayCommand]
    private async Task RefreshStockDataAsync()
    {
        if (IsRefreshing || string.IsNullOrEmpty(StockCode))
            return;

        try
        {
            IsRefreshing = true;
            StatusMessage = "正在更新...";

            var stock = await _stockService.GetStockDataAsync(StockCode);
            if (stock != null)
            {
                CurrentStock = stock;
                StatusMessage = $"最后更新：{stock.UpdateTime:HH:mm:ss}";
            }
            else
            {
                StatusMessage = "获取数据失败";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"错误：{ex.Message}";
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    /// <summary>
    /// 切换股票代码
    /// </summary>
    [RelayCommand]
    private async Task SwitchStockCodeAsync(string? newCode)
    {
        if (string.IsNullOrEmpty(newCode))
            return;

        StockCode = newCode.Trim();
        _settingsService.Settings.StockCode = StockCode;
        _settingsService.Save();

        await RefreshStockDataAsync();
    }

    /// <summary>
    /// 保存窗口位置
    /// </summary>
    public void SaveWindowPosition()
    {
        _settingsService.Settings.WindowLeft = WindowLeft;
        _settingsService.Settings.WindowTop = WindowTop;
        _settingsService.Settings.WindowWidth = WindowWidth;
        _settingsService.Settings.WindowHeight = WindowHeight;
        _settingsService.Save();
    }

    /// <summary>
    /// 清理资源
    /// </summary>
    public void Dispose()
    {
        _refreshTimer?.Dispose();
        SaveWindowPosition();
    }
}
