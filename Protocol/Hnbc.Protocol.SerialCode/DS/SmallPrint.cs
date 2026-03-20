using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Analy;
using Hnbc.Tools.Logs;
using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
namespace Hnbc.Protocol.SerialCode
{
    /// <summary>
    /// 打印机类
    /// </summary>
    public class SmallPrint
    {
        private static object _lock = new object();
        private static SmallPrint instance;// = new OwnerUser();
        public static SmallPrint Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new SmallPrint();
                        }
                    }
                }
                return instance;
            }
        }
        private string printPortName = "COM9";
        /// <summary>
        /// 串口
        /// </summary>
        public string PrintPortName
        {
            get { return printPortName; }
            set { printPortName = value; }
        }
        private int printBaudRate = 19200;
        /// <summary>
        /// 波特率
        /// </summary>
        public int PrintBaudRate
        {
            get { return printBaudRate; }
            set { printBaudRate = value; }
        }
        /// <summary>
        /// 串口类
        /// </summary>
        private SerialPort printPort = new SerialPort();
        /// <summary>
        /// 构造函数
        /// </summary>
        public SmallPrint()
        {
            printPort.DataReceived += comm_DataReceived;
            printPort.PinChanged += printPort_PinChanged;
            printPort.ErrorReceived += printPort_ErrorReceived;
        }
        /// <summary>
        /// 打印机初始化
        /// </summary>
        public void StartPrintInit()
        {
            IsCallBackComple = false;
            printPort.PortName = PrintPortName;
            printPort.BaudRate = PrintBaudRate;
            printPort.RtsEnable = true;
            printPort.DataBits = 8;
            printPort.Parity = Parity.None;
            printPort.StopBits = StopBits.One;
            printPort.DtrEnable = true; 
        }
        void printPort_ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            Console.WriteLine("");
        }
        void printPort_PinChanged(object sender, SerialPinChangedEventArgs e)
        {
            Console.WriteLine("");
        }
        /// <summary>
        ///打印一行内容,自动换行
        /// </summary>
        /// <param name="content"></param>
        public void PrintString(string content)
        {
            try
            {
                byte[] strBuffer = Encoding.Default.GetBytes(content + Environment.NewLine);
                Send(strBuffer);
                //每打印一行休眠100ms；保证打印的速度和代码的速度一致
                //  Thread.Sleep(100);
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("小打印机发送打印指令出错：{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }
        private void Send(byte[] cmds)
        {
            try
            {
                printPort.Write(cmds, 0, cmds.Length);            
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// //切纸，mode  切纸方式 ，0-全切，1-半切
        /// </summary>
        /// <param name="mode"></param>
        public void CutPaper(int mode = 0)
        {
            try
            {
                byte[] cmd = { 0x1d, 0x56, 0x42, 0x64 };
                if (mode == 0)  //全切
                {
                    cmd[2] = 0x41;
                }
                Send(cmd);
            }
            catch (Exception ex)
            {
                //OwnerLog.Instance.MainLog.Info("Print CutPaper " + ex.Message + ex.StackTrace);
            }
        }
        /// <summary>
        /// 设置对齐 0-左对齐，1-中间对齐
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        public void SetAlignment(Alignment mode)
        {
            try
            {
                byte[] cmd = new byte[3];
                cmd[0] = 0x1B;
                cmd[1] = 0x61;
                cmd[2] = Convert.ToByte(mode);
                Send(cmd);
            }
            catch (Exception ex)
            {
                //OwnerLog.Instance.MainLog.Info("Print SetAlignment " + ex.Message + ex.StackTrace);
            }
        }
        byte CFontModeCmd = 0x00;
        byte EFontModeCmd = 0x00;
        /// <summary>
        /// 设置字体倍宽倍高，设置成功返回0
        /// </summary>
        /// <param name="width">0:正常宽度</param>
        /// <param name="height">0:正常高度</param>
        /// <returns></returns>
        public void SetFontSize(int width, int height)
        {
            byte[] cmdC = { 0x1c, 0x21, 0 };
            byte[] cmdE = { 0x1b, 0x21, 0 };
            if (width != 0)//倍宽
            {
                CFontModeCmd |= 0x04;
                EFontModeCmd |= 0x20;
            }
            else
            {
                CFontModeCmd &= 0x04 ^ 0xff;    //把相应位置0
                EFontModeCmd &= 0x20 ^ 0xff;
            }
            if (height != 0)//倍高
            {
                CFontModeCmd |= 0x08;
                EFontModeCmd |= 0x10;
            }
            else
            {
                CFontModeCmd &= 0x08 ^ 0xff;    //把相应位置0
                EFontModeCmd &= 0x10 ^ 0xff;
            }
            try
            {
                cmdC[2] = CFontModeCmd;
                Send(cmdC);
                Thread.Sleep(200);
                cmdE[2] = EFontModeCmd;
                Send(cmdE);
            }
            catch (Exception ex)
            {
                //OwnerLog.Instance.MainLog.Info("Print SetFontSize " + ex.Message + ex.StackTrace);
            }
        }
        //记录缺纸状态
        public string receivStatus { get; set; }
        /// <summary>
        /// 串口返回数据，不需要处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void comm_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {         
            int i = printPort.BytesToRead;
            byte[] buf = new byte[i];
            printPort.Read(buf, 0, i);
            string revice = ConvertUtil.ByteToHexStr(buf);
            string[] receive = revice.Split(' ');
            if (receive.Length == 5)
            {
                if (receive[2] == "0C")//0C缺纸状态
                {
                    receivStatus = "打印机缺纸";
                }
            }
            //证明回调完成
            IsCallBackComple = true;
        }
        //记录是否回调完成;默认为false
        public bool IsCallBackComple { get; set; }
        /// <summary>
        /// 设置自动返回状态
        /// </summary>
        public void SetAutoReturnState()
        {
            byte[] cmd = { 0x1D, 0x61, 0x01, 0x02, 0x04, 0x08 };
            Send(cmd);
        }
        public void GetPaperStatus()
        {
            byte[] cmd = { 0x1D, 0x72, 0x01};
            Send(cmd);
        }
        /// <summary>
        /// 关闭
        /// </summary>
        public void Close()
        {
            try
            {
                printPort.Close();
            }
            catch (Exception ex)
            {
                //OwnerLog.Instance.MainLog.Info(ex.Message + ex.StackTrace);
            }
        }
        /// <summary>
        /// 打开串口
        /// </summary>
        public void Open()
        {
            try
            {
                printPort.Open();
            }
            catch (Exception ex)
            {
                //OwnerLog.Instance.MainLog.Info(ex.Message + ex.StackTrace);
            }
        }
    }
}
