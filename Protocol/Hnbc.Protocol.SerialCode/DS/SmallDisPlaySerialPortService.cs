using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Serial;
using System;
using System.Collections;
using System.Threading;
namespace Hnbc.Protocol.SerialCode
{
    public class SmallDisPlaySerialPortService
    {
        #region<<单例>>
        private static SmallDisPlaySerialPortService instance;
        public static SmallDisPlaySerialPortService Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SmallDisPlaySerialPortService();
                }
                return instance;
            }
        }
        #endregion
        #region Properties
        private int baudRate = 9600;//默认值
        /// <summary>
        /// 波特率
        /// </summary>
        public int BaudRate
        {
            get { return baudRate; }
            set { baudRate = value; }
        }
        private string portName = "COM1"; //默认值
        /// <summary>
        /// COM口
        /// </summary>
        public string PortName
        {
            get { return portName; }
            set { portName = value; }
        }
        /// <summary>
        /// 串口服务类
        /// </summary>
        private SerialPortService SerialPortService;
        /// <summary>
        /// 串口打开时候 事件 是否打开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="status"></param>
        public event OpenSerialEventArgs OnOpenSerialEventArgs;
        /// <summary>
        /// 串口通信异常上报
        /// </summary>
        public event ReceiveSerialError OnReceiveSerialError;
        //汉字字符控制指令
        byte CFontModeCmd = 0;
        //西文字符控制指令
        byte EFontModeCmd = 0;
        //当前打印机状态
        int currState = 0;
        #endregion
        private SmallDisPlaySerialPortService()
        {
        }
        public void Start()
        {
            SerialPortService = new SerialPortService();
            SerialPortService.Agreement = null; //如果此参数为null,则 数据为原始数据
            SerialPortService.BaudRate = BaudRate;
            SerialPortService.PortName = PortName;
            SerialPortService.DtrEnable = false;
            SerialPortService.OnOpenClose += new SerialOpenClosedEvent(SerialPortService_OnOpenClose);
            SerialPortService.OnSerialRevice += new SerialReviceEventArgsEvent(SerialPortService_OnSerialRevice);
            SerialPortService.Start();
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
            if (SerialPortService != null)
                SerialPortService.Stop();
        }
        /// <summary>
        /// 发送对列
        /// </summary>
        private Queue SendProQueue = Queue.Synchronized(new Queue());
        /// <summary>
        /// 发送打印内容,打印一行自动换行
        /// </summary>
        /// <param name="Content"></param>
        public void SendContent(byte[] Content)
        {
            AddSendQueue(Content);
        }
        /// <summary>
        /// 发送指令装入对列
        /// </summary>
        /// <param name="sendProtocol"></param>
        public void AddSendQueue(byte[] sendMsg)
        {
            SendProQueue.Enqueue(sendMsg);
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
                    byte[] sendMsg = SendProQueue.Count > 0 ? (byte[])SendProQueue.Dequeue() : null;
                    if (sendMsg != null)
                    {
                        SerialPortService.Send(sendMsg);
                        byte[] srcArray = new byte[] { 0xFF, 0xFF, 0xFF };
                        SerialPortService.Send(srcArray);
                    }
                }
                catch (Exception ex)
                {
                }
                //否则就发生死锁
                Thread.Sleep(200); //暂时定位200，担心下位机处理不过来。
            }
        }
        /// <summary>
        /// 串口返回数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void SerialPortService_OnSerialRevice(object sender, ReviceEventArgs args)
        {
            //1、串口收到数据
            if (args.EventType == EventType.SerialRevice)
            {
                //二进制协议已经解析
                byte[] byterevice = args.ReviceBytes;
                if (byterevice == null)
                {
                    return;
                }
                byte cmd = byterevice[0];
                int state = 0;
                //缺纸 0x20
                if ((cmd & 0x20) > 1)
                {
                    state = (int)StatusFlag.POS_PS_PAPEROUT;
                }
                //上盖打开 0x04
                if ((cmd & 0x04) > 1)
                {
                    state = (int)StatusFlag.POS_PS_DOOROPEN;
                }
                //错误 0x40
                if ((cmd & 0x40) > 1)
                {
                    state = (int)StatusFlag.POS_PS_Error;
                }
            }
            else if (args.EventType == EventType.SerialError || args.EventType == EventType.SerialServiceError)
            {
                if (OnReceiveSerialError != null)
                {
                    OnReceiveSerialError();
                }
            }
        }
        public void SerialPortService_OnOpenClose(object sender, OpenCloseEventArgs args)
        {
            if (OnOpenSerialEventArgs != null)
                OnOpenSerialEventArgs(this, args.IsOpen);
        }
    }
}
