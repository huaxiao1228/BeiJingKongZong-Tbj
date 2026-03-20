using System.Runtime.InteropServices;
namespace Hnbc.Tools.Analy
{
    public static class ConnectedStateUitl
    {
        private const int INTERNET_CONNECTION_MODEM = 1;
        private const int INTERNET_CONNECTION_LAN = 2;
        private const int INTERNET_CONNECTION_PROXY = 4;
        private const int INTERNET_CONNECTION_MODEM_BUSY = 8;
        //声明外部的函数：
        [DllImport("winInet.dll ")]
        private static extern bool InternetGetConnectedState(
            ref  int Flag,
            int dwReserved
        );
        /// <summary>
        /// 判断本机连接状态
        /// </summary>
        /// <returns></returns>
        public static ConnectStateEnum GetNetConStatus()
        {
            int Flag = 0;
            if (!InternetGetConnectedState(ref Flag, 0))
            {
                return ConnectStateEnum.INTERNET_CONNECTION_DISCONNECT;
            }
            else
            {
                if ((Flag & INTERNET_CONNECTION_MODEM) != 0)
                    return ConnectStateEnum.INTERNET_CONNECTION_MODEM;
                if ((Flag & INTERNET_CONNECTION_LAN) != 0)
                    return ConnectStateEnum.INTERNET_CONNECTION_LAN;
                if ((Flag & INTERNET_CONNECTION_PROXY) != 0)
                    return ConnectStateEnum.INTERNET_CONNECTION_PROXY;
                if ((Flag & INTERNET_CONNECTION_MODEM_BUSY) != 0)
                    return ConnectStateEnum.INTERNET_CONNECTION_MODEM_BUSY;
            }
            return ConnectStateEnum.INTERNET_CONNECTION_DISCONNECT;
        }
    }
    public enum ConnectStateEnum
    {
        [EnumDescription("网络连接失败")]
        INTERNET_CONNECTION_DISCONNECT = 0,
        [EnumDescription("调制解调器连接到互联网")]
        INTERNET_CONNECTION_MODEM = 1,
        [EnumDescription("局域网连接到互联网")]
        INTERNET_CONNECTION_LAN = 2,
        [EnumDescription("代理服务器连接到互联网")]
        INTERNET_CONNECTION_PROXY = 4,
        [EnumDescription("不在使用调制解调器连接到互联网")]
        INTERNET_CONNECTION_MODEM_BUSY = 8,
    }
}
