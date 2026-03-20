using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.InteropServices;
namespace Hnbc.Tools.Analy
{
    /// <summary>
    /// 工具类，主要用于解析异或，16进制、Byte[]、 string 之间的转换类
    /// </summary>
    public static class ConvertUtil
    {
        public static int? index;
        /// <summary>
        /// 海川定义的协议异或，取最后两位
        /// </summary>
        /// <param name="Instruct">内容字符串：如：EF 01 02 03 04 05 06</param>
        /// <returns>返回最后的两位异或值</returns>
        public static  string CalcationCRC(string Instruct)
        {
            try
            {
                var sByte = Instruct.Split(' ');
                var nSum = 0;
                for (var j = 0; j < sByte.Length - 1; j++)
                {
                    nSum = nSum + int.Parse(sByte[j], NumberStyles.HexNumber);
                }
                nSum = nSum % 256;
                string strSrc = nSum.ToString("X");
                if (strSrc == null || strSrc.Length <= 2)
                    return strSrc;
                return strSrc.Substring(strSrc.Length - 2).PadLeft(2, '0');
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        /// <summary>
        /// 计算命令体异或值
        /// </summary>
        /// <param name="bytes">命令体</param>
        /// <returns></returns>
        public static byte CalcationByte(byte[] bytes, int StartIndex)
        {
            byte byteValue = new byte();
            int index = StartIndex;
            while (index < bytes.Length)
            {
                if (index == StartIndex)
                {
                    byteValue = (byte)(bytes[index] ^ bytes[index + 1]);
                    index = index + 2;
                }
                else
                {
                    byteValue = (byte)(bytes[index] ^ byteValue);
                    index = index + 1;
                }
            }
            return byteValue;
        }
        /// <summary>
        /// 计算校验码
        /// </summary>
        /// <param name="Instruct"></param>
        /// <returns></returns>
        /// beginPos 从这一位开校验
        public static byte CalCRC(byte[] Instruct, byte beginPos = 0)
        {
            try
            {
                byte bSum = Instruct[0];
                if (Instruct.Length > 1)
                {
                    for (int i = 1; i < Instruct.Length; i++)
                    {
                        bSum = (byte)(bSum ^ Instruct[i]);
                    }
                }
                return bSum;
            }
            catch (Exception)
            {
                return 0;
            }
        }
        //将结构体类型转换为Byte数组
        public static byte[] StructToBytes(object structObj, int size)
        {
            byte[] bytes = new byte[size];
            IntPtr structPtr = Marshal.AllocHGlobal(size);
            //将结构体拷到分配好的内存空间
            Marshal.StructureToPtr(structObj, structPtr, false);
            //从内存空间拷贝到byte 数组
            Marshal.Copy(structPtr, bytes, 0, size);
            //释放内存空间
            Marshal.FreeHGlobal(structPtr);
            return bytes;
        }
        /// <summary> 
        /// 字节数组转16进制字符串 
        /// </summary> 
        /// <param name="bytes">byte数组 </param> 
        /// <returns></returns> 
        public static string ByteToHexStr(byte[] bytes)
        {
            //string returnStr = "";
            //if (bytes != null)
            //{
            //    for (int i = 0; i < bytes.Length; i++)
            //    {
            //        returnStr += bytes[i].ToString("X2")+ " ";
            //    }
            //}
            string StringOut = "";
            foreach (byte InByte in bytes)
            {
                StringOut = StringOut + String.Format("{0:X2} ", InByte);
            }
            return StringOut;
        }
        public static string ByteToString(byte[] InBytes)
        {
            string StringOut = "";
            foreach (byte InByte in InBytes)
            {
                StringOut = StringOut + String.Format("{0:X2} ", InByte);
            }
            return StringOut;
        }   
        /// <summary>
        /// 将字节数组的高低位互换
        /// </summary>
        /// <param name="value">要转换的字节数组</param>
        /// <returns>转换之后的字节数组，其实就是value本身</returns>
        public static byte[] SwapHighLow(byte[] value)
        {
            int loopCount = value.Length / 2;
            int lastPosition = value.Length - 1;
            byte temp = 0;
            for (int i = 0; i < loopCount; i++)
            {
                temp = value[i];
                value[i] = value[lastPosition - i];
                value[lastPosition - i] = temp;
            }
            return value;
        }
        /// <summary>
        /// 将hex字符串转为Ascii
        /// </summary>
        /// <param name="hex"></param>
        /// <returns></returns>
        public static string ToAsciiByHexStr(string hex)
        {
            string result = String.Empty;
            if (!StringUtil.IsHex(hex))
            {
                return result;
            }
            char[] chars = new char[hex.Length >> 1];
            int i = 0;
            int j = 0;
            int length = hex.Length;
            for (i = 0; i < length; i += 2, j++)
            {
                chars[j] = (char)Convert.ToInt32(hex.Substring(i, 2), 16);
            }
            return new String(chars);
        }
        /// <summary>
        /// 将两个int转为ulong，不管是否是负数
        /// </summary>
        /// <param name="high">ulong的高4个字节</param>
        /// <param name="low">ulong的低4个字节</param>
        /// <returns>按照high为高四个字节，low为低四个字节生成的ulong</returns>
        public static ulong ToULongByTwoInt(int high, int low)
        {
            ulong highLong = (ulong)high;
            ulong lowLong = (ulong)low;
            ulong result = (highLong << 32) | lowLong;
            return result;
        }
        /// <summary>
        /// 枚举转字典键/值对List
        /// </summary>
        /// <typeparam name="T">一个枚举类型</typeparam>
        /// <returns>返回一个可设置或检索的字典键/值对列表(Key、Value)</returns>
        public static List<DictionaryEntry> EnumToDictionaryEntry<T>()
        {
            List<DictionaryEntry> result = new List<DictionaryEntry>();
            Type type = typeof(T);
            FieldInfo field;
            string[] enumNames = Enum.GetNames(typeof(T));
            string enumDesc = string.Empty;
            foreach (var name in enumNames)
            {
                field = type.GetField(name);
                DescriptionAttribute descriptionAttribute = field.GetCustomAttributes(typeof(DescriptionAttribute), true)[0] as DescriptionAttribute;
                if (descriptionAttribute != null)
                    enumDesc = descriptionAttribute.Description;
                else
                    enumDesc = type.ToString();
                result.Add(new DictionaryEntry(field.GetValue(name), enumDesc));
            }
            return result;
        }
        /// <summary>
        ///字符串Hex转Byte[]
        /// </summary>
        /// <param name="hexString">FF0011 或者 FF 00 的字符串</param>
        /// <returns></returns>
        public static byte[] HexToByte(string hexString)
        {
            hexString = hexString.Replace(" ", "");
            if ((hexString.Length % 2) != 0)
                hexString += " ";
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            return returnBytes;
        }
        public static byte[] str2ASCII(String str)
        {
            return Encoding.ASCII.GetBytes(str);
        }
        public static byte[] StrToGB(string str)
        {
            return System.Text.Encoding.GetEncoding("gb2312").GetBytes(str);
        }
    }
}
