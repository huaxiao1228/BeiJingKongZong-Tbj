using System;
namespace Hnbc.Tools.Logs
{
    public class Config
    {
        #region 单例模式
        static Config _instance;
        static object _lock = new object();
        public static Config Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new Config();
                        }
                    }
                }
                return _instance;
            }
        }
        #endregion 
        //配置常量；所有地方都可以共享，例如医院Type
        public HospitalType HospitalType { get; set; }
        //机器编号 MachineID
        public string MachineID { get; set; }
        //打印文件路径
        public string PrintFilePath { get; set; }
    }
}
