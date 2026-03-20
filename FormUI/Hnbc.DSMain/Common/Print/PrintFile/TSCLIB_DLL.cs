using System.Runtime.InteropServices;
namespace Hnbc.DSMain.Common
{
    /// <summary>
    /// 佳博打印机SDK
    /// </summary>
    public class TSCLIB_DLL
    {
        /// <summary>
        /// 获取版本号
        /// </summary>
        /// <returns></returns>
        [DllImport("TSCLIB.dll", EntryPoint = "about")]
        public static extern int about();
        /// <summary>
        /// 打开端口，打开打印机器
        /// </summary>
        /// <param name="printername"></param>
        /// <returns></returns>
        [DllImport("TSCLIB.dll", EntryPoint = "openport")]
        public static extern int openport(string printername);
        /// <summary>
        /// 打印条码
        /// </summary>
        [DllImport("TSCLIB.dll", EntryPoint = "barcode")]
        public static extern int barcode(string x, string y, string type,
                    string height, string readable, string rotation,
                    string narrow, string wide, string code);
        /// <summary>
        /// 清除信息
        /// </summary>
        /// <returns></returns>
        [DllImport("TSCLIB.dll", EntryPoint = "clearbuffer")]
        public static extern int clearbuffer();
        /// <summary>
        /// 关闭
        /// </summary>
        /// <returns></returns>
        [DllImport("TSCLIB.dll", EntryPoint = "closeport")]
        public static extern int closeport();
        [DllImport("TSCLIB.dll", EntryPoint = "downloadpcx")]
        public static extern int downloadpcx(string filename, string image_name);
        [DllImport("TSCLIB.dll", EntryPoint = "formfeed")]
        public static extern int formfeed();
        [DllImport("TSCLIB.dll", EntryPoint = "nobackfeed")]
        public static extern int nobackfeed();
        [DllImport("TSCLIB.dll", EntryPoint = "printerfont")]
        public static extern int printerfont(string x, string y, string fonttype,
                        string rotation, string xmul, string ymul,
                        string text);
        /// <summary>
        /// 打印标签
        /// </summary>
        [DllImport("TSCLIB.dll", EntryPoint = "printlabel")]
        public static extern int printlabel(string set, string copy);
        [DllImport("TSCLIB.dll", EntryPoint = "sendcommand")]
        public static extern int sendcommand(string printercommand);
        /// <summary>
        /// 设置
        /// </summary>
        [DllImport("TSCLIB.dll", EntryPoint = "setup")]
        public static extern int setup(string width, string height,
                  string speed, string density,
                  string sensor, string vertical,
                  string offset);
        [DllImport("TSCLIB.dll", EntryPoint = "windowsfont")]
        public static extern int windowsfont(int x, int y, int fontheight,
                        int rotation, int fontstyle, int fontunderline,
                        string szFaceName, string content);
    }
}
