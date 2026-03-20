using Beetle;
using System;
namespace Hnbc.Tools.Tcp
{
    /// <summary>
    /// TCPServer类
    /// </summary>
    public class BeetleServer
    {
        /// <summary>
        /// 接受到的数据
        /// </summary>
        public Receive OnDataReceive;
        /// <summary>
        /// 断开链接
        /// </summary>
        public ChannelDisposed OnChannelDisposed;
        /// <summary>
        /// 对象错
        /// </summary>
        public ChannelError OnChannelError;
        /// <summary>
        /// 有新链接
        /// </summary>
        public ChannelConnected OnChannelConnected;
        private TcpServer mServer;
        /// <summary>
        /// 构造函数
        /// </summary>
        public BeetleServer()
        {
            TcpUtils.Setup(100, 1, 1);
            mServer = new TcpServer();
            mServer.ChannelConnected += OnConnected;
            mServer.ChannelDisposed += ChannelDisposed;
            mServer.Open(6178);
        }
        //监听销毁,监听主动断开
        void ChannelDisposed(object sender, ChannelDisposedEventArgs e)
        {
            Console.WriteLine("{0} 断开链接 ", e.Channel.EndPoint);
            e.Channel.DataReceive -= OnReceive;
            if (OnChannelDisposed != null)
            {
                OnChannelDisposed(sender, e);
            }
        }
        void OnConnected(object sender, ChannelEventArgs e)
        {
            e.Channel.DataReceive += OnReceive;
            e.Channel.ChannelError += ChannelError;
            e.Channel.BeginReceive();
            if (OnChannelConnected != null)
            {
                OnChannelConnected(sender, e);
            }
        }
        void OnReceive(object sender, ChannelReceiveEventArgs e)
        {
            if (OnDataReceive != null)
            {
                OnDataReceive(sender, e);
            }
        }
        void ChannelError(object sender, ChannelErrorEventArgs e)
        {
            if (OnChannelError != null)
            {
                OnChannelError(sender, e);
            }
        }
        public class ChannelEventArgsKeys
        {
            public string Ip { set; get; }
            /// <summary>
            /// 注册信息
            /// </summary>
            public string MachineType { set; get; }
            public ChannelEventArgs EventArgs { set; get; }
        }
    }
}
