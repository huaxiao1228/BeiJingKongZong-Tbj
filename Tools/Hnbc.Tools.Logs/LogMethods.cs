using System;
using System.Globalization;
namespace Hnbc.Tools.Logs
{
    /// <summary> 
    /// Log Type 
    /// </summary> 
    /// <remarks>Create log by daily or weekly or monthly or annually</remarks> 
    public enum LogType
    {
        /// <summary> 
        /// Create log by daily 
        /// </summary> 
        Daily,
        /// <summary> 
        /// Create log by weekly 
        /// </summary> 
        Weekly,
        /// <summary> 
        /// Create log by monthly 
        /// </summary> 
        Monthly,
        /// <summary> 
        /// Create log by annually 
        /// </summary> 
        Annually
    }
    /// <summary> 
    /// Log Message Class 
    /// </summary> 
    public class LogMessage
    {
        /// <summary> 
        /// Create Log message instance 
        /// </summary> 
        public LogMessage()
            : this("", MessageType.Unknown)
        {
        }
        /// <summary> 
        /// Crete log message by message content and message type 
        /// </summary> 
        /// <param name="text">message content</param> 
        /// <param name="messageType">message type</param> 
        public LogMessage(string text, MessageType messageType)
            : this(DateTime.Now, text, messageType)
        {
        }
        /// <summary> 
        /// Create log message by datetime and message content and message type 
        /// </summary> 
        /// <param name="dateTime">date time </param> 
        /// <param name="text">message content</param> 
        /// <param name="messageType">message type</param> 
        public LogMessage(DateTime dateTime, string text, MessageType messageType)
        {
            Datetime = dateTime;
            Type = messageType;
            Text = text;
        }
        /// <summary> 
        /// Gets or sets datetime 
        /// </summary> 
        public DateTime Datetime { get; set; }
        /// <summary> 
        /// Gets or sets message content 
        /// </summary> 
        public string Text { get; set; }
        /// <summary> 
        /// Gets or sets message type 
        /// </summary> 
        public MessageType Type { get; set; }
        /// <summary> 
        /// Get Message to string 
        /// </summary> 
        /// <returns></returns> 
        public new string ToString()
        {
            return Datetime.ToString(CultureInfo.InvariantCulture) + "\t" + Text + "\n";
        }
    }
    /// <summary> 
    /// Log Message Type enum 
    /// </summary> 
    public enum MessageType
    {
        /// <summary>
        /// 级别最低的东东，可以看到所有的输入信息
        /// </summary>
        Debug,
        /// <summary> 
        /// 信息输出
        /// </summary> 
        Info,
        /// <summary> 
        /// 警告
        /// </summary> 
        Warn,
        /// <summary> 
        /// 错误
        /// </summary> 
        Error,
        /// <summary> 
        /// 未知
        /// </summary> 
        Unknown
    }
}
