using System;
using System.Collections.Concurrent;
namespace Hnbc
{
    /// <summary>
    /// 消息管理器
    /// </summary>
    public class MessageManager
    {
        public static bool IsBlank(string value)
        {
            if (String.IsNullOrWhiteSpace(value))
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 通配符，表示通知所有已注册的消息接收者
        /// </summary>
        public const String ALL = "*";
        private static ConcurrentDictionary<string, IPlugin> receivers = new ConcurrentDictionary<string, IPlugin>();
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="receiverName">消息接收者名字</param>
        /// <param name="messageType">消息类型</param>
        /// <param name="option">消息体，可为空</param>
        /// <returns>消息是否发送成功</returns>
        public static bool Dispatch(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null)
        {
            bool result = false;
            if (IsBlank(receiverName) || IsBlank(messageType))
            {
                return result;
            }
            if (ALL.Equals(receiverName))
            {
                foreach (IPlugin receiver in receivers.Values)
                {
                    receiver.ReviceMessage(receiverName, messageType, option, callback);
                    result = true;
                }
            }
            else if (receivers.ContainsKey(receiverName))
            {
                IPlugin receiver = receivers[receiverName];
                receiver.ReviceMessage(receiverName, messageType, option, callback);
                return result;
            }
            return result;
        }
        /// <summary>
        /// 注册消息接收者
        /// </summary>
        /// <param name="receiver">消息接收者</param>
        /// <returns>是否注册成功</returns>
        /// <exception cref="MessageException">MessageException</exception>
        public static bool Register(IPlugin receiver)
        {
            if (receiver == null)
            {
                throw new Exception("注册的消息体为空的 is null");
            }
            if (IsBlank(receiver.GetName()))
            {
                throw new Exception("注册的消息体名字为空Name is null");
            }
            lock (receivers)
            {
                if (receivers.ContainsKey(receiver.GetName()))
                {
                    IPlugin older = receivers[receiver.GetName()];
                    receivers.TryRemove(older.GetName(), out older);
                }
                receivers.TryAdd(receiver.GetName(), receiver);
            }
            return true;
        }
    }
}
