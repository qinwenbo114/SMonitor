using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using Color = System.Windows.Media.Color;

namespace SMonitor;

/// <summary>
/// 涨跌状态到颜色的转换器
/// </summary>
public class IsUpToColorConverter : IValueConverter
{
    private static readonly SolidColorBrush UpBrush = new SolidColorBrush(Color.FromRgb(0xDC, 0x14, 0x3C));
    private static readonly SolidColorBrush DownBrush = new SolidColorBrush(Color.FromRgb(0x2E, 0x8B, 0x57));
    private static readonly SolidColorBrush NeutralBrush = new SolidColorBrush(Color.FromRgb(0x88, 0x88, 0x88));

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isUp)
        {
            return isUp ? UpBrush : DownBrush;
        }
        return NeutralBrush;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
