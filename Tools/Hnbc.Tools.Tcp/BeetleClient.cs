using Beetle;
using System;
using System.Text;
using System.Threading;
namespace Hnbc.Tools.Tcp
{
    /// <summary>
    /// Tcp客户端
    /// </summary>
    public class BeetleClient
    {
        /// <summary>
        /// 委托接受数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public Receive OnDataReceive;
        /// <summary>
        /// 委托：链接主动断开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public ChannelDisposed OnChannelDisposed;
        /// <summary>
        /// 链接成功
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public CleintChannelConnected OnChannelConnected;
        /// <summary>
        /// 连接状态
        /// </summary>
        public bool ConnectionState { set; get; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public BeetleClient()
        {
            TcpUtils.Setup(100, 1, 1);
            Thread thread = new Thread(Reconnect);
            thread.IsBackground = true;
            thread.Start();
        }
        /// <summary>
        /// 创建链接
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        public void CreateClient(string ip, int port)
        {
            Ip = ip;
            Port = port;
            //Connect();
        }
        /// <summary>
        /// 重新连接
        /// </summary>
        private void Reconnect()
        {
            while (true)
            {
                if (tcpChannel != null)
                {
                    if (ConnectionState == false)
                    {
                        Connect();
                    }
                }
                else
                {
                    Connect();
                }
                Thread.Sleep(3000);
            }
        }
        private TcpChannel tcpChannel;
        private string Ip;
        private int Port;
        /// <summary>
        /// 连接
        /// </summary>
        private void Connect()
        {
            try
            {
                tcpChannel = TcpServer.CreateClient(Ip, Port);
                //绑定错误
                tcpChannel.ChannelError += EventChannelError;
                //绑定数据流接收事件
                tcpChannel.DataReceive = EventDataReceive;
                //连接断开事件
                tcpChannel.ChannelDisposed += ChannelDisposed;
                //开始接收数据
                tcpChannel.BeginReceive();
                ConnectionState = true;
                if (OnChannelConnected != null)
                {
                    OnChannelConnected(tcpChannel, tcpChannel.Server);
                }
            }
            catch (Exception ex)
            {
                ConnectionState = false;
            }
        }
        /// <summary>
        /// 错误事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EventChannelError(object sender, ChannelErrorEventArgs e)
        {
            ConnectionState = false;
        }
        /// <summary>
        /// 接受数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EventDataReceive(object sender, ChannelReceiveEventArgs e)
        {
            string value = e.Channel.Coding.GetString(e.Data.Array, e.Data.Offset, e.Data.Count);
            string dataUtf8 = Encoding.Default.GetString(e.Data.Array, e.Data.Offset, e.Data.Count);
            if (OnDataReceive != null)
            {
                OnDataReceive(sender, e);
            }
        }
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="msg"></param>
        public void Send(string msg)
        {
            try
            {
                StringMessage message = new StringMessage();
                message.Value = msg;
                tcpChannel.Send(message);
            }
            catch
            {
                ConnectionState = false;
            }
        }
        /// <summary>
        /// 断开事件，主动在连接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ChannelDisposed(object sender, ChannelDisposedEventArgs e)
        {
            ConnectionState = false;
            if (OnChannelDisposed != null)
            {
                OnChannelDisposed(sender, e);
            }
        }
    }
}
