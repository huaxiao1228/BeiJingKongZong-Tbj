using System;
using System.Text.RegularExpressions;
namespace Hnbc.Tools.Analy
{
    /// <summary>
    /// 处理字符串的工具类
    /// </summary>
    public sealed class StringUtil
    {
        /// <summary>
        /// 判断字符串不等于NULL，不等于空白字符串
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsBlank(string value)
        {
            if (String.IsNullOrWhiteSpace(value))
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 判断字符串是否是16进制字符串
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsHex(string value)
        {
            if (IsBlank(value))
            {
                return false;
            }
            Regex r = new Regex("^[0-9a-fA-F]*$");
            return r.IsMatch(value);
        }
        /// <summary>
        /// 判断邮箱是否正确
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsEmail(string value)
        {
            if (IsBlank(value))
            {
                return false;
            }
            Regex r = new Regex("^[\\w-]+(\\.[\\w-]+)*@[\\w-]+(\\.[\\w-]+)+$");
            return r.IsMatch(value);
        }
        /// <summary>
        /// 判断手机是否正确
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsPhone(string value)
        {
            if (IsBlank(value))
            {
                return false;
            }
            Regex r = new Regex("^((\\(\\d{2,3}\\))|(\\d{3}\\-))?13\\d{9}$");
            return r.IsMatch(value);
        }
    }
}
