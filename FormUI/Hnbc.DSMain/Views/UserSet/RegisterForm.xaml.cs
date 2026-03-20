using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Hnbc.Tools.Fpeng;
using System.Threading;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using System.Windows.Media.Animation;
using Hnbc.Tools.Logs;

namespace Hnbc.DSMain.Views
{
    /// <summary>
    /// LoginView.xaml 的交互逻辑
    /// </summary>
    public partial class RegisterForm : Window
    {


        private System.Timers.Timer timer = null;

        /// <summary>
        /// 指纹登录次数
        /// </summary>
        private int Index = 0;
        /// <summary>
        /// 指纹是否已经输入
        /// </summary>
        private bool IsfgInput = false;
        /// <summary>
        /// 显示信息
        /// </summary>
        private string Msg { set; get; }

        //字符串
        private byte[] refstr;
        private byte[] matstr;

        public byte[] FpPoint { get; set; }
        public string RegisterData { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="minWindow"></param>
        public RegisterForm()
        {
            InitializeComponent();

            this.Loaded += RegisterForm_Loaded;
            refstr = new Byte[512];
            matstr = new Byte[512];
            //timer = new System.Timers.Timer(300);
            //timer.Elapsed += new System.Timers.ElapsedEventHandler(timer_Elapsed);
            //timer.Enabled = true;
            ////启动定时器
            //timer.Start();
        }

        void RegisterForm_Loaded(object sender, RoutedEventArgs e)
        {
            //OpenDevice();
            // 先打开设备
            Thread t = new Thread(OpenDevice);
            t.IsBackground = true;
            t.Start();
        }
        /// <summary>
        /// 注册失败
        /// </summary>
        //是否失败，自己手动关闭的，失败后关闭
        public bool ISRegisterData = false;

        Thread regThread;
        private void StopThread()
        {
            try
            {
                if (IsDeviceOpen)
                {
                    Fingerdll.ZAZCloseDeviceEx(_handle);
                    IsDeviceOpen = false;
                }
            }
            catch (Exception ex)
            {
                Fingerdll.ZAZCloseDeviceEx(_handle);
                ServerLog.Instance.MainLog.Error("RegisterForm.xaml.cs 关闭线程失败，ex" + ex.ToString());
            }
        }

        private IntPtr _handle;
        bool IsRegister = true;
        bool IsDeviceOpen = true;
        public void OpenDevice()
        {
            byte[] iPwd = new byte[4];

            Fingerdll.ZAZCloseDeviceEx(_handle);
            if (Fingerdll.ZAZOpenDeviceEx(ref _handle, 2, 0, 0, 2, 0) >= 0)
            {
                IsDeviceOpen = true;
                UpdateMessage("设备打开成功");
                if (IsRegister)
                {
                    StartGetoneimg();
                }

                if (Msg == null)
                {
                    UpdateMessage("请录入指纹");
                }
            }
            else
            {
                UpdateMessage("打开设备失败");
            }
        }
        #region 指纹验证方法
        //线程关 
        private string _type = string.Empty;
        /// <summary>
        /// 注册指纹
        /// </summary>
        private void StartGetoneimg()
        {
            _type = "register";
            regThread = new Thread(new ThreadStart(FGetoneimg));
            regThread.Start();
            regThread.IsBackground = true;
            if (!regThread.IsAlive)
            {
                Thread.Sleep(100);
            }
        }
        private unsafe void FGetoneimg()
        {
            // TODO: Add your control notification handler code here        
            UInt32 nDevAddr = 0xffffffff;
            if (Getimg(_handle, nDevAddr, 1) > 0)
            {
                GetImageByte(nDevAddr, _type);

            }
        }
        public const int IMAGE_SIZE = (256 * 288);
        int Getimg(IntPtr hHandle, UInt32 nDevAddr, int buffer)
        {
            int ret = 0;
            byte[] ImgData = new byte[IMAGE_SIZE];
            int iBuffer = buffer;
            int timeout = 3000;   //定义等待超时
        /****************获取图像*********/

        BEIG1:
            ret = Fingerdll.ZAZGetImage(hHandle, nDevAddr);  //获取图象 
            if (ret == 2)
            {
                UpdateMessage("请录入指纹");
            }
            else if (ret == 0)
            {
                UpdateMessage("获取图像成功...");
                ret = Fingerdll.ZAZGenChar(hHandle, nDevAddr, iBuffer);  //生成模板
                if (ret != 0)
                {
                    UpdateMessage("获取失败,请重新录入");//Fingerdll.ZAZErr2Str(ret)                     
                    //return 0;
                }
                else
                {
                    UpdateMessage("生成指纹特征" + buffer.ToString());
                }
                Thread.Sleep(10);
            }
            else
            {
                UpdateMessage("请录入指纹"); //UpdateMessage(Fingerdll.ZAZErr2Str(ret));
                return 0;
            }
            if (ret == 2 || ret < 0)
            {
                //超时判断
                UpdateMessage("请录入指纹"); //,等待-" + timeout.ToString() + "秒");
                if (timeout < 0)
                {
                    UpdateMessage("等待超时");
                    StopThread();
                    return 0;
                }
                timeout--;
                Thread.Sleep(10); goto BEIG1;
            }

        BEIG2:

            if (ret == 0)
            {
                //超时判断
                ret = Fingerdll.ZAZGetImage(hHandle, nDevAddr);  //获取图象 
                UpdateMessage("等待手指拿开-");
                if (timeout < 0)
                {
                    UpdateMessage("等待超时");
                    StopThread();
                    return 0;
                }
                timeout--;
                Thread.Sleep(10);
                goto BEIG2;
            }
            if (ret == 1)
            {
                UpdateMessage("请录入指纹"); //UpdateMessage(Fingerdll.ZAZErr2Str(ret));
                return 0;
            }
            return 1;
        }

        byte[] _tempSaveDevice = new Byte[256 * 288];
        byte[] _currentDevice = new Byte[256 * 288];
        int GetImageByte(UInt32 nDevAddr, string type)
        {
            byte[] ImgData = new byte[512];

            int ImgLen = 0;

            int ret = Fingerdll.ZAZUpChar(_handle, nDevAddr, 1, ref ImgData[0], ref ImgLen);

            if (ret != 0)
            {
                UpdateMessage("采集失败"); //UpdateMessage(Fingerdll.ZAZErr2Str(ret));
                FGetoneimg();
                ISRegisterData = true;
                return 0;
            }
            else
            {
                //图片转成字符串
                string str = ToHexString(ImgData);
                UpdateMessage("采集特征点成功");
                if (type == "register")
                {
                    RegisterData = Convert.ToBase64String(ImgData);
                    this.Dispatcher.BeginInvoke((Action)delegate { this.DialogResult = true; });
                    StopThread();
                }
            }
            return -1;
        }
        // 0xae00cf => "AE00CF "
        public string ToHexString(byte[] bytes)
        {
            string hexString = string.Empty;
            if (bytes != null)
            {
                StringBuilder strB = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    strB.Append(bytes[i].ToString("X2"));
                }
                hexString = strB.ToString();
            } return hexString;
        }
        /// <summary>
        /// 16进制字节数组转字符串
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="delimiter">每个字节之间的分隔符</param>
        /// <returns></returns>
        public string ByteToHexStr(byte[] bytes, string delimiter = "")
        {
            string returnStr = "";
            if (bytes != null)
            {
                returnStr = bytes.Aggregate(returnStr, (current, t) => current + delimiter + t.ToString("X2"));
            }
            return returnStr;
        }
        #endregion
        public void UpdateMessage(string msg, bool IsDelay = false)
        {
            if (msg != null)
            {
                this.Dispatcher.BeginInvoke((Action)delegate { labMessage.Content = msg; });

                if (IsDelay)
                {
                    Thread.Sleep(1000);
                }
            }
        }

        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            StopThread();
            //关闭指纹,
            //Fpengine.CloseDevice();
            //timer.Stop();
            //timer.Enabled = false;
            //经过协商，取消 关闭登录窗体
            Close();
            //Environment.Exit(0);
        }

        /// <summary>
        /// 拖拽窗体
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            base.DragMove();
        }

        public Hnbc.Tools.Logs.Logger MainLog { set; get; }




    }
}
