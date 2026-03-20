using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hnbc.DSMain.Views.OCRVision
{
    public class OCRDetect
    {

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetProcAddress(IntPtr hwnd, string lpname);

        [DllImport("kernel32.dll")]
        public static extern IntPtr LoadLibraryA(string name);

        [DllImport("kernel32.dll")]
        public static extern long GetModuleHandleA(string name);

        [DllImport("kernel32.dll")]
        public static extern bool FreeLibrary(IntPtr hModule);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void ReleaseModel();

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int PaddleOcrMatch(string pModelPath, byte[] pSource, int stride, int width, int height, string text1, string text2, ref bool match);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int PaddleOcrMatch2(string pModelPath, byte[] pSource, int stride, int width, int height, string text1, string text2, out int match, double scale);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int PaddleOcrMatchRegion(string pModelPath, byte[] pSource, int stride, int src_width, int src_height, int x, int y, int width, int height, string text1, string text2, out int match, double scale);


        IntPtr textmatch_dll;
        PaddleOcrMatch m_PaddleOcrMatch;
        ReleaseModel m_ReleaseModel;
        PaddleOcrMatch2 m_PaddleOcrMatch2;
        PaddleOcrMatchRegion m_PaddleOcrMatchRegion;

        private DateTime _runTime = DateTime.Now;
        public string TargetText1 { get; set; } = string.Empty;
        public string TargetText2 { get; set; } = string.Empty;

        public Bitmap Image { get; set; }
        public OCRDetect()
        {
            InitModule();
        }

        /// <summary>
        /// 初始化模块
        /// </summary>
        /// <exception cref="Exception"></exception>
        public void InitModule()
        {

            textmatch_dll = LoadLibraryA("TextMatch.dll");
            if (textmatch_dll == IntPtr.Zero)
            {
                return;
            }
            IntPtr m_ReleaseModeladdr = GetProcAddress(textmatch_dll, "ReleaseModel");
            if (m_ReleaseModeladdr == IntPtr.Zero)
            {
                MessageBox.Show("Cannot find function from \r\n");
                throw new Exception();
            }
            m_ReleaseModel = (ReleaseModel)Marshal.GetDelegateForFunctionPointer(m_ReleaseModeladdr, typeof(ReleaseModel));


            //IntPtr m_PaddleOcrMatchaddr = GetProcAddress(textmatch_dll, "PaddleOcrMatchRegion");
            //if (m_PaddleOcrMatchaddr == IntPtr.Zero)
            //{
            //    MessageBox.Show("Cannot find function from \r\n");
            //    throw new Exception();
            //}
            IntPtr m_PaddleOcrMatchaddr1 = GetProcAddress(textmatch_dll, "PaddleOcrMatch");
            if (m_PaddleOcrMatchaddr1 == IntPtr.Zero)
            {
                MessageBox.Show("Cannot find function from \r\n");
                throw new Exception();
            }
            //m_PaddleOcrMatch = (PaddleOcrMatch)Marshal.GetDelegateForFunctionPointer(m_PaddleOcrMatchaddr, typeof(PaddleOcrMatch));



            m_PaddleOcrMatch2 = (PaddleOcrMatch2)Marshal.GetDelegateForFunctionPointer(m_PaddleOcrMatchaddr1, typeof(PaddleOcrMatch2));
            //m_PaddleOcrMatchRegion = (PaddleOcrMatchRegion)Marshal.GetDelegateForFunctionPointer(m_PaddleOcrMatchaddr, typeof(PaddleOcrMatchRegion));

            
        }

        public byte[] GetBitmapData(string imagePath, out int stride, out int width, out int height)
        {
            using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (Image img = System.Drawing.Image.FromStream(fs))
            using (Bitmap bitmap = new Bitmap(img))
            using (Bitmap clone = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format24bppRgb))
            {
                using (Graphics g = Graphics.FromImage(clone))
                {
                    g.DrawImage(bitmap, 0, 0, bitmap.Width, bitmap.Height);
                }

                Rectangle rect = new Rectangle(0, 0, clone.Width, clone.Height);
                BitmapData bmpData = clone.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                width = bitmap.Width;
                height = bitmap.Height;
                stride = bmpData.Stride;
                int bytesCount = stride * clone.Height;
                byte[] data = new byte[bytesCount];

                Marshal.Copy(bmpData.Scan0, data, 0, bytesCount);
                clone.UnlockBits(bmpData);

                // 🔥 立即释放内存，防止死锁
                GC.Collect();
                GC.WaitForPendingFinalizers();

                return data;
            }
        }

        private byte[] GetBitmapData(Bitmap bitmap, ref int stride)
        {
            // 锁定图像数据
            Rectangle rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            BitmapData bmpData = bitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            // 获取图像的字节数组
            stride = bmpData.Stride;
            int bytesCount = bmpData.Stride * bitmap.Height;
            byte[] data = new byte[bytesCount];
            IntPtr ptr = bmpData.Scan0;
            Marshal.Copy(ptr, data, 0, bytesCount);

            // 解锁图像数据
            bitmap.UnlockBits(bmpData);

            return data;
        }
        public bool OnRun()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string path = "model";
            string modelPath = Path.Combine(basePath, path);
            try
            {
                TargetText2 = "1";
                double s = 1;
                int stride = 0;
                byte[] imageBytes = GetBitmapData(Image, ref stride);
                int width = Image.Width;
                int height = Image.Height;
                //int width = 0;
                //int height = 0;
                //byte[] imageBytes = GetBitmapData(@"D:\ssyj\安医贴标机\FormUI\Hnbc.DSMain\bin\Debug\Image\NG\2025-04-28\H13023202.JPG", out stride, out width, out height);
                // 结果变量
                int matchResult = 0;
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                // 调用 C++ DLL 函数
                //int result = m_PaddleOcrMatch(modelPath, imageBytes, stride, width, height, TargetText1, TargetText2, ref matchResult);
               
                //int result = m_PaddleOcrMatch2(@"D:\ssyj\安医贴标机\FormUI\Hnbc.DSMain\bin\Debug\model", imageBytes, stride, width, height, "H13023202", TargetText2, out matchResult, s);
                int result = m_PaddleOcrMatch2("D:\\TextMatch\\model", imageBytes, stride, width, height, "H13023202", TargetText2, out matchResult, s);

                stopwatch.Stop();
                Console.WriteLine($"识别时间{stopwatch.ElapsedMilliseconds}");
                // 输出匹配结果
                //m_ReleaseModel();
                return matchResult!=1?false:true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }

        }
        public void Close()
        {
            m_ReleaseModel();
            FreeLibrary(textmatch_dll);
        }
    }
}
