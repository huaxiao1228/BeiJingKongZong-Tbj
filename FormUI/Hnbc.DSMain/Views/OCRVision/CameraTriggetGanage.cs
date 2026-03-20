using Hnbc.DSMain.Common;
using Hnbc.Tools.Logs;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Threading;
using OpenCvSharp;
using PaddleOCR_GPU_4060.OCR;
using System.Security.Cryptography;
using System.Windows.Ink;
using System.Threading.Tasks;
using YamlDotNet.Serialization;
using System.Windows;

namespace Hnbc.DSMain.Views.OCRVision
{
    public class CameraTriggetGanage
    {
        public event EventHandler<string> ImageUpdateEvent;
        private string getImageTime;
        private string runTime;
        private DateTime _runTime = DateTime.Now;
        private SerialPort _serialPort;

        private Thread _discriminateThread;
        HKCameraSDK camera;
        OCRDetect oCRDetect;
        public string GetImageTime { get; set; }

        public string GetRunTime { get; set; }

        public float Exposure { get; set; }
        public float Gain { get; set; }

        #region  单例
        private static CameraTriggetGanage instance;
        // 单例
        public static CameraTriggetGanage Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new CameraTriggetGanage();
                }
                return instance;
            }
            set { instance = value; }
        }
        #endregion

        private CameraTriggetGanage()
        {
            camera = new HKCameraSDK();
            //oCRDetect = new OCRDetect();
            Connect();
           // InitModule();
            //_discriminateThread = new Thread(OnRun);
            //_discriminateThread.IsBackground = true;
            //_discriminateThread.Name = "OCRThread";
            //_discriminateThread.Start();
            //ServerLog.Instance.MainLog.Info($"线程{_discriminateThread.Name}已启动");
            Gain = ConfigUtil.Instance.GainValue;
            Exposure = ConfigUtil.Instance.ExposureTime;

            Task.Run(() => InitModule());
        }
        /// <summary>
        /// 运行字符识别,运行前需要先采图
        /// </summary>
        /// <param name="targetText1"></param>
        /// <param name="targetText2"></param>
        /// <param name="rotateAngle">旋转角度</param>
        /// <param name="brightnessValue">亮度值</param>
        /// <returns></returns>
        public bool RunOCRDetect(string targetText1, string targetText2, int rotateAngle, int brightnessValue, double zoomValue, int cutLeft, int cutRight, int cutUp, int cutDown, string auxiliaryJudgment, int digit,Bitmap image = null)
        {
             Image = image;
            int stride = 0;
            byte[] imageBytes = GetBitmapData(Image, ref stride);
            //int width = Image.Width;
            //int height = Image.Height;
            //result = m_PaddleOcrMatch2(modelPath, imageBytes, stride, width, height, TargetText1, TargetText2, out matchResult, s);

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            //Mat src = Cv2.ImRead(imagePath);
            //src2 = src.Clone();
            int  matchResult = oCR.VerifyCodeByByte(imageBytes, targetText1.Trim(), rotateAngle, brightnessValue, zoomValue, cutLeft, cutRight, cutUp, cutDown,auxiliaryJudgment,digit) ? 1 : 0;
            stopwatch.Stop();
            runTime = stopwatch.ElapsedMilliseconds.ToString();
          
            IsDone = true;
            ImageUpdateEvent?.Invoke(Image, $"{getImageTime},{runTime},{matchResult},{TargetText1},");
            Image.Dispose();


            ServerLog.Instance.MainLog.Info($"识别完成，识别结果{matchResult}");
            return matchResult == 1 ? true : false;
            //bool res = false;
            ////if (image == null)
            ////{
            ////    Image = ReadImage();
            ////}
            ////else
            ////{
            ////    Image = image;
            ////}
            //Image = image;
            //TargetText1 = targetText1;
            //TargetText2 = targetText2;

            ////还需要加一个计时器,时间结束后退出循环
            //TimeoutChecker tc = new TimeoutChecker(1);
            //while (true)
            //{
            //    //if (tc.IsTimeout)
            //    //{
            //    //    break;
            //    //}
            //   // ServerLog.Instance.MainLog.Info($"IsDone：{IsDone.ToString()}");
            //    if (IsDone)
            //    {
            //        ServerLog.Instance.MainLog.Info($"获取结果：{MatchResult}");
            //        res = MatchResult == 1 ? true : false;
            //        break;
            //    }
            //    Thread.Sleep(10);
            //}
            //return res;
        }

        public Bitmap ReadImage()
        {
            camera.SetCameraParam(Gain, Exposure);
            //OpenLight();
            //System.Threading.Thread.Sleep(50);
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            var image = camera.GetImage();
            if (image == null)
                return null;
            stopwatch.Stop();
            getImageTime = stopwatch.ElapsedMilliseconds.ToString();
            CloesLight();
           
            ServerLog.Instance.MainLog.Info($"相机取图耗时{stopwatch.ElapsedMilliseconds}");
            return image;
        }

        public Bitmap ReadImage(double speed, int tirggerDistance)
        {
            camera.SetCameraParam(Gain, Exposure);
            OpenLight();
            //var p = tirggerDistance / (49/1000);


            System.Threading.Thread.Sleep(tirggerDistance);
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            var image = camera.GetImage();
            if (image == null)
                return null;
            stopwatch.Stop();
            getImageTime = stopwatch.ElapsedMilliseconds.ToString();
            CloesLight();

            return image;
        }
        public void StopGrab()
        {
            try
            {
                if(null != _discriminateThread)
                    _discriminateThread.Abort();
                oCR.Dispose();
                camera.StopGrab();
                _serialPort.Close();
            }
            catch { }
            //oCRDetect.Close();
           // Close();
        }

        public void OpenCamera()
        {
            if (!camera.OpenMachine())
            {
                System.Windows.MessageBox.Show("打开相机失败!");
                return;
            }
            camera.SetCameraParam(0, 100);
            isUnit = true;
        }

        public bool Connect()
        {
            _serialPort = new SerialPort();
            _serialPort.PortName = "COM1";
            _serialPort.BaudRate = 19200;
            _serialPort.DataBits = 8;
            //_serialPort.StopBits = StopBits.None;
            _serialPort.Parity = Parity.None;
            _serialPort.Handshake = Handshake.None;
            _serialPort.ReadTimeout = 500;

            try
            {
                _serialPort.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            //_serialPort.Open();
            return true;
        }

        public void OpenLight()
        {
            string command = "SA0100#\r\n";
            string command2 = "SB0100#\r\n";
            string command3 = "SC0100#\r\n";
            string command4 = "SD0100#\r\n";
            if (!_serialPort.IsOpen)
            {
                return;
            }
            _serialPort.Write(command);
            _serialPort.Write(command2);
            _serialPort.Write(command3);
            _serialPort.Write(command4);

        }
        private void CloesLight()
        {
            string command = "SA0000#\r\n";
            string command2 = "SB0000#\r\n";
            string command3 = "SC0000#\r\n";
            string command4 = "SD0000#\r\n";
            if (!_serialPort.IsOpen)
            {
                return;
            }
            _serialPort.Write(command);
            _serialPort.Write(command2);
            _serialPort.Write(command3);
            _serialPort.Write(command4);

        }


        //[DllImport("kernel32.dll")]
        //public static extern IntPtr GetProcAddress(IntPtr hwnd, string lpname);

        //[DllImport("kernel32.dll")]
        //public static extern IntPtr LoadLibraryA(string name);

        //[DllImport("kernel32.dll")]
        //public static extern long GetModuleHandleA(string name);

        //[DllImport("kernel32.dll")]
        //public static extern bool FreeLibrary(IntPtr hModule);

        //[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        //private delegate void ReleaseModel();

        //[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        //private delegate int PaddleOcrMatch(string pModelPath, byte[] pSource, int stride, int width, int height, string text1, string text2, ref bool match);
        //[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        //private delegate int PaddleOcrMatch2(string pModelPath, byte[] pSource, int stride, int width, int height, string text1, string text2, out int match, double scale);

        //[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        //private delegate int PaddleOcrMatchRegion(string pModelPath, byte[] pSource, int stride, int src_width, int src_height, int x, int y, int width, int height, string text1, string text2, out int match, double scale);


        //IntPtr textmatch_dll;
        //PaddleOcrMatch m_PaddleOcrMatch;
        //ReleaseModel m_ReleaseModel;
        //PaddleOcrMatch2 m_PaddleOcrMatch2;
        //PaddleOcrMatchRegion m_PaddleOcrMatchRegion;


        public string TargetText1 { get; set; } = string.Empty;
        public string TargetText2 { get; set; } = string.Empty;
        PaddleOCRService oCR;
        public  bool isUnit = false;

        public Bitmap Image { get; set; }
        public bool IsDone { get; set; }
        public int MatchResult { get; set; }

        

        /// <summary>
        /// 初始化模块
        /// </summary>
        /// <exception cref="Exception"></exception>
        public void InitModule()
        {

            //textmatch_dll = LoadLibraryA("TextMatch.dll");
            //if (textmatch_dll == IntPtr.Zero)
            //{
            //    return;
            //}
            //IntPtr m_ReleaseModeladdr = GetProcAddress(textmatch_dll, "ReleaseModel");
            //if (m_ReleaseModeladdr == IntPtr.Zero)
            //{
            //    MessageBox.Show("Cannot find function from \r\n");
            //    throw new Exception();
            //}
            //m_ReleaseModel = (ReleaseModel)Marshal.GetDelegateForFunctionPointer(m_ReleaseModeladdr, typeof(ReleaseModel));
            ////IntPtr m_PaddleOcrMatchaddr = GetProcAddress(textmatch_dll, "PaddleOcrMatchRegion");
            ////if (m_PaddleOcrMatchaddr == IntPtr.Zero)
            ////{
            ////    MessageBox.Show("Cannot find function from \r\n");
            ////    throw new Exception();
            ////}
            //IntPtr m_PaddleOcrMatchaddr1 = GetProcAddress(textmatch_dll, "PaddleOcrMatch");
            //if (m_PaddleOcrMatchaddr1 == IntPtr.Zero)
            //{
            //    //  MessageBox.Show("Cannot find function from \r\n");
            //    throw new Exception();
            //}
            ////m_PaddleOcrMatch = (PaddleOcrMatch)Marshal.GetDelegateForFunctionPointer(m_PaddleOcrMatchaddr, typeof(PaddleOcrMatch));
            //m_PaddleOcrMatch2 = (PaddleOcrMatch2)Marshal.GetDelegateForFunctionPointer(m_PaddleOcrMatchaddr1, typeof(PaddleOcrMatch2));
            //m_PaddleOcrMatchRegion = (PaddleOcrMatchRegion)Marshal.GetDelegateForFunctionPointer(m_PaddleOcrMatchaddr, typeof(PaddleOcrMatchRegion));
            bool isUnits = false;
            try
            {
                oCR = new PaddleOCRService();
                isUnits = oCR.Initialize();
            }
            catch (Exception e)
            {

                MessageBox.Show("初始化视觉识别程序失败:"+e.Message,"提示！");
            }
            
            
            /*if(isUnit)
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                //string path = "model";
                //string modelPath = Path.Combine(basePath, path);
                string image = "Image\\mm.jpg";
                string imagePath = Path.Combine(basePath, image);
                Bitmap bmp = new Bitmap(imagePath);

                int stride = 0;
                byte[] imageBytes = GetBitmapData(bmp, ref stride);
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                int matchResult = oCR.VerifyCodeByByte(imageBytes, "123456", 90,0) ? 1 : 0;
                stopwatch.Stop();
                runTime = stopwatch.ElapsedMilliseconds.ToString();

                bmp.Dispose();
            }
            ServerLog.Instance.MainLog.Info("识别模块初始化:"+ isUnits.ToString());*/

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
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, ImageFormat.Png); // 可以选择不同的ImageFormat，如ImageFormat.Jpeg等
                return ms.ToArray();
            }
        }
       
       
        private void OnRun()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            //string path = "model";
            //string modelPath = Path.Combine(basePath, path);
            string image = "Image\\mm.jpg";
            string imagePath = Path.Combine(basePath, image);
            while (true)
            {
                try
                {
                    TargetText2 = "1";
                    double s = 0.9;
                    int result = 0;
                    int stride = 0;
                    //byte[] imageBytes = GetBitmapData(@"D:\ssyj\安医贴标机\FormUI\Hnbc.DSMain\bin\Debug\Image\mm.JPG", out stride, out width, out height);
                    // 结果变量
                    int matchResult = 0;

                    // 调用 C++ DLL 函数
                    //int result = m_PaddleOcrMatch(modelPath, imageBytes, stride, width, height, TargetText1, TargetText2, ref matchResult);

                    //if (Image != null)
                    //{

                    //    // SaveAsJpeg(Image, "Image\\from.jpg", 100);
                    //    byte[] imageBytes = GetBitmapData(Image, ref stride);
                    //    //int width = Image.Width;
                    //    //int height = Image.Height;
                    //    //result = m_PaddleOcrMatch2(modelPath, imageBytes, stride, width, height, TargetText1, TargetText2, out matchResult, s);
                     
                    //    Stopwatch stopwatch = new Stopwatch();
                    //    stopwatch.Start();
                    //    //Mat src = Cv2.ImRead(imagePath);
                    //    //src2 = src.Clone();
                    //    matchResult= oCR.VerifyCodeByByte(imageBytes, TargetText1.Trim(),90) ? 1:0;
                    //    stopwatch.Stop();
                    //    runTime = stopwatch.ElapsedMilliseconds.ToString();
                    //    MatchResult = matchResult;
                    //    IsDone = true;
                    //    ImageUpdateEvent?.Invoke(Image, $"{getImageTime},{runTime},{matchResult},{TargetText1},");
                    //    Image.Dispose();
                       
                       
                    //    ServerLog.Instance.MainLog.Info($"识别完成，识别结果{MatchResult}");
                    //    Image = null;
                    //    //}
                    //}
                    //else
                    //{
                    //    //int width = 0;
                    //    //int height = 0;
                    //    ////  byte[] imageBytes = GetBitmapData(imagePath, out stride, out width, out height);
                    //    //matchResult = 0;// oCR.VerifyCodeByByte(imageBytes, TargetText1.Trim(), 90) ? 1 : 0;
                    //    //IsDone = false;
                    //}

                }
                catch (Exception ex)
                {
                   
                    ServerLog.Instance.MainLog.Info($"发生错误{ex.Message},线程{_discriminateThread.Name}退出");
                    return;
                }

            }


        }
        //public void Close()
        //{
        //    m_ReleaseModel();
        //    FreeLibrary(textmatch_dll);
        //}
    }
}
