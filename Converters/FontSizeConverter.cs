using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SMonitor.Converters;

/// <summary>
/// 窗口宽度到字体大小的转换器
/// </summary>
public class WidthToFontSizeConverter : IValueConverter
{
    /// <summary>
    /// 最小字体大小
    /// </summary>
    public double MinFontSize { get; set; } = 12;

    /// <summary>
    /// 最大字体大小
    /// </summary>
    public double MaxFontSize { get; set; } = 72;

    /// <summary>
    /// 转换系数
    /// </summary>
    public double Ratio { get; set; } = 0.1;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double width)
        {
            double ratio = Ratio;

            // 支持 ConverterParameter 作为倍数系数
            if (parameter != null && double.TryParse(parameter.ToString(), out double multiplier))
            {
                ratio = Ratio * multiplier;
            }

            double fontSize = width * ratio;
            return Math.Max(MinFontSize, Math.Min(fontSize, MaxFontSize));
        }

        return MinFontSize;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// 窗口高度到字体大小的转换器（用于垂直方向）
/// </summary>
public class HeightToFontSizeConverter : IValueConverter
{
    /// <summary>
    /// 最小字体大小
    /// </summary>
    public double MinFontSize { get; set; } = 12;

    /// <summary>
    /// 最大字体大小
    /// </summary>
    public double MaxFontSize { get; set; } = 72;

    /// <summary>
    /// 转换系数
    /// </summary>
    public double Ratio { get; set; } = 0.3;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double height)
        {
            double fontSize = height * Ratio;
            return Math.Max(MinFontSize, Math.Min(fontSize, MaxFontSize));
        }

        return MinFontSize;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
