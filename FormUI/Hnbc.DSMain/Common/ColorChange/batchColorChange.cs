using System;
using System.Windows.Data;
using System.Windows.Media;
//此类主要用于 比较器，通过不同的类型来显示不同的样式或者不显示等等
namespace Hnbc.DSMain.Common
{
    public class batchColorChange : IValueConverter
    {
        #region IValueConverter 成员
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string color = string.Empty;
            string labelState = (string)value;
            string temp = labelState.Replace("System.Windows.Media.Color", "");
            if (string.IsNullOrWhiteSpace(temp))
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("white"));
            else
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString(temp));
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
        #endregion
    }
}
