using Hnbc.Access.BusinessServer;
using Hnbc.DSMain.Common;
using Hnbc.Protocol.SerialCode;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Logs;
using Hnbc.Tools.Logs;
using System;
using System.Text;
using System.Threading;
using System.Windows;
namespace Hnbc.DSMain
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        public static string colorRGBtoHx16(int R, int G, int B)
        {
            return System.Drawing.ColorTranslator.ToHtml(System.Drawing.Color.FromArgb(R, G, B));
        }
        MSysUserFramBusiness sysFramBusiness = new MSysUserFramBusiness();
        /// <summary>
        /// 1、构造函数，初始换一个线程，去读取用户，将所有的用户读取出来放入内存。用于指纹匹配
        /// 2、读取上架表信息，放在
        /// </summary>
        public App()
        {
           

            if (LoadMachine())
            {
                Thread thread = new Thread(MianStart);
                thread.IsBackground = true;
                thread.Start();
                // 初始化串口且开启
                SerialAgrMian.Instance.PortName = ConfigUtil.Instance.PortName;
                SerialAgrMian.Instance.BaudRate = ConfigUtil.Instance.BaudRate;
                SerialAgrMian.Instance.isPrint = ConfigUtil.Instance.IsPrintMsg;
                // SerialAgrMian.Instance.isPrint = ConfigUtil.Instance.IsPrintMsg;
                // SerialAgrMian.Instance.OnOpenSerialEventArgs += new OpenSerialEventArgs(Instance_OnOpenSerialEventArgs);
                SerialAgrMian.Instance.Start();
                SmallPrint.Instance.PrintPortName = ConfigUtil.Instance.PrintPortName;
                SmallPrint.Instance.PrintBaudRate = ConfigUtil.Instance.PrintBaudRate;
                SmallPrint.Instance.StartPrintInit();
                SmallDisPlaySerialPortService.Instance.PortName = ConfigUtil.Instance.SmallDisplayPortName;
                SmallDisPlaySerialPortService.Instance.BaudRate = Convert.ToInt32(ConfigUtil.Instance.SmallDisplayBaudRate);
                SmallDisPlaySerialPortService.Instance.Start();
                TCPClientManage.Instance.IPAddress = ConfigUtil.Instance.IPAddress;
                TCPClientManage.Instance.Port = ConfigUtil.Instance.IPPort;
                TCPClientManage.Instance.Start();
            }
            else
            {
                Application.Current.Shutdown();
            }
        }
        public bool LoadMachine()
        {
            try
            {
                //获取机器型号
                OwnerUser.Instance.CurrentMachine = sysFramBusiness.GetSysMachine(ConfigUtil.Instance.MachineNo);
                if (OwnerUser.Instance.CurrentMachine == null)
                {
                    MessageBox.Show("配置文件中的机器编号未能匹配到数据库中机器编号，请联系管理员或者技术负责人!");
                    return false;
                }
                //全局MachineID共享
                Config.Instance.MachineID = OwnerUser.Instance.CurrentMachine.MachineID;
                //系统参数字典
                SysMemory.Instance.SysConfigDictioary = sysFramBusiness.GetSysConfingDictionary();
                OwnerUser.Instance.SysOrganization = sysFramBusiness.GetSysOrganization();
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
            return true;
        }
        /// <summary>
        /// 有线程先去读取默认的数据
        /// 1、用户数据
        /// 2、机器类型
        /// </summary>
        public void MianStart()
        {
            try
            {
                //用户数据
                OwnerUser.Instance.SysListUser = sysFramBusiness.GetSysFramUserList(OwnerUser.Instance.CurrentMachine.MachineID);
                //获取药盒信息
                // SysMemory.Instance.GetSysMemory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.Source + ex.StackTrace);
            }
        }
        private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            //MessageBox.Show("我们很抱歉，当前应用程序遇到一些问题.." + e.Exception,
            //    "意外的操作", MessageBoxButton.OK, MessageBoxImage.Information);//这里通常需要给用户一些较为友好的提示，并且后续可能的操作
            e.Handled = true;//使用这一行代码告诉运行时，该异常被处理了，不再作为UnhandledException抛出了。
            //记录日志
            string innerMessage = "";
            if (e.Exception != null && (e.Exception).InnerException != null&&((e.Exception).InnerException).Message!=null)
            {
                innerMessage=((e.Exception).InnerException).Message;
            }
            ServerLog.Instance.MainLog.Error(string.Format("系统全局异常：{0}{1} {2}{3}", e.Exception.Message, e.Exception.Source, e.Exception.StackTrace, innerMessage));
        }
        void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            //MessageBox.Show("我们很抱歉，当前应用程序遇到一些问题.请联系管理员." + e.ExceptionObject, "意外的操作", MessageBoxButton.OK, MessageBoxImage.Information);
            //记录日志,MessageShow 发布版本时可以先取消掉
            ServerLog.Instance.MainLog.Error("系统全局异常：" + e.ExceptionObject);
        }
        /// <summary>
        /// 以下为，只运行一个实例的方案
        /// </summary>
        static System.Threading.Mutex mutex;
        protected override void OnStartup(StartupEventArgs e)
        {
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            Application.Current.DispatcherUnhandledException += Application_DispatcherUnhandledException;
            mutex = new System.Threading.Mutex(true, "Main");
            if (!mutex.WaitOne(0, false))
            {
                Application.Current.Shutdown();
            }
            else
            {
                //启动主程序
                mutex.ReleaseMutex();
            }
        }
    }
}
