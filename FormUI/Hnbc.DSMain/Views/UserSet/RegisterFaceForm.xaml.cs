using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
//using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Hnbc.Tools.Fpeng;
using System.Threading;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using System.Windows.Media.Animation;
using Hnbc.DSMain.Common;
using System.Net;
using System.Windows.Controls.Primitives;
using VirtualKeyboard.Letter;
//using Emgu.CV;
//using Hnbc.ZDGMain.AFD;
using System.Runtime.InteropServices;
//using Emgu.CV.Structure;
//using Hnbc.ZDGMain.AFD.Face;
using System.Drawing.Imaging;
using Emgu.CV;
using Emgu.CV.Structure;
using System.IO;

using Hnbc.Access.BusinessServer;
using Hnbc.Tools.Logs;
//using ArcFaceInfo;

namespace Hnbc.DSMain.Views
{
    /// <summary>
    /// 人脸注册
    /// </summary>
    public partial class RegisterFaceForm : Window
    {
        public string RegisterData { get; set; }
        public string EmployeeId { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="minWindow"></param>
        public RegisterFaceForm(string employeeId)
        {
            InitializeComponent();
            EmployeeId = employeeId;
            this.Loaded += RegisterForm_Loaded;
        }

        private void RegisterForm_Loaded(object sender, RoutedEventArgs e)
        {
            // videoHelper.Stop();//人脸识别时先关闭录像功能
            //timerFace = new System.Timers.Timer(1000);
            //timerFace.Elapsed += new System.Timers.ElapsedEventHandler(timerFace_Elapsed);
            //timerFace.Enabled = true;
            //timerFace.Start();
            //启动定时器
            Init();
        }


        //*******************************************************************************/
        /*
        private int m_iShrelhod = 70;               // 比对阈值
        private int m_iCameraIndex = 0;             // 打开的摄像头索引
        private string m_IMG1Path = string.Empty;   // 照片1路径
        private string m_IMG2Path = string.Empty;   // 照片2路径

        private string m_sLicence = "";             // 云从授权licence
        private IntPtr m_pDet = IntPtr.Zero;        // 检测句柄，用于检测线程
        private IntPtr m_pDetVerify = IntPtr.Zero;  // 检测句柄，用于主线程，比对时人脸检测
        private IntPtr m_pRecog = IntPtr.Zero;      // 识别句柄，用于主线程，人脸比对
        private IntPtr m_buffResult = IntPtr.Zero;  // 保存人脸检测结果的指针，保证内存只分配一次
        private IntPtr m_buffVerify = IntPtr.Zero;  // 人脸比对时保存结果的指针，保证内存只分配一次

        private Capture m_capture = null;           // 摄像头操作对象
        private Thread m_threadFaceDet = null;      // 检测线程
        private Object m_lock = new object();               // 锁
        private Mat m_matFrame = null;              // 当前帧

        private byte[] m_btImgBuff = null;          // 分配内存保存图片data
        private GCHandle m_gc;
        private bool m_bStartThread = false;
        */
        #region 状态相关
        private int m_iCameraIndex = 0;             // 打开的摄像头索引
        private VideoCapture capture;
        int detectSize = 100 * 1024;
        int nScale = 16;
        int nMaxFaceNum = 1;
        //IntPtr detectEngine = IntPtr.Zero;
        //IntPtr detectEngineFr = IntPtr.Zero;
        //IntPtr pMem = IntPtr.Zero;
        //private String FaceLibraryPath = AppDomain.CurrentDomain.BaseDirectory + @"tempfacelib\";//临时缓存文件

        bool Running = false; // 摄像头启动状态
        #endregion

        private void Init()
        {
            //打开摄像头
            OpenUsb();
        }

        private void OpenUsb()
        {
            if (!Running)
            {
                try
                {
                    capture = new VideoCapture(m_iCameraIndex);
                }
                catch
                {
                    MessageBox.Show("摄像头启动失败，请切换其他摄像头！");
                    return;
                }
                capture.ImageGrabbed += new EventHandler(ImageGrabbedProcess);
                capture.Start();
                //timer1.Start();
                Running = true;
            }
        }

        Mat mat = null;
        private void ImageGrabbedProcess(object sender, EventArgs arg)
        {
            mat = new Mat();
            // 捕获摄像头图片
            capture.Retrieve(mat);
           
            // 设置显示图片
            //this.faceBox.Image = mat;
            this.Dispatcher.Invoke(new Action(() =>
            {
                BitmapSource bm = ToBitmapSource(mat);
                if (bm != null)
                {
                    video.Source = bm;

                }
            }));
        }

        public void timerFace_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            //if (mat != null)
            //{
            //    MSysFramUser sysFramUser = null; // ComparisonFace(btProbeFea);
            //}

        }

        [DllImport("gdi32")]
        private static extern int DeleteObject(IntPtr o);
        /// <summary>
        /// 显示图像
        /// </summary>
        /// <param name="mat"></param>
        /// <returns></returns>
        public static BitmapSource ToBitmapSource(Mat mat)
        {
            try
            {
                using (System.Drawing.Bitmap source = mat.ToImage<Bgr, byte>().Bitmap)
                {
                    IntPtr ptr = source.GetHbitmap();

                    BitmapSource bs = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                        ptr,
                        IntPtr.Zero,
                        Int32Rect.Empty,
                        System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
                    DeleteObject(ptr);
                    return bs;
                }
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error("ToBitmapSource：" + ex.ToString());
            }
            return null;
        }

        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            //关闭摄像头,释放文件
            if (Running)
            {
                capture.Stop();
                capture.Dispose();
            }
            // videoHelper.Stop();//继续录像
            this.DialogResult = false;
            this.Close();
        }

        

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //this.DragMove();
        }
        private static object ob = new object();

        int regCnt = 0;


        public string FaceInfo { get; set; }

        public void CapStop()
        {
            if (capture.IsOpened)
            {
                System.Threading.Thread.Sleep(1000);
                capture.Stop();
                Running = false;
            }
        }



        public static byte[] BitmapImageToByteArray(BitmapImage bmp)
        {
            byte[] byteArray = null;
            try
            {
                Stream sMarket = bmp.StreamSource;
                if (sMarket != null && sMarket.Length > 0)
                {
                    //很重要，因为Position经常位于Stream的末尾，导致下面读取到的长度为0。 
                    sMarket.Position = 0;

                    using (BinaryReader br = new BinaryReader(sMarket))
                    {
                        byteArray = br.ReadBytes((int)sMarket.Length);
                    }
                }
            }
            catch
            {
                //other exception handling 
            }
            return byteArray;
        }

        public byte[] getJPGFromImageControl(BitmapImage imageC)
        {
            MemoryStream memStream = new MemoryStream();
            JpegBitmapEncoder encoder = new JpegBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(imageC));
            encoder.Save(memStream);
            return memStream.ToArray();
        }

        private void BtnReg_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //BitmapSource bs = video.Source as BitmapSource;
                //byte[] pb = Priority.ToBar(bs);
                //int b = pb.Length;
                //if (b > 0)
                //{
                //    ServerLog.Instance.MainLog.Error("BtnReg_Click：111");

                //    bool f = new MSysEmployeeBusiness().UpdUserInfo(EmployeeId, b, pb);
                //    ServerLog.Instance.MainLog.Error("BtnReg_Click：222");
                //    if (Running)
                //    {
                //        ServerLog.Instance.MainLog.Error("BtnReg_Click：333");
                //        capture.Stop();
                //        capture.Dispose();
                //    }
                //    this.Dispatcher.Invoke((Action)delegate
                //    {
                //        this.DialogResult = true;
                //        Close();
                //    });


                //}
            }
            catch (Exception ex)
            {

                ServerLog.Instance.MainLog.Error("BtnReg_Click：444"+ex.ToString());
            }
        }


    }
}
