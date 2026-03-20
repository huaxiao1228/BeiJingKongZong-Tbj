using System;
using System.Text;
using System.Globalization;
namespace Hnbc.Tools.Analy
{
    /// <summary>
    /// 时间处理工具类
    /// PS:如未注明GMT或是LMT转化的，则不处理时差
    /// </summary>
    public sealed class TimeUtil
    {
        /// <summary>
        /// ddMMyyHHmmss
        /// </summary>
        public const string ddMMyyHHmmss = "ddMMyyHHmmss";
        /// <summary>
        /// yyyy-MM-dd
        /// </summary>
        public const string yyyy_MM_dd = "yyyy-MM-dd";
        /// <summary>
        /// yyyy-MM-dd HH:mm:ss
        /// </summary>
        public const string yyyy_MM_dd_HH_mm_ss = "yyyy-MM-dd HH:mm:ss";
        private readonly static DateTime DEFAULT_DATE = new DateTime(2008, 8, 8, 16, 8, 8);
        /// <summary>
        /// 获取当天起始的日期时间
        /// </summary>
        /// <returns></returns>
        public static DateTime GetTodayBegin()
        {
            DateTime now = DateTime.Now;
            return new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
        }
        /// <summary>
        /// 获取当天起始的日期时间的秒数
        /// </summary>
        /// <returns></returns>
        public static int GetTodayBeginSecond()
        {
            return GetSecondsByDate(GetTodayBegin());
        }
        /// <summary>
        /// 获取当天结束的日期时间
        /// </summary>
        /// <returns></returns>
        public static DateTime GetTodayEnd()
        {
            DateTime now = DateTime.Now;
            return new DateTime(now.Year, now.Month, now.Day, 23, 59, 59);
        }
        /// <summary>
        /// 获取当天结束的日期时间的秒数
        /// </summary>
        /// <returns></returns>
        public static int GetTodayEndSecond()
        {
            return GetSecondsByDate(GetTodayEnd());
        }
        /// <summary>
        /// 根据传入的日期时间，获得那一天起始的日期时间
        /// </summary>
        /// <param name="date"></param>
        /// <returns>新的日期时间</returns>
        public static DateTime GetDateBegin(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0);
        }
        /// <summary>
        /// 根据传入的日期时间，获得那一天结束的日期时间
        /// </summary>
        /// <param name="date"></param>
        /// <returns>新的日期时间</returns>
        public static DateTime GetDateEnd(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 23, 59, 59);
        }
        /// <summary>
        /// 获取Now的字符串表达形式
        /// </summary>
        /// <returns></returns>
        public static string GetCurrentDateTimeStr()
        {
            return DateTime.Now.ToString(yyyy_MM_dd_HH_mm_ss);
        }
        /// <summary>
        /// 获取Now的秒数
        /// </summary>
        /// <returns></returns>
        public static int GetCurrentSeconds()
        {
            return GetSecondsByDate(DateTime.Now);
        }
        /// <summary>
        /// 将秒数转为日期时间
        /// </summary>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public static DateTime GetDateBySeconds(int seconds)
        {
            return DEFAULT_DATE.AddSeconds(seconds);
        }
        /// <summary>
        /// 将日期时间字符串转化为日期时间
        /// </summary>
        /// <param name="dateTimeStr"></param>
        /// <returns></returns>
        public static DateTime GetDateByDateTimeStr(string dateTimeStr)
        {
            DateTime date = Convert.ToDateTime(dateTimeStr);
            return date;
        }
        /// <summary>
        /// 将GMT日期时间字符串转化为日期时间
        /// </summary>
        /// <param name="dateTimeStr"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static DateTime GetDateByGMTDateTimeStr(string dateTimeStr, string format)
        {
            DateTime date = DateTime.ParseExact(dateTimeStr, format, CultureInfo.InvariantCulture).ToLocalTime();
            return date;
        }
        /// <summary>
        /// 将日期时间转化为秒数
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static int GetSecondsByDate(DateTime date)
        {
            TimeSpan ts = date - DEFAULT_DATE;
            return (int)ts.TotalSeconds;
        }
        /// <summary>
        /// 将日期时间字符串转化为秒数
        /// </summary>
        /// <param name="dateTimeStr"></param>
        /// <returns></returns>
        public static int GetSecondsByDateTimeStr(string dateTimeStr)
        {
            DateTime date = Convert.ToDateTime(dateTimeStr);
            return GetSecondsByDate(date);
        }
        /// <summary>
        /// 将GMT日期时间字符串转化为秒数
        /// </summary>
        /// <param name="dateTimeStr"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static int GetSecondsByGMTDateTimeStr(string dateTimeStr, string format)
        {
            return GetSecondsByDate(GetDateByGMTDateTimeStr(dateTimeStr, format));
        }
        /// <summary>
        /// 将秒数转为日期时间的字符串格式
        /// </summary>
        /// <param name="seconds"></param>
        /// <returns></returns>
        [Obsolete("本人乃深度强迫症患者，请不要再使用这个方法，改为FormatSecondsToDateTimeStr方法")]
        public static string FormatDateBySeconds(int seconds)
        {
            return GetDateBySeconds(seconds).ToString(yyyy_MM_dd_HH_mm_ss);
        }
        /// <summary>
        /// 将秒数转为日期时间的字符串格式
        /// </summary>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public static string FormatSecondsToDateTimeStr(int seconds)
        {
            return GetDateBySeconds(seconds).ToString(yyyy_MM_dd_HH_mm_ss);
        }
        public static string FormatSecondsToDateTimeStr(int seconds, string format)
        {
            return GetDateBySeconds(seconds).ToString(format);
        }
        /// <summary>
        /// 将GMT的日期时间字符串转化为LMT的日期时间字符串
        /// </summary>
        /// <param name="dateTimeStr"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static string FormatGMTDateTimeStrToLMTDateTimeStr(string dateTimeStr, string format)
        {
            DateTime date = GetDateByGMTDateTimeStr(dateTimeStr, format);
            return date.ToString(yyyy_MM_dd_HH_mm_ss);
        }
        /// <summary>
        /// 格式化时间为 xx 时 xx 分 xx 秒
        /// </summary>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public static string FormatSecondsToDuration(int seconds)
        {
            StringBuilder sb = new StringBuilder();
            int hour = seconds / 3600;
            seconds -= hour * 3600;
            int min = seconds / 60;
            seconds -= min * 60;
            sb.Append(String.Format("{0} 时", hour));
            sb.Append(String.Format("{0} 分", min));
            sb.Append(String.Format("{0} 秒", seconds));
            return sb.ToString();
        }
    }
}
