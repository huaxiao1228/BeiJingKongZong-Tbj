using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Hnbc.Tools.Serial;

namespace Hnbc.Tools.Cols
{
    class Program
    {
        static void Main(string[] args)
        {

            SerialPortService SerialPortService = new SerialPortService();
            SerialPortService.Agreement = new Agreement(17, 0x90); //如果此参数为null,则 数据为原始数据
            SerialPortService.BaudRate = 9600;
            SerialPortService.PortName = "COM1";
            SerialPortService.DtrEnable = true;
            SerialPortService.OnOpenClose += new SerialOpenClosedEvent(SerialPortService_OnOpenClose);
            SerialPortService.OnSerialRevice += new SerialReviceEventArgsEvent(SerialPortService_OnSerialRevice);
            SerialPortService.Start();
            //关闭服务
            //SerialPortService.Stop();
        }

        static void SerialPortService_OnSerialRevice(object sender, ReviceEventArgs args)
        {
            //1、串口收到数据
            if (args.EventType == EventType.SerialRevice)
            {
                //二进制协议已经解析
                byte[] byterevice = args.ReviceBytes;
                //Hex 16进制 字符串
                string byteHexStr = args.ReviceString;
            }
            //2、串口事件抛出异常
            if (args.EventType == EventType.SerialError)
            {

            }
            //3、串口中代码异常错误
            if (args.EventType == EventType.SerialServiceError)
            {

            }
        }

        static void SerialPortService_OnOpenClose(object sender, OpenCloseEventArgs args)
        {
            if (args.IsOpen)
            {
                //串口已经打开
            }
        }
      
    }

  
}
