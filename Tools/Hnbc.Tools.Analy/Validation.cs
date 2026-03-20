using System;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.IO;
namespace Hnbc.Tools.Analy
{
    public class InputNotNullOrEmpty : ValidationRule
    {
        public override ValidationResult Validate(object value, System.Globalization.CultureInfo cultureInfo)
        {
            if (value == null || string.IsNullOrEmpty(value.ToString()) || string.IsNullOrWhiteSpace(value.ToString()))
                return new ValidationResult(false, "必填项"); //验证失败
            return new ValidationResult(true, null); //验证OK
        }
    }
    /// <summary>
    ///验证数字
    /// </summary>
    public class NumRule : ValidationRule
    {
        public override ValidationResult Validate(object value, System.Globalization.CultureInfo cultureInfo)
        {
            if (value == null || string.IsNullOrEmpty(value.ToString()) || value.ToString().Trim().Length == 0)
                return new ValidationResult(false, "不能为空"); //验证失败
            double result;
            if (double.TryParse(value.ToString().Trim(), out result))
                return new ValidationResult(true, null); //验证OK            
            else return new ValidationResult(false, "不是有效的数字"); //验证失败
        }
    }
    /// <summary>
    /// 验证Email
    /// </summary>
    public class EmailRule : ValidationRule
    {
        public override ValidationResult Validate(object value, System.Globalization.CultureInfo cultureInfo)
        {
            string strValue = value.ToString();
            string expression = @"^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";
            if (Regex.IsMatch(strValue, expression, RegexOptions.Compiled))
                return new ValidationResult(true, null); //验证OK
            else
                return new ValidationResult(false, "请输入正确的电子邮件"); //验证失败
        }
    }
    /// <summary>
    /// 密码加密与解密
    /// </summary>
    public class PasswordEncryption
    {
        private static PasswordEncryption instance;
        public static PasswordEncryption Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new PasswordEncryption();
                }
                return PasswordEncryption.instance;
            }
        }
        private const string key = "szhcwljm";//秘钥
        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="data">加密的文字</param>
        /// <returns></returns>
        public string Encode(string data)
        {
            try
            {
                byte[] byKey = System.Text.ASCIIEncoding.ASCII.GetBytes(key);
                byte[] byIV = System.Text.ASCIIEncoding.ASCII.GetBytes(key);
                DESCryptoServiceProvider cryptoProvider = new DESCryptoServiceProvider();
                int i = cryptoProvider.KeySize;
                MemoryStream ms = new MemoryStream();
                CryptoStream cst = new CryptoStream(ms, cryptoProvider.CreateEncryptor(byKey, byIV), CryptoStreamMode.Write);
                StreamWriter sw = new StreamWriter(cst);
                sw.Write(data);
                sw.Flush();
                cst.FlushFinalBlock();
                sw.Flush();
                return Convert.ToBase64String(ms.GetBuffer(), 0, (int)ms.Length);
            }
            catch (Exception x)
            {
                return x.Message;
            }
        }
        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="data">解密的信息</param>
        /// <returns></returns>
        public string Decode(string data)
        {
            try
            {
                byte[] byKey = System.Text.ASCIIEncoding.ASCII.GetBytes(key);
                byte[] byIV = System.Text.ASCIIEncoding.ASCII.GetBytes(key);
                byte[] byEnc;
                byEnc = Convert.FromBase64String(data); //把需要解密的字符串转为8位无符号数组
                DESCryptoServiceProvider cryptoProvider = new DESCryptoServiceProvider();
                MemoryStream ms = new MemoryStream(byEnc);
                CryptoStream cst = new CryptoStream(ms, cryptoProvider.CreateDecryptor(byKey, byIV), CryptoStreamMode.Read);
                StreamReader sr = new StreamReader(cst);
                return sr.ReadToEnd();
            }
            catch (Exception x)
            {
                return x.Message;
            }
        }
    }
    public static class DataTransfer
    {
        /// <summary>
        /// mysql时间值转换为系统时间值，mysql时间默认值"0000/0/0 0:00:00"或DBNULL时返回DateTime.MinValue
        /// </summary>
        /// <param name="objMySqlDateTime"></param>
        /// <returns></returns>
        public static DateTime MySqlDateToDateTime(object objMySqlDateTime)
        {
            DateTime dtValue = DateTime.MinValue;
            if (objMySqlDateTime != DBNull.Value)
            {
                if (!objMySqlDateTime.ToString().Equals("0000/0/0 0:00:00"))
                {
                    dtValue = Convert.ToDateTime(objMySqlDateTime.ToString());
                }
            }
            return dtValue;
        }
    }
}
