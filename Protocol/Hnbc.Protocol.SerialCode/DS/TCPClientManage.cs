using Beetle;
using Hnbc.Tools.FastJson;
using Hnbc.Tools.Logs;
using Hnbc.Tools.Tcp;
using System;
using System.Threading;
namespace Hnbc.Protocol.SerialCode.DS
{
    public delegate void DataReceive(object sender, ChannelReceiveEventArgs e);
    public class TCPClientManage
    {
        #region <<Instance>>
        private static TCPClientManage instance;
        private static object _lock = new object();
        /// <summary>
        /// 单例模式
        /// </summary>
        public static TCPClientManage Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new TCPClientManage();
                        }
                    }
                }
                return instance;
            }
        }
        #endregion
        /// <summary>
        /// 接收事件
        /// </summary>
        public DataReceive OnReceive;
        private string ipAddress;
        /// <summary>
        /// IP地址
        /// </summary>
        public string IPAddress
        {
            get { return ipAddress; }
            set { ipAddress = value; }
        }
        private string port;
        /// <summary>
        /// 端口
        /// </summary>
        public string Port
        {
            get { return port; }
            set { port = value; }
        }
        private BeetleClient _client;
        private TCPClientManage()
        {
            _client = new BeetleClient();
            _client.OnChannelConnected += OnChannelConnected;
        }
        public void Start()
        {
            if(_client==null)
            {
                _client = new BeetleClient();
                _client.OnChannelConnected += OnChannelConnected;
            }
            if(!_client.ConnectionState)
            {
                _client.CreateClient(this.ipAddress, Convert.ToInt32(this.port));
            }
            _client.OnDataReceive = OnDataReceive;
        }
        private void OnChannelConnected(object sender, TcpServer e)
        {
            TCPCommand tcp = new TCPCommand();
            tcp.MessageType = "1";
            tcp.Registr.MachineType = "14";
            string msg =JSON.ToJSON(tcp);
            TCPClientManage.Instance.SendMsg(msg);
        }
        /// <summary>
        /// 接收数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDataReceive(object sender, ChannelReceiveEventArgs e)
        {
            string value = e.Channel.Coding.GetString(e.Data.Array, e.Data.Offset, e.Data.Count);
            //暂时不需要接收端
            ServerLog.Instance.MainLog.Info("接收TCP服务器消息：" + value);
        }
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="msg"></param>
        public void SendMsg(string msg)
        {
            if (_client.ConnectionState)
            {
                _client.Send(msg);
                ServerLog.Instance.MainLog.Info("发送消息：" + msg);
                Thread.Sleep(200);
            }
        }
    }
}
