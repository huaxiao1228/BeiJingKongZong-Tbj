using System;
using System.IO;
using System.Text;
using System.Xml.Serialization;
namespace Hnbc.Tools.Logs
{
    /// <summary>
    /// Xml序列化与反序列化
    /// </summary>
    public class Util
    {
        #region 反序列化
        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="xml">XML字符串</param>
        /// <returns></returns>
        public static object Deserialize(Type type, string xml)
        {
            try
            {
                using (StringReader sr = new StringReader(xml))
                {
                    XmlSerializer xmldes = new XmlSerializer(type);
                    return xmldes.Deserialize(sr);
                }
            }
            catch (Exception e)
            {
                return null;
            }
        }
        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="type"></param>
        /// <param name="xml"></param>
        /// <returns></returns>
        public static object Deserialize(Type type, Stream stream)
        {
            XmlSerializer xmldes = new XmlSerializer(type);
            return xmldes.Deserialize(stream);
        }
        #endregion
        #region 序列化
        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="obj">对象</param>
        /// <returns></returns>
        public static string Serializer(Type type, object obj)
        {
            MemoryStream Stream = new MemoryStream();
            XmlSerializer xml = new XmlSerializer(type);
            try
            {
                //序列化对象
                xml.Serialize(Stream, obj);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            Stream.Position = 0;
            StreamReader sr = new StreamReader(Stream);
            string str = sr.ReadToEnd();
            sr.Dispose();
            Stream.Dispose();
            return str;
        }
        #endregion
        #region<<中文拼音首字母生成>>
        /// <summary>
        /// 将汉字转换为拼音首字母
        /// </summary>
        /// <param name="cnString"></param>
        /// <returns></returns>
        public static string CovertChToPy(string cnString)
        {
            string pyfisrt = string.Empty;
            if (!string.IsNullOrEmpty(cnString))
            {
                for (int l = 0; l < cnString.Length; l++)
                {
                    byte[] arrCN = Encoding.Default.GetBytes(cnString[l].ToString());
                    if (arrCN.Length > 1)
                    {
                        int area = (short)arrCN[0];
                        int pos = (short)arrCN[1];
                        int code = (area << 8) + pos;
                        int[] areacode = { 45217, 45253, 45761, 46318, 46826, 47010, 47297, 47614, 48119, 48119, 49062, 49324, 49896, 50371, 50614, 50622, 50906, 51387, 51446, 52218, 52698, 52698, 52698, 52980, 53689, 54481 };
                        for (int i = 0; i < 26; i++)
                        {
                            int max = 55290;
                            if (i != 25) max = areacode[i + 1];
                            if (areacode[i] <= code && code < max)
                            {
                                pyfisrt = pyfisrt + Encoding.Default.GetString(new byte[] { (byte)(65 + i) });
                            }
                        }
                    }
                }
            }
            return pyfisrt;
        }
        #endregion
        public static string ReturnExceptInfo(Exception e)
        {
            if (e.InnerException != null)
            {
                try
                {
                    //InnerException 获取对象实例（ef实体错误的时候非常好使）  
                    string efError = e.InnerException.ToString();
                    string message = e.Source + e.Message + e.StackTrace;
                    //获取调用堆栈上的直接框架的字符串表示形式  StackTrace  
                    //获取处错误文件的地址  
                    string location = e.StackTrace.Substring(e.StackTrace.IndexOf("位置") + 2, e.StackTrace.IndexOf("行号") - e.StackTrace.IndexOf("位置") - 2);
                    //获取处错误文件的行数  
                    string row = e.StackTrace.Substring(e.StackTrace.IndexOf("行号") + 2, e.StackTrace.Length - e.StackTrace.IndexOf("行号") - 2);
                    string msg = string.Format("错误发生在文件{0}第{1}行\r\n详细错误为:{2} :message是：\r\n【{3}】", location, row, efError, message);
                    return msg;
                }
                catch (Exception ex)
                {
                    return e.Source + e.Message + e.StackTrace;
                }
            }
            else
            {
                return e.Source + e.Message + e.StackTrace;
            }
        }
        //获取方法的名称
        public static string GetFunctionName()
        {
            return new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name;
        }
        public static int TryInt(object ob)
        {
            int num = 0;
            try
            {
                num = Convert.ToInt32(ob);
            }
            catch
            {
                num = 0;
            }
            return num;
        }
        public static double TryDouble(object ob)
        {
            double num = 0.0;
            try
            {
                num = Convert.ToDouble(ob);
            }
            catch
            {
                num = 0.0;
            }
            return num;
        }
        public static bool TryBool(object ob)
        {
            bool boolReturn = true;
            try
            {
                boolReturn = Convert.ToBoolean(ob);
            }
            catch
            {
                boolReturn = false;
            }
            return boolReturn;
        }
    }
}
