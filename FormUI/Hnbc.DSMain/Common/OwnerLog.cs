using Hnbc.Tools.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.DSMain
{
    /// <summary>
    /// 主要用于日志类使用
    /// </summary>
    public class OwnerLog
    {
        /// <summary>
        /// 主程序错误日志
        /// </summary>
        //public static  
        public Logger MainLog { set; get; }

        /// <summary>
        /// 手术流程
        /// </summary>
        //public static  
        public Logger TechLog { set; get; }

        private static OwnerLog instance;// = new OwnerUser();
        private static object _lock = new object();
        public static OwnerLog Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new OwnerLog();
                        }
                    }
                }
                return instance;
            }
        }

        public OwnerLog()
        {
            /// <summary>
            /// 主程序错误日志
            /// </summary>
            MainLog = new Logger(@"\log", "Main", true, (uint)Logger.Level.All);
            MainLog.Start();

            //手术流程日志
            TechLog = new Logger(@"\log", "Tech", true, (uint)Logger.Level.All);
            TechLog.Start();

        }




    }

 
    
}
