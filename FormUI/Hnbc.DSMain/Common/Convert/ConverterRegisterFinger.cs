using System;
using System.Windows.Data;
namespace Hnbc.DSMain.Common
{
    /// <summary>
    /// 比较器，显示用户是否已经录入指纹
    /// </summary>
    public class ConverterRegisterFinger : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value != null)
            {
                string state = value.ToString();
                if (state.Length > 10)
                    return "已注册";
                else
                {
                    return "未录入";
                }
            }
            return "未录入";
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }
}
