using System;
namespace Hnbc
{
    /// <summary>
    /// 回调委托，将消息自身返回
    /// </summary>
    /// <param name="option"></param>
    public delegate void CallBack(MessageOption option);
    /// <summary>
    /// 消息类基类
    /// </summary>
    public class MessageOption
    {
        protected string messageType = String.Empty;
        /// <summary>
        /// 消息类型
        /// </summary>
        public string MessageType
        {
            get { return messageType; }
            set { messageType = value; }
        }
        protected object result = null;
        /// <summary>
        /// 返回结果
        /// </summary>
        public object Result
        {
            get { return result; }
            set { result = value; }
        }
        protected CallBack callback = null;
        /// <summary>
        /// 消息处理完毕之后的回调对象
        /// </summary>
        public CallBack Callback
        {
            get { return callback; }
            set { callback = value; }
        }
        protected bool isError = false;
        /// <summary>
        /// 消息处理时是否发生错误
        /// </summary>
        public bool IsError
        {
            get { return isError; }
            set { isError = value; }
        }
        protected string errorMessage = String.Empty;
        /// <summary>
        /// 出错内容
        /// </summary>
        public string ErrorMessage
        {
            get { return errorMessage; }
            set { errorMessage = value; }
        }
        protected object data;
        /// <summary>
        /// 自定义参数，对接受者而言无任何作用，仅由调用者自行作为传值使用
        /// </summary>
        public object Data
        {
            get { return data; }
            set { data = value; }
        }
        protected string senderName = String.Empty;
        /// <summary>
        /// 发送者定义的消息内容，仅供显示用
        /// </summary>
        public string SenderName
        {
            get { return senderName; }
            set { senderName = value; }
        }
        protected string receiverName = String.Empty;
        /// <summary>
        /// 接收者的key
        /// </summary>
        public string ReceiverName
        {
            get { return receiverName; }
            set { receiverName = value; }
        }
        public MessageOption() { }
        /// <summary>
        /// 回收消息体
        /// </summary>
        public virtual void Recycle()
        {
            this.messageType = null;
            this.result = null;
            this.callback = null;
            this.errorMessage = null;
            this.data = null;
            this.senderName = null;
            this.receiverName = null;
        }
    }
}
