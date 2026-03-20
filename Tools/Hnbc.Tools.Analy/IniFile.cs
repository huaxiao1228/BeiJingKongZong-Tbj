using System;
using System.Text;
using System.Reflection;
using System.IO;
using System.Runtime.InteropServices;
namespace Hnbc.Tools.Analy
{
    public sealed class IniFile
    {
        private string m_fileFullPath = String.Empty;
        public IniFile(string iniFilePath)
        {
            this.m_fileFullPath = iniFilePath;
        }
        public void Write(string iniSection, string iniKey, string iniValue)
        {
            WritePrivateProfileString(iniSection, iniKey, iniValue, this.m_fileFullPath);
        }
        public string Read(string iniSection, string iniKey)
        {
            StringBuilder resultValue = new StringBuilder(255);
            GetPrivateProfileString(iniSection, iniKey, "", resultValue, 255, this.m_fileFullPath);
            return resultValue.ToString();
        }
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, System.Text.StringBuilder retVal, int size, string filePath);
        [DllImport("kernel32")]
        private static extern bool WritePrivateProfileString(string section, string key, string val, string filePath);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, byte[] retVal, int size, string filePath);
        //写String
        public void WriteString(string Section, string Ident, string Value)
        {
            if (!WritePrivateProfileString(Section, Ident, Value, this.m_fileFullPath))
            {
                throw (new ApplicationException("写Ini文件出错"));
            }
        }
        //读取String
        public string ReadString(string Section, string Ident, string Default)
        {
            Byte[] Buffer = new Byte[65535];
            int bufLen = GetPrivateProfileString(Section, Ident, Default, Buffer, Buffer.GetUpperBound(0), this.m_fileFullPath);
            //必须设定0（系统默认的代码页）的编码方式，否则无法支持中文 
            string s = Encoding.GetEncoding(0).GetString(Buffer);
            s = s.Substring(0, bufLen);
            return s.Trim();
        }
        //读整数 
        public int ReadInteger(string Section, string Ident, int Default)
        {
            string intStr = ReadString(Section, Ident, Convert.ToString(Default));
            try
            {
                return Convert.ToInt32(intStr);
            }
            catch (Exception ex)
            {
                return Default;
            }
        }
        //写整数 
        public void WriteInteger(string Section, string Ident, int Value)
        {
            WriteString(Section, Ident, Value.ToString());
        }
        //读布尔 
        public bool ReadBool(string Section, string Ident, bool Default)
        {
            try
            {
                return Convert.ToBoolean(ReadString(Section, Ident, Convert.ToString(Default)));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Default;
            }
        }
        //写Bool 
        public void WriteBool(string Section, string Ident, bool Value)
        {
            WriteString(Section, Ident, Convert.ToString(Value));
        }
    }
    /// <summary>
    /// 全局变量
    /// </summary>
    public class SysGlobal
    {
        private static SysGlobal mInstance;
        private string mIniPath;
        public string IniPath
        {
            get
            {
                if (mIniPath == null)
                {
                    string assemblyFilePath = Assembly.GetExecutingAssembly().Location;
                    string assemblyDirPath = Path.GetDirectoryName(assemblyFilePath);
                    mIniPath = assemblyDirPath + "\\SysConfig.ini";
                }
                return mIniPath;
            }
            set { mIniPath = value; }
        }
        private IniFile mIni;
        public IniFile Ini
        {
            get
            {
                if (mIni == null)
                {
                    mIni = new IniFile(IniPath);
                }
                return mIni;
            }
            set { mIni = value; }
        }
        public static SysGlobal Instance
        {
            get
            {
                if (mInstance == null)
                {
                    mInstance = new SysGlobal();
                    mInstance.Init();
                }
                return mInstance;
            }
        }
        public void Init()
        {
        }
    }
}
