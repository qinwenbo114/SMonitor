using System.Windows;
using System.Windows.Input;
using MessageBox = System.Windows.MessageBox;
using Point = System.Windows.Point;
using SMonitor.ViewModels;

namespace SMonitor.Views;

/// <summary>
/// 股票代码输入对话框
/// </summary>
public partial class StockInputDialog : Window
{
    public string? StockCode { get; private set; }

    // 拖拽相关
    private bool _isDragging;
    private Point _startPoint;

    public StockInputDialog(Window owner)
    {
        InitializeComponent();
        Owner = owner;

        // 预填充当前股票代码（从 ViewModel 获取）
        if (owner.DataContext is MainViewModel vm)
        {
            CodeTextBox.Text = vm.StockCode;
            CodeTextBox.SelectAll();
        }

        CodeTextBox.Focus();
    }

    /// <summary>
    /// 窗口鼠标按下 - 开始拖拽
    /// </summary>
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        // 如果不是双击，则开始拖拽
        if (e.ClickCount != 2)
        {
            _isDragging = true;
            _startPoint = e.GetPosition(this);
            CaptureMouse();
        }
        base.OnMouseLeftButtonDown(e);
    }

    /// <summary>
    /// 窗口鼠标移动 - 拖拽窗口
    /// </summary>
    protected override void OnMouseMove(System.Windows.Input.MouseEventArgs e)
    {
        if (_isDragging && e.LeftButton == MouseButtonState.Pressed)
        {
            Point currentPoint = e.GetPosition(this);
            Left += currentPoint.X - _startPoint.X;
            Top += currentPoint.Y - _startPoint.Y;
        }
        base.OnMouseMove(e);
    }

    /// <summary>
    /// 窗口鼠标释放 - 结束拖拽
    /// </summary>
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        _isDragging = false;
        ReleaseMouseCapture();
        base.OnMouseLeftButtonUp(e);
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        StockCode = CodeTextBox.Text?.Trim();

        if (string.IsNullOrEmpty(StockCode))
        {
            MessageBox.Show("请输入股票代码", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // 设置 DialogResult 会自动关闭对话框
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        // 设置 DialogResult 会自动关闭对话框
        DialogResult = false;
    }

    private void CodeTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            OkButton_Click(sender, e);
        }
        else if (e.Key == Key.Escape)
        {
            CancelButton_Click(sender, e);
        }
    }
}
