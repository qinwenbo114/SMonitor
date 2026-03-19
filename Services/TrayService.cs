using System.Windows;
using Application = System.Windows.Application;

namespace SMonitor.Services;

/// <summary>
/// 系统托盘服务
/// </summary>
public interface ITrayService
{
    void Initialize(Window mainWindow);
    void ShowBalloonTip(string title, string message);
    void Dispose();
}

/// <summary>
/// 系统托盘服务实现
/// </summary>
public class TrayService : ITrayService
{
    private System.Windows.Forms.NotifyIcon? _notifyIcon;
    private Window? _mainWindow;
    private System.Windows.Forms.ContextMenuStrip? _contextMenu;

    public void Initialize(Window mainWindow)
    {
        _mainWindow = mainWindow;

        // 创建右键菜单
        _contextMenu = new System.Windows.Forms.ContextMenuStrip();

        var showMenuItem = new System.Windows.Forms.ToolStripMenuItem("显示", null, (s, e) => ShowWindow());
        var exitMenuItem = new System.Windows.Forms.ToolStripMenuItem("退出", null, (s, e) => ExitApplication());

        _contextMenu.Items.AddRange(new[] { showMenuItem, exitMenuItem });

        // 创建托盘图标
        _notifyIcon = new System.Windows.Forms.NotifyIcon
        {
            Icon = System.Drawing.SystemIcons.Application,
            Text = "股票监控",
            ContextMenuStrip = _contextMenu,
            Visible = false
        };

        // 处理托盘图标点击
        _notifyIcon.MouseClick += NotifyIcon_MouseClick;

        // 监听窗口状态变化
        _mainWindow.StateChanged += MainWindow_StateChanged;
    }

    /// <summary>
    /// 托盘图标被点击
    /// </summary>
    private void NotifyIcon_MouseClick(object? sender, System.Windows.Forms.MouseEventArgs e)
    {
        if (e.Button == System.Windows.Forms.MouseButtons.Left)
        {
            ShowWindow();
        }
    }

    /// <summary>
    /// 窗口状态改变时
    /// </summary>
    private void MainWindow_StateChanged(object? sender, EventArgs e)
    {
        if (_mainWindow?.WindowState == WindowState.Minimized)
        {
            // 最小化时隐藏到托盘
            _mainWindow.Hide();
            _notifyIcon!.Visible = true;
            ShowBalloonTip("股票监控", "已最小化到托盘，双击托盘图标恢复窗口");
        }
    }

    /// <summary>
    /// 显示窗口
    /// </summary>
    private void ShowWindow()
    {
        if (_mainWindow != null)
        {
            _mainWindow.WindowState = WindowState.Normal;
            _mainWindow.Show();
            _mainWindow.Activate();
            _notifyIcon!.Visible = false;
        }
    }

    /// <summary>
    /// 退出应用
    /// </summary>
    private void ExitApplication()
    {
        Application.Current.Shutdown();
    }

    /// <summary>
    /// 显示气球提示
    /// </summary>
    public void ShowBalloonTip(string title, string message)
    {
        _notifyIcon?.ShowBalloonTip(3000, title, message, System.Windows.Forms.ToolTipIcon.Info);
    }

    /// <summary>
    /// 清理资源
    /// </summary>
    public void Dispose()
    {
        if (_notifyIcon != null)
        {
            _notifyIcon.Dispose();
            _notifyIcon = null;
        }

        if (_mainWindow != null)
        {
            _mainWindow.StateChanged -= MainWindow_StateChanged;
            _mainWindow = null;
        }
    }
}
