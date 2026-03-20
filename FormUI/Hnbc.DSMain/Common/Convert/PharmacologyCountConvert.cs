using System;
using System.Windows.Data;
namespace Hnbc.DSMain.Common
{
    /// <summary>
    /// 是否自动计数，如果是手动计数，则需要手动输入值
    /// </summary>
    public class PharmacologyCountConvert : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string pharmacology = value.ToString();
            if (pharmacology == "0") 
            {
                return "普通药";
            }
            else if (pharmacology == "2")
            {
                return "营养液";
            }
            else if (pharmacology == "3")
            {
                return "常规";
            }
            else if (pharmacology == "4")
            {
                return "抗生素";
            }
            else if (pharmacology == "5")
            {
                return "置换液";
            }
            else if (pharmacology == "6")
            {
                return "大输液";
            }
            else if (pharmacology == "9")
            {
                return "抗菌素";
            }
            return "易混淆药品";
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }
}
