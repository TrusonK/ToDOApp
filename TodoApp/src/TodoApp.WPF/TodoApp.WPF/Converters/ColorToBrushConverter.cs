using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TodoApp.WPF.Converters;

public class ColorToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string colorString && !string.IsNullOrWhiteSpace(colorString))
        {
            try
            {
                // 支持带#号和不带#号的十六进制颜色字符串
                if (colorString.StartsWith("#"))
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorString));
                }
                else
                {
                    // 如果没有#号，添加#号
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString($"#{colorString}"));
                }
            }
            catch (FormatException)
            {
                // 如果颜色格式无效，返回默认颜色
                return new SolidColorBrush(Colors.Gray);
            }
        }

        // 默认返回灰色
        return new SolidColorBrush(Colors.Gray);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is SolidColorBrush brush)
        {
            return brush.Color.ToString();
        }
        return "#000000"; // 默认黑色
    }
}