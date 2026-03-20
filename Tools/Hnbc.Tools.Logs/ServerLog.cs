namespace Hnbc.Tools.Logs
{
    public class ServerLog
    {
        /// <summary>
        /// 主程序错误日志
        /// </summary>
        public Logger MainLog { set; get; }
        private static ServerLog instance;// = new OwnerUser();
        private static object _lock = new object();
        public static ServerLog Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new ServerLog();
                        }
                    }
                }
                return instance;
            }
        }
        public ServerLog()
        {
            /// <summary>
            /// 主程序错误日志
            /// </summary>
            MainLog = new Logger(@"\log", "ServerLog", true, (uint)Logger.Level.All);
            MainLog.Start();
        }
    }    
}
