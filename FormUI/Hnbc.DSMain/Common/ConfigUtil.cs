using Hnbc.Tools.Logs;
using System;
using System.Configuration;
namespace Hnbc.DSMain.Common
{
    /// <summary>
    /// 读取配置文件
    /// 单例模式读取
    /// </summary>
    public class ConfigUtil
    {
        private int _zsdTime;

        #region 构造函数进行赋值
        public ConfigUtil()
        {
            MachineNo = ConfigurationManager.AppSettings["MachineNo"];
            PortName = ConfigurationManager.AppSettings["PortName"];
            BaudRate = Convert.ToInt32(ConfigurationManager.AppSettings["BaudRate"]);
            //医院类型赋值
            Config.Instance.HospitalType = (HospitalType)Util.TryInt(ConfigurationManager.AppSettings["HospitalType"]);
            //打印文件地址赋值
            Config.Instance.PrintFilePath = string.Format("{0}\\ReportTemplate\\Default.xml", Environment.CurrentDirectory);
        }
        #endregion
        #region 单例模式
        private static ConfigUtil instance;
        private static object _lock = new object();//私有的，避免类外部对这个对象进行加锁；
        public static ConfigUtil Instance
        {
            get
            {
                if (instance == null)//保证对象创建成功以后，不再进入下面创建对象的程序
                {
                    lock (_lock)//线程等待
                    {
                        if (instance == null)//进入的线程等待，保证创建对象的时候只进入一次
                        {
                            instance = new ConfigUtil();
                        }
                    }
                }
                return instance;
            }
        }
        public int SendTime
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SendTime"]);
                }
                catch (Exception)
                {
                    return 2000;
                }
            }
        }
        public bool IsPrintMsg
        {
            get
            {
                try
                {
                    return Convert.ToBoolean(ConfigurationManager.AppSettings["IsPrintMsg"]);
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }
        public int ZsdTime
        {
            get
            {

                // 优先使用设置的值
                if (_zsdTime > 0)
                {
                    return _zsdTime;
                }

                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["zsdTime"]);
                }
                catch (Exception)
                {
                    return 1000;
                }
            }

            set
            {
                _zsdTime = value; 
            }
        }
      
        #endregion
        /// 本地机器Id
        public string MachineNo { get; set; }
        // 下位机串口号
        public string PortName { get; set; }
        /// 下位机波特率
        public int BaudRate { get; set; }
        string fpengineLevel;
        /// <summary>
        /// 指纹级别。从30-60，有指纹厂商提供
        /// </summary>
        public int FpengineLevel
        {
            get
            {
                try
                {
                    if (fpengineLevel.IsNullOrEmpty())
                    {
                        fpengineLevel = ConfigurationManager.AppSettings["FpengineLevel"];
                    }
                    return Convert.ToInt32(fpengineLevel);
                }
                catch
                {
                    return 60;
                }
            }
        }
        private string isDoubleLock;
        /// <summary>
        /// 双人双锁判断
        /// </summary>
        public bool IsDoubleLock
        {
            get
            {
                try
                {
                    if (isDoubleLock.IsNullOrEmpty())
                    {
                        isDoubleLock = ConfigurationManager.AppSettings["IsDoubleLock"];
                    }
                    return Convert.ToBoolean(isDoubleLock);
                }
                catch
                {
                    return false;
                }
            }
        }
        /// <summary>
        /// 小屏串口
        /// </summary>
        public string SmallDisplayPortName
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["SmallDisplayPortName"];
                }
                catch
                {
                    return "";
                }
            }
        }
        /// <summary>
        /// 小屏波特率
        /// </summary>
        public string SmallDisplayBaudRate
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["SmallDisplayBaudRate"];
                }
                catch
                {
                    return "9600";
                }
            }
        }
        /// <summary>
        /// 小打印机串口
        /// </summary>
        public string PrintPortName
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["SmallPrintPortName"];
                }
                catch
                {
                    return "COM3";
                }
            }
        }
        /// <summary>
        /// 小打印机波特率
        /// </summary>
        public int PrintBaudRate
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["SmallPrintBaudRate"]);
                }
                catch
                {
                    return 9600;
                }
            }
        }
        public string ScheduleName
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["ScheduleName"].ToString();
                }
                catch
                {
                    return "2K";
                }
            }
        }
        /// <summary>
        /// 贴标机的打印机名称
        /// </summary>
        public string PrintName
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["PrintMachineName"];
                }
                catch (Exception)
                {
                    return "TSC TTP-246M Pro";
                }
            }
        }
        public string IPAddress
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["TCPIPAddress"];
                }
                catch (Exception)
                {
                    return "127.0.0.1";
                }
            }
        }
        public string IPPort
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["TCPPort"];
                }
                catch (Exception)
                {
                    return "9133";
                }
            }
        }
        private string menstruum;
        /// <summary>
        /// 溶媒主药贴标模式
        /// </summary>
        public string Menstruum
        {
            get
            {
                try
                {
                    menstruum = ConfigurationManager.AppSettings["MenstruumSet"];
                    return menstruum;
                }
                catch (Exception)
                {
                    return "2";
                }
            }
            set { menstruum = value; }
        }
        /// <summary>
        /// 打印机打印延时
        /// </summary>
        public string PrintTime
        {
            //get
            //{
            //    try
            //    {
            //        return ConfigurationManager.AppSettings["PrintTime"];
            //    }
            //    catch (Exception)
            //    {
            //        return "700";
            //    }
            //}
            get;
            set;
        }
        /// <summary>
        /// 在换批次时，传送带停止的时间
        /// </summary>
        public int StopTime
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["StopTime"]);
                }
                catch (Exception)
                {
                    return 2000;
                }
            }
        }
        /// <summary>
        /// 打印序列号
        /// </summary>
        public string PrintSerial
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["PrintSerial"];
                }
                catch (Exception)
                {
                    return "1001";
                }
            }
        }
        //回传Oracle连接字符串
        public string OracleConnectionString
        {
            get
            {
                try
                {
                    string _connectionString = ConfigurationManager.AppSettings["OracleConnectionString"];
                    return _connectionString;
                }
                catch (Exception)
                {
                    return "";
                }
            }
        }
        //调用对方URl
        public string CallBackUrl
        {
            get
            {
                return ConfigurationManager.AppSettings["CallBackUrl"];
            }
        }

        private bool isAutoLogin;
        /// <summary>
        /// 是否自动登录 true 表示自动登录admin， false 需要填写账号密码
        /// </summary>
        public bool IsAutoLogin
        {
            get
            {
                try
                {
                    return Convert.ToBoolean(ConfigurationManager.AppSettings["IsAutoLogin"].ToString());
                }
                catch
                {
                    return false;
                }


            }
            set { isAutoLogin = value; }
        }
        private bool isCaptureLogin;
        /// <summary>
        /// 是否启用人脸识别登录 true启用人脸，false不启用
        /// </summary>
        public bool IsCaptureLogin
        {
            get
            {
                try
                {
                    return Convert.ToBoolean(ConfigurationManager.AppSettings["IsCaptureLogin"].ToString());
                }
                catch
                {
                    return false;
                }


            }
            set { isCaptureLogin = value; }
        }

        /// <summary>
        /// 打印X坐标放大
        /// </summary>
        public int PrintTemplateX
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["PrintTemplateX"].ToString());
                }
                catch (Exception)
                {
                    return 2;
                }
            }
        }
        /// <summary>
        /// 打印Y坐标放大
        /// </summary>
        public int PrintTemplateY
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["PrintTemplateY"].ToString());
                }
                catch (Exception)
                {
                    return 2;
                }
            }
        }
        /// <summary>
        /// 打印字体放大
        /// </summary>
        public int PrintTemplateSize
        {
            get
            {
                try
                {
                    return Convert.ToInt32(ConfigurationManager.AppSettings["PrintTemplateSize"].ToString());
                }
                catch (Exception)
                {
                    return 3;
                }
            }
        }
        /// <summary>
        /// 是否启用视觉功能 0否，1是
        /// </summary>
        public string IsVision
        {
            get
            {
                try
                {
                    return System.Configuration.ConfigurationManager.AppSettings["IsVision"];
                }
                catch (Exception)
                {
                    return "0";
                }
            }
        }
        /// <summary>
        /// 视觉验证NG是否弹框 0否，1是
        /// </summary>
        public string IsShow
        {
            get
            {
                try
                {
                    return System.Configuration.ConfigurationManager.AppSettings["IsShow"];
                }
                catch (Exception)
                {
                    return "0";
                }
            }
        }



        /// <summary>
        /// 图像保存天数
        /// </summary>
        public int SaveDays
        {
            get
            {
                try
                {
                    return Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SaveDays"]);
                }
                catch
                {
                    return 0;
                };
            }
        }

        /// <summary>
        /// 是否保存OK图
        /// </summary>
        public bool IsSaveOKImage
        {
            get
            {
                return Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsSaveOKImage"].ToString());
            }
        }
        /// <summary>
        /// 是否保存NG图
        /// </summary>
        public bool IsSaveNGImage
        {
            get
            {
                return Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsSaveNGImage"].ToString());
            }
        }

        /// <summary>
        /// 相机曝光时间
        /// </summary>
        public int ExposureTime
        {
            get
            {
                try
                {
                    return Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ExposureTime"]);
                }
                catch
                {
                    return 0;
                };
            }
        }

        /// <summary>
        /// 相机增益
        /// </summary>
        public int GainValue
        {
            get
            {
                try
                {
                    return Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["GainValue"]);
                }
                catch
                {
                    return 0;
                };
            }
        }
    }
}
