using Hnbc.Tools.Logs;
using Hnbc.Tools.Serial;
using System;
using System.Collections;
using System.Threading;
namespace Hnbc.Protocol.SerialCode.DS
{    /// <summary>
     /// 串口协议启动解析类，为静态或者单例模式类
     /// 所有的事件都采用委托，不采用事件操作
     /// 主要防止注册多个事件，导致数据重复
     /// </summary>
    public class SerialAgrMian
    {
        /// <summary>
        /// PLC 返回的信息
        /// </summary>
        public ReceivePLCProtocolArgs OnReceivePlcProtocolArgs;

        public ReceivePLCNoPrint OnReceivePLCNoPrint;
        /// <summary>
        /// 此委托不受任何指令支配，他接受所有的协议上传，
        /// 到主界面用于记录日志，和显示状态栏。
        /// 表示所有的全局的委托。
        /// </summary>
        /// <param name="sender">this</param>
        /// <param name="args">协议返回参数</param>
        public EveryALLEventArgs OnEveryALLEventArgs;
        /// <summary>
        /// 串口打开时候 事件 是否打开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="status"></param>
        public OpenSerialEventArgs OnOpenSerialEventArgs;
        /// <summary>
        /// 串口数据日志类型
        /// </summary>
        public Logger SerialLog { set; get; }
        /// <summary>
        /// 串口服务类
        /// </summary>
        private SerialPortService SerialPortService;
        private static SerialAgrMian instance;
        private static object _lock = new object();
        /// <summary>
        /// 单例模式
        /// </summary>
        public static SerialAgrMian Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new SerialAgrMian();
                        }
                    }
                }
                return instance;
            }
        }
        private int baudRate = 9600;//默认值
        /// <summary>
        /// 波特率
        /// </summary>
        public int BaudRate
        {
            get { return baudRate; }
            set { baudRate = value; }
        }
        private string portName = "COM10"; //默认值
        /// <summary>
        /// COM口
        /// </summary>
        public string PortName
        {
            get { return portName; }
            set { portName = value; }
        }
        /// <summary>
        /// 串口是否打开
        /// </summary>
        public bool IsOpen { set; get; }
        /// <summary>
        /// 串口开启
        /// </summary>
        public void Start()
        {
            /// <summary>
            /// 串口数据日志类型
            /// </summary>
            SerialLog = new Logger(@"\log", "SerialPort", true, (uint)Logger.Level.All);
            SerialLog.Start();
            SerialPortService = new SerialPortService();
            SerialPortService.Agreement = new Agreement(8, 0x88); //如果此参数为null,则 数据为原始数据
            SerialPortService.BaudRate = BaudRate;
            SerialPortService.PortName = PortName;
            SerialPortService.DtrEnable = false;
            SerialPortService.OnOpenClose += new SerialOpenClosedEvent(SerialPortService_OnOpenClose);
            SerialPortService.OnSerialRevice += new SerialReviceEventArgsEvent(SerialPortService_OnSerialRevice);
            SerialPortService.Start();
            IsOpen = SerialPortService.IsOpend;
            //发送对列线程
            Thread thread = new Thread(QueueSendPro);
            thread.IsBackground = true;
            thread.Start();
        }
        /// <summary>
        /// 关闭串口
        /// </summary>
        public void Stop()
        {
            SerialPortService.Stop();
        }
        /// <summary>
        /// 发送对列
        /// </summary>
        private Queue SendProQueue = Queue.Synchronized(new Queue());
        /// <summary>
        /// 发送指令装入对列
        /// </summary>
        /// <param name="sendProtocol"></param>
        public void AddSendQueue(byte[] sendProtocol)
        {
            SendProQueue.Enqueue(sendProtocol);
        }
        /// <summary>
        /// 线程执行
        /// </summary>
        private void QueueSendPro()
        {
            while (true)
            {
                try
                {
                    byte[] sendProtocol = SendProQueue.Count > 0 ? (byte[])SendProQueue.Dequeue() : null;
                    if (sendProtocol != null)
                    {
                        SerialPortService.Send(sendProtocol);
                        SerialLog.Info("发送指令:" + sendProtocol.ByteToHexStr());
                    }
                }
                catch (Exception ex)
                {
                    string message = Util.ReturnExceptInfo(ex);
                    SerialLog.Error(string.Format("发送异常:{0}", message));
                }
                //否则就发生死锁
                Thread.Sleep(100); //暂时定位100，担心下位机处理不过来。
            }
        }
        /// <summary>
        /// 检查校验码是否一致
        /// </summary>
        /// <param name="byterevice"></param>
        /// <returns></returns>
        bool CalcationReceiveData(byte[] byterevice)
        {
            //接收到的校验码
            byte CheckData = byterevice[4];
            //接收到消息体计算后的检验码
            byte buff = byterevice.CalcationCheckout(7);
            if (CheckData == buff)
            {
                return true;
            }
            return false;
        }
        public bool isRecive { set; get; }
        private string ElecIdKey = string.Empty;
        public string ElecId = string.Empty;
        public bool isPrint = false;
        /// <summary>
        /// 串口返回数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void SerialPortService_OnSerialRevice(object sender, ReviceEventArgs args)
        {
            #region 用于打印进行测试
            //if (OnReceivePlcProtocolArgs != null)
            //{
            //    OnReceivePlcProtocolArgs(this, null);
            //}
            //return;
            #endregion
            //1、串口收到数据
            if (args.EventType == EventType.SerialRevice)
            {
                byte[] byterevice = args.ReviceBytes;
                //Hex 16进制 字符串
                string byteHexStr = args.ReviceString;
                ReceiveProtocol receivePro = new ReceiveProtocol();
                receivePro.ReviceBytes = byterevice;
                receivePro.ReviceHexString = byteHexStr;
                receivePro.InstructionType = (InstructionType)Convert.ToInt32(byterevice[1]);
                SerialLog.Info(string.Format("收到PLC{0}指令:{1}", GetType(byterevice), byteHexStr));
                isRecive = true;
                if (isPrint)
                {
                    switch (receivePro.InstructionType)
                    {
                        //取药
                        case InstructionType.MachineReady:   //打印竟然返回初始化的指令  
                            SerialLog.Info("初始化了~~~~");
                            break;
                        case InstructionType.PrintRequest:
                            if (OnReceivePlcProtocolArgs != null)
                            {
                                OnReceivePlcProtocolArgs(this, receivePro);
                            }
                            break;
                        case InstructionType.NoPrint:
                            if (OnReceivePLCNoPrint != null)
                            {
                                OnReceivePLCNoPrint(this, receivePro);
                            }
                            break;
                        case InstructionType.BackMessge:
                            //应下位机的要求，在进入设定高度时，发送进入设定高度指令后，马上发送一个停止指令
                            int backType = Convert.ToInt32(receivePro.InstructionType);
                            if (backType == 149 || backType == 148 || backType == 147)
                            {
                                byte[] buff = FactoryCommand.MachineStop();
                                this.AddSendQueue(buff);
                            }
                            break;
                    }
                }
                else
                {
                    switch (receivePro.InstructionType)
                    {
                        //取药
                        case InstructionType.MachineReady:   //打印竟然返回初始化的指令  
                            SerialLog.Info("初始化了~~~~");
                            break;

                        //case InstructionType.HavePrint:
                        //    if (OnReceivePlcProtocolArgs != null)
                        //    {
                        //        OnReceivePlcProtocolArgs(this, receivePro);
                        //    }
                        //    break;
                        case InstructionType.PrintRequest:
                            if (OnReceivePlcProtocolArgs != null)
                            {
                                OnReceivePlcProtocolArgs(this, receivePro);
                            }
                            break;
                        case InstructionType.BackMessge:
                            //应下位机的要求，在进入设定高度时，发送进入设定高度指令后，马上发送一个停止指令
                            int backType = Convert.ToInt32(receivePro.InstructionType);
                            if (backType == 149 || backType == 148 || backType == 147)
                            {
                                byte[] buff = FactoryCommand.MachineStop();
                                this.AddSendQueue(buff);
                            }
                            break;
                    }
                }
                if (OnEveryALLEventArgs != null)
                {
                    OnEveryALLEventArgs(this, receivePro);
                }
            }
        }
        public string GetType(byte[] byterevice)
        {
            string type = "";
            if (byterevice != null && byterevice.Length > 4)
            {
                InstructionType name = (InstructionType)Convert.ToInt32(byterevice[1]);
                try
                {
                    type = name.GetEnumDescription();
                }
                catch
                {
                    type = "指令转换异常";
                }
            }
            return type;
        }
        public void SerialPortService_OnOpenClose(object sender, OpenCloseEventArgs args)
        {
            if (OnOpenSerialEventArgs != null)
                OnOpenSerialEventArgs(this, args.IsOpen);
        }
        private int index = 0;
        /// <summary>
        /// 流水号
        /// </summary>
        public byte GetNumer()
        {
            if (index >= 255)
            {
                index = 0;
            }
            index++;
            return Convert.ToByte(index);
        }
    }
}
