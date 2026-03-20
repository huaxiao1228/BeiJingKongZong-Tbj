using Hnbc.Models;
using System;
namespace Hnbc.Protocol.SerialCode.DS
{
    public static class FactoryCommand
    {
        /// <summary>
        /// 启动传送带
        /// </summary>
        /// <returns></returns>
        public static byte[] StartCmd()
        {
            byte[] buff = new byte[8];
            buff[0] = 01;
            buff[1] = 00;
            buff[2] = 00;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 停止传送带
        /// </summary>
        /// <returns></returns>
        public static byte[] StopCmd()
        {
            byte[] buff = new byte[8];
            buff[0] = 00;
            buff[1] = 00;
            buff[2] = 00;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 设备上下移动停止指令
        /// </summary>
        /// <returns></returns>
        public static byte[] MachineStop()
        {
            byte[] buff = new byte[8];
            buff[0] = 0x88;
            buff[1] = 0x88;
            buff[2] = 0x00;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 保存第一个位置
        /// </summary>
        /// <returns></returns>
        public static byte[] MachineSaveFrist()
        {
            byte[] buff = new byte[8];
            buff[0] = 0x88;
            buff[1] = 0x88;
            buff[2] = 0x08;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 保存第二个位置
        /// </summary>
        /// <returns></returns>
        public static byte[] MachineSaveSecond()
        {
            byte[] buff = new byte[8];
            buff[0] = 0x88;
            buff[1] = 0x88;
            buff[2] = 0x09;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 保存第三个位置
        /// </summary>
        /// <returns></returns>
        public static byte[] MachineSaveThree()
        {
            byte[] buff = new byte[8];
            buff[0] = 0x88;
            buff[1] = 0x88;
            buff[2] = 0x0A;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 移动至第一个位置
        /// </summary>
        /// <returns></returns>
        public static byte[] MachineInputFrist()
        {
            byte[] buff = new byte[8];
            buff[0] = 0x88;
            buff[1] = 0x88;
            buff[2] = 0x0B;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 移动至第二个位置
        /// </summary>
        /// <returns></returns>
        public static byte[] MachineInputSecond()
        {
            byte[] buff = new byte[8];
            buff[0] = 0x88;
            buff[1] = 0x88;
            buff[2] = 0x0C;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 移动至第三个位置
        /// </summary>
        /// <returns></returns>
        public static byte[] MachineInputThree()
        {
            byte[] buff = new byte[8];
            buff[0] = 0x88;
            buff[1] = 0x88;
            buff[2] = 0x0D;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 设备下移
        /// </summary>
        /// <returns></returns>
        public static byte[] MachineDown()
        {
            byte[] buff = new byte[8];
            buff[0] = 0x88;
            buff[1] = 0x88;
            buff[2] = 0x06;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 设备上移
        /// </summary>
        /// <returns></returns>
        public static byte[] MachineUp()
        {
            byte[] buff = new byte[8];
            buff[0] = 0x88;
            buff[1] = 0x88;
            buff[2] = 0x05;
            buff[3] = 00;
            buff[4] = 00;
            buff[5] = 00;
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 规格参数指令
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static byte[] SpecCmd(DsDevmatchSetting model)
        {
            byte[] buff = new byte[8];
            buff[0] = 02;
            buff[1] = 00;
            //感应延时
            string sWidthCharStrs = model.ResponseDelayed;
            if (Convert.ToInt32(sWidthCharStrs) > 255)
            {
                buff[2] = Convert.ToByte(sWidthCharStrs.Remove(0, sWidthCharStrs.Length - 2), 16);
                buff[3] = Convert.ToByte(sWidthCharStrs.Remove(1, sWidthCharStrs.Length - 1), 16);
            }
            else
            {
                buff[2] = Convert.ToByte(model.ResponseDelayed);
                buff[3] = 00;
            }
            //贴标延时
            //下位机协议修改，因此传输的贴标延时，都是在目前基础上乘以10
           // string heigthCharStrs = (Util.TryDouble(model.StickLabelDelayed)*10).ToString();//下位机升级版本可用，用于提高贴标延时精度
            string heigthCharStrs = model.StickLabelDelayed;
            if (Convert.ToInt32(heigthCharStrs) > 255)
            {
                //这种处理方式需要研究下
                buff[4] = Convert.ToByte(heigthCharStrs.Remove(0, heigthCharStrs.Length - 2), 16);
                buff[5] = Convert.ToByte(heigthCharStrs.Remove(1, heigthCharStrs.Length - 1), 16);
            }
            else
            {
                buff[4] = Convert.ToByte(heigthCharStrs);
                buff[5] = 00;
            }
            //贴标高度
            string sHighCharStrs = model.StickLabelHeight;
            if (Convert.ToInt32(sHighCharStrs) > 255)
            {
                buff[6] = Convert.ToByte(sHighCharStrs.Remove(0, sHighCharStrs.Length - 2), 16);
                buff[7] = Convert.ToByte(sHighCharStrs.Remove(1, sHighCharStrs.Length - 1), 16);
            }
            else
            {
                buff[6] = Convert.ToByte(model.StickLabelHeight);
                buff[7] = 00;
            }
            return buff;
        }
        /// <summary>
        /// 宽度设置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static byte[] SpecWidthCmd(DsDevmatchSetting model)
        {
            byte[] buff = new byte[8];
            buff[0] = 03;
            buff[1] = 00;
            //左边距
            string sLeftMachine = model.PrintingLeft;
            if (sLeftMachine.Length > 3)
            {
                buff[2] = Convert.ToByte(sLeftMachine.Remove(0, sLeftMachine.Length - 2), 16);
                buff[3] = Convert.ToByte(sLeftMachine.Remove(1, sLeftMachine.Length - 1), 16);
            }
            else
            {
                buff[2] = Convert.ToByte(sLeftMachine);
                buff[3] = 00;
            }
            //右边距
            string sRightMachine = model.PrintingRight;
            if (sRightMachine.Length > 3)
            {
                buff[4] = Convert.ToByte(sRightMachine.Remove(0, sRightMachine.Length - 2), 16);
                buff[5] = Convert.ToByte(sRightMachine.Remove(1, sRightMachine.Length - 1), 16);
            }
            else
            {
                var value = Convert.ToInt16(model.PrintingRight);
                if (value < 0)
                {
                    var printRight = BitConverter.GetBytes(value);
                    buff[4] = printRight[0];
                    buff[5] = printRight[1];
                }
                else
                {
                    buff[4] = Convert.ToByte(sRightMachine);
                    buff[5] = 00;
                }
            }
            //高度
            char[] highCharStrs = model.StickLabelHeight.PadLeft(2, '0').ToCharArray();
            buff[6] = 00;
            buff[7] = 00;
            return buff;
        }
        /// <summary>
        /// 左松
        /// </summary>
        /// <returns></returns>
        public static byte[] LeftLoose()
        {
            byte[] contentByte = new byte[8];
            contentByte[0] = 0x88;
            contentByte[1] = 0x88;
            contentByte[2] = 0x01;
            contentByte[3] = 00;
            contentByte[4] = 00;
            contentByte[5] = 00;
            contentByte[6] = 00;
            contentByte[7] = 00;
            return contentByte;
        }
        /// <summary>
        /// 左紧
        /// </summary>
        /// <returns></returns>
        public static byte[] LeftTight()
        {
            byte[] contentByte = new byte[8];
            contentByte[0] = 0x88;
            contentByte[1] = 0x88;
            contentByte[2] = 0x02;
            contentByte[3] = 00;
            contentByte[4] = 00;
            contentByte[5] = 00;
            contentByte[6] = 00;
            contentByte[7] = 00;
            return contentByte;
        }
        /// <summary>
        /// 右松
        /// </summary>
        /// <returns></returns>
        public static byte[] RightLoose()
        {
            byte[] contentByte = new byte[8];
            contentByte[0] = 0x88;
            contentByte[1] = 0x88;
            contentByte[2] = 0x03;
            contentByte[3] = 00;
            contentByte[4] = 00;
            contentByte[5] = 00;
            contentByte[6] = 00;
            contentByte[7] = 00;
            return contentByte;
        }
        /// <summary>
        /// 右紧
        /// </summary>
        /// <returns></returns>
        public static byte[] RightTight()
        {
            byte[] contentByte = new byte[8];
            contentByte[0] = 0x88;
            contentByte[1] = 0x88;
            contentByte[2] = 0x04;
            contentByte[3] = 00;
            contentByte[4] = 00;
            contentByte[5] = 00;
            contentByte[6] = 00;
            contentByte[7] = 00;
            return contentByte;
        }
    }
}
