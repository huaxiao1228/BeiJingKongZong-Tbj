using System;
using System.Windows.Data;
namespace Hnbc.DSMain.Common.ColorChange
{
    /// <summary>
    /// 批次颜色选择
    /// </summary>
    public class LabelBatchNoColorChange : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string color = string.Empty;
            string labelState = (string)value;
            //普通药和
            if (string.Compare(labelState, "0") == 0)
            {
                labelState = "未贴标";
            }
            else if (string.Compare(labelState, "3") == 0)
            {
                labelState = "正在贴标中";
            }
            else //显示
            {
                labelState = "已贴标";//显示
            }
            return labelState;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }
}
