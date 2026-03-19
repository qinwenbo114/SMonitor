using System.Windows;
using System.Windows.Input;
using SMonitor.ViewModels;

namespace SMonitor.Views;

/// <summary>
/// MainWindow.xaml 的交互逻辑
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private StockInputDialog? _inputDialog;

    // 防止重复显示对话框
    private bool _isShowingDialog;

    // 对话框关闭后短时间内阻止鼠标事件
    private DateTime _dialogClosedTime = DateTime.MinValue;
    private const int MouseBlockDuration = 300; // 毫秒

    // 拖拽相关
    private bool _isDragging;
    private System.Windows.Point _startPoint;

    public MainWindow(MainViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;

        InitializeComponent();

        // 订阅窗口位置变化事件
        LocationChanged += (_, _) => UpdateWindowPosition();
        SizeChanged += (_, _) => UpdateWindowSize();
    }

    /// <summary>
    /// Window 预览鼠标左键按下事件 - 处理双击（后备方案）
    /// </summary>
    private void Window_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // 如果在对话框关闭后短时间内，不处理鼠标事件
        if ((DateTime.Now - _dialogClosedTime).TotalMilliseconds < MouseBlockDuration)
            return;

        if (e.ClickCount == 2)
        {
            // 双击 - 显示输入框
            ShowStockInputDialog();
            e.Handled = true;
        }
    }

    /// <summary>
    /// 左键双击 - 显示股票代码输入框
    /// </summary>
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        // 如果在对话框关闭后短时间内，不处理鼠标事件
        if ((DateTime.Now - _dialogClosedTime).TotalMilliseconds < MouseBlockDuration)
        {
            base.OnMouseLeftButtonDown(e);
            return;
        }

        if (e.ClickCount == 2)
        {
            // 双击 - 显示输入框
            ShowStockInputDialog();
        }
        else
        {
            // 单击 - 开始拖拽
            _startPoint = e.GetPosition(this);
            _isDragging = true;
            CaptureMouse();
        }
        base.OnMouseLeftButtonDown(e);
    }

    /// <summary>
    /// Window 鼠标移动事件 - 处理拖拽
    /// </summary>
    private void Window_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (_isDragging && e.LeftButton == MouseButtonState.Pressed)
        {
            System.Windows.Point currentPoint = e.GetPosition(this);
            double deltaX = currentPoint.X - _startPoint.X;
            double deltaY = currentPoint.Y - _startPoint.Y;

            Left += deltaX;
            Top += deltaY;
        }
    }

    /// <summary>
    /// Window 鼠标左键释放事件 - 结束拖拽
    /// </summary>
    private void Window_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        _isDragging = false;
        ReleaseMouseCapture();
    }

    /// <summary>
    /// 处理鼠标移动（拖拽）
    /// </summary>
    private void Border_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (_isDragging && e.LeftButton == MouseButtonState.Pressed)
        {
            System.Windows.Point currentPoint = e.GetPosition(this);
            double deltaX = currentPoint.X - _startPoint.X;
            double deltaY = currentPoint.Y - _startPoint.Y;

            Left += deltaX;
            Top += deltaY;
        }
    }

    /// <summary>
    /// 处理鼠标按下（开始拖拽）
    /// </summary>
    private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            // 双击 - 显示输入框
            ShowStockInputDialog();
        }
        else
        {
            // 单击 - 开始拖拽
            _isDragging = true;
            _startPoint = e.GetPosition(this);
            CaptureMouse();
        }
    }

    /// <summary>
    /// 处理鼠标释放（结束拖拽）
    /// </summary>
    private void Border_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        _isDragging = false;
        ReleaseMouseCapture();
    }

    /// <summary>
    /// 右键单击 - 最小化到托盘
    /// </summary>
    private void Border_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    /// <summary>
    /// 显示股票代码输入对话框
    /// </summary>
    private async void ShowStockInputDialog()
    {
        // 防止重复显示
        if (_isShowingDialog)
            return;

        // 对话框打开前先释放鼠标捕获
        ReleaseMouseCapture();
        _isDragging = false;

        _isShowingDialog = true;
        try
        {
            _inputDialog = new StockInputDialog(this)
            {
                Owner = this
            };

            if (_inputDialog.ShowDialog() == true)
            {
                string? newCode = _inputDialog.StockCode;
                if (!string.IsNullOrEmpty(newCode))
                {
                    await _viewModel.SwitchStockCodeCommand.ExecuteAsync(newCode);
                }
            }
        }
        finally
        {
            // 对话框关闭后确保释放鼠标捕获并重置状态
            ReleaseMouseCapture();
            _isDragging = false;
            _inputDialog = null;
            _isShowingDialog = false;
            // 记录对话框关闭时间，阻止短时间内的鼠标事件
            _dialogClosedTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 更新窗口位置
    /// </summary>
    private void UpdateWindowPosition()
    {
        _viewModel.WindowLeft = Left;
        _viewModel.WindowTop = Top;
    }

    /// <summary>
    /// 更新窗口大小
    /// </summary>
    private void UpdateWindowSize()
    {
        _viewModel.WindowWidth = Width;
        _viewModel.WindowHeight = Height;
    }

    /// <summary>
    /// 窗口关闭时保存设置
    /// </summary>
    protected override void OnClosed(EventArgs e)
    {
        _viewModel.Dispose();
        base.OnClosed(e);
    }
}
