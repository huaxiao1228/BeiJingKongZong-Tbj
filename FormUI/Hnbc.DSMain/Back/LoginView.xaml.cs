using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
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
using Hnbc.Protocol.SerialCode.DS;
using MessageBox = Xceed.Wpf.Toolkit.MessageBox;
using Hnbc.Access.BusinessServer;
using Emgu.CV;
using Libarcsoft;
using System.Configuration;
using System.Runtime.ExceptionServices;
using ArcSoftFace.Utils;
using ArcSoftFace.SDKModels;
using System.Runtime.InteropServices;
using Emgu.CV.Structure;
using Hnbc.Tools.Logs;

namespace Hnbc.DSMain
{
    /// <summary>
    /// LoginView.xaml 的交互逻辑
    /// </summary>
    public partial class LoginView : Window, ILogin
    {

        MSysUserFramBusiness sysFramBusiness = new MSysUserFramBusiness();
        /// <summary>
        /// 显示信息
        /// </summary>
        private string Msg { set; get; }

        //字符串
        private byte[] refstr;
        private byte[] matstr;

        public string RegisterData { get; set; }

        /// <summary>
        /// 主窗体
        /// </summary>
        public MainView MainForm { set; get; }
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="minWindow"></param>
        public LoginView(MainView minWindow)
        {
            InitializeComponent();


            txtLoginName.Focus();
            KeyUp += new KeyEventHandler(LoginView_KeyUp);

            MainForm = minWindow;

            refstr = new Byte[512];
            matstr = new Byte[512];

            BtnCancle.Focus();
            //ShowContionState();

            if (ConfigUtil.Instance.IsCaptureLogin)
            {
                prepare();
            }
            else
            {
                //BitmapImage bmp = new BitmapImage();
                //bmp.BeginInit();
                //bmp.UriSource = new Uri("/img/loginUser.png");
                //bmp.EndInit();
                //video.Source = bmp;

                BorderVideo.Visibility = Visibility.Hidden;
            }
        }





        /// <summary>
        /// 按键处理：按enter键为登陆
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void LoginView_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (txtLoginName.IsFocused)
                {
                    txtLoginName.Focus();
                    return;
                }
                if (txtLoginPwd.IsFocused)
                {
                    BtnLogin_Click(sender, e);
                }
            }
        }


        private delegate void UpdateProgressBarDelegate(System.Windows.DependencyProperty dp, Object value);
        public void MyLoginManager_OnLoginSpeedOfProgress(int parValue)
        {
            UpdateProgressBarDelegate updatePbDelegate = new UpdateProgressBarDelegate(progressBar.SetValue);
            Dispatcher.Invoke(updatePbDelegate, System.Windows.Threading.DispatcherPriority.Background, new object[] { System.Windows.Controls.ProgressBar.ValueProperty, Convert.ToDouble(parValue + 1) });
        }



        public void UpdateMessage(string msg, bool IsDelay = false)
        {
            if (msg != null)
            {
                this.Dispatcher.BeginInvoke((Action)delegate { labMessage.Content = msg; });

                if (IsDelay)
                {
                    Thread.Sleep(1000);
                }

            }
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            bool IsAutoLogin = ConfigUtil.Instance.IsAutoLogin;
            string name = txtLoginName.Text;
            string pass = txtLoginPwd.Password;
            if (IsAutoLogin && (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pass)))
            {
                name = "admin";
                pass = "123456";
            }
            if (string.IsNullOrEmpty(name))
            {
                UpdateMessage("用户名不能为空");
                return;
            }

            if (string.IsNullOrEmpty(pass))
            {
                UpdateMessage("密码不能为空");
                return;
            }

            //加密
            string pwdCode = PasswordEncryption.Instance.Encode(pass);
            MSysFramUser sysFramUser = SysHcgMain.Login(name, pwdCode);
            if (sysFramUser != null)
            {
                string message = "";
                if (SysHcgMain.LoginLoad(sysFramUser, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out message))
                {
                    progressBar.Value = 100;

                    OwnerUser.Instance.CurrentLoginUser = sysFramUser;
                    OwnerUser.Instance.CurrentLoginUserII = sysFramUser;
                    OwnerUser.Instance.UserLoginTempI = sysFramUser;
                    OwnerUser.Instance.UserLoginTempII = sysFramUser;

                    this.DialogResult = true;
                    this.DialogResultEx = true;
                    //关闭摄像头,释放文件
                    //if (capture != null)
                    //{
                    //    if (capture.IsOpened)
                    //    {
                    //        capture.Stop();
                    //        capture.Dispose();
                    //    }
                    //}
                    StopFcThread();
                }
                else
                {
                    UpdateMessage(message);
                }
            }
            else
            {
                UpdateMessage("用户名或密码错误!");
                txtLoginName.Focus();
            }
        }

        // 打开的摄像头索引
        private int m_iCameraIndex = 0;
        private VideoCapture capture;
        private Priority priority;
        float ff = float.Parse(ConfigurationManager.AppSettings["flevel"].ToString());
        public bool isFirstMap { get; set; }

        bool flag = false;

        Mat mat = null;
        System.Drawing.Bitmap cbitmap = null;
        int ftcnt = 1000;//识别次数
        int ftimes = 0;
        private void prepare()
        {
            try
            {
                priority = new Priority();
                BindingListView<MSysFramUser> ulist = sysFramBusiness.GetSysFramUserList(OwnerUser.Instance.CurrentMachine.MachineID);
                Dictionary<string, byte[]> ufs = new Dictionary<string, byte[]>();
                for (int i = 0; i < ulist.Count; i++)
                {
                    if (ulist[i].fbs > 0)
                    {
                        ufs.Add(ulist[i].EmployeeID + "," + ulist[i].fbs, ulist[i].fb);
                    }
                }
                priority.InitEngines();
                priority.Fes(ufs);
                flag = true;
            }
            catch (Exception)
            {
            }
        }

        private void Init()
        {

            if (flag)
                OpenUsb();
            ServerLog.Instance.MainLog.Error("init");
        }

        private void OpenUsb()
        {

            if (!priority.Running)
            {
                try
                {
                    capture = new VideoCapture(m_iCameraIndex);

                    capture.ImageGrabbed += new EventHandler(ImageGrabbedProcess);
                    capture.Start();
                    isFirstMap = true;
                    //timer1.Start();
                    priority.Running = true;
                    ServerLog.Instance.MainLog.Error("OpenUsb:capture");

                    //Thread t = new Thread(prepare);
                    //t.IsBackground = true;
                    //t.Start();
                }
                catch (Exception ex)
                {
                    ServerLog.Instance.MainLog.Error("OpenUsb err" + ex.ToString());
                    MessageBox.Show("摄像头启动失败，请切换其他摄像头！");

                    //return;
                }

            }
        }
        private static object ilk = new object();
        MSysFramUser sysFramUser = null;
        //处理图片
        [HandleProcessCorruptedStateExceptions]
        private void ImageGrabbedProcess(object sender, EventArgs arg)
        {
            //return;//test
            if (capture == null) return;
            if (!capture.IsOpened) return;
            if (priority != null && priority.Flag)
            { return; }
            System.Drawing.Bitmap bitmap = null;
            lock (ilk)
            {
                try
                {
                    MSysFramUser sysFramUser2 = sysFramUser;
                    mat = new Mat();
                    DateTime now = DateTime.Now;
                    // 捕获摄像头图片
                    capture.Retrieve(mat);
                    // mat = capture.QueryFrame();

                    //System.Drawing.Bitmap bitmap = mat.Bitmap;
                    bitmap = mat.Bitmap;

                    if (isFirstMap)
                    {
                        isFirstMap = false;
                        return;
                    }
                    if (bitmap == null)
                    {
                        return;
                    }


                    if (priority.isLock == false)
                    {
                        priority.isLock = true;
                        ftimes++;

                        ASF_MultiFaceInfo multiFaceInfo = FaceUtil.DetectFace(priority.ve, bitmap);
                        ASF_SingleFaceInfo maxFace = FaceUtil.GetMaxFace(multiFaceInfo);
                        // GC.Collect();
                        try
                        {

                            this.Dispatcher.Invoke(new Action(() =>
                            {

                                video.Source = ToBitmapSource(mat);
                                //BitmapSource bm = ToBitmapSource(mat);
                                //if (bm != null)
                                //{
                                //    video.Source = bm;

                                //}

                            }));

                            // System.Threading.Thread.Sleep(100);
                            //ThreadPool.QueueUserWorkItem(new WaitCallback(delegate
                            //{
                            try
                            {

                                // ServerLog.Instance.MainLog.Debug("000");
                                // FaceUtil.DetectFace()

                                bool IsMan = false;

                                ImageInfo imageInfo = ImageUtil.ReadBMP(bitmap);
                                //ServerLog.Instance.MainLog.Debug("333");
                                if (imageInfo == null)
                                {
                                    ServerLog.Instance.MainLog.Debug("111");
                                    return;
                                }
                                //ServerLog.Instance.MainLog.Debug(".");
                                int retCode_Liveness = -1;
                                ASF_LivenessInfo liveInfo = FaceUtil.LivenessInfo_RGB(priority.ver, imageInfo, multiFaceInfo, out retCode_Liveness);

                                if (retCode_Liveness == 0 && liveInfo.num > 0)
                                {
                                    int isLive = MemoryUtil.PtrToStructure<int>(liveInfo.isLive);
                                    IsMan = (isLive == 1) ? true : false;
                                }
                                if (imageInfo != null)
                                {
                                    MemoryUtil.Free(imageInfo.imgData);
                                }
                                if (IsMan)
                                {

                                    IntPtr feature = FaceUtil.ExtractFeature(priority.ver, bitmap, maxFace);
                                    float similarity = 0f;
                                    string result = priority.compareFeature(feature, ff, out similarity);
                                    MSysFramUser sysFramUsert = null;
                                    if (!string.IsNullOrEmpty(result))
                                    {
                                        foreach (MSysFramUser sysFramUser0 in OwnerUser.Instance.SysListUser)
                                        {
                                            if (sysFramUser0.EmployeeID == result)
                                            {
                                                //sysFramUser = sysFramUser0;UserLoginTempI
                                                if (OwnerUser.Instance.UserLoginTempI == null)
                                                {
                                                    //OwnerUser.Instance.CurrentLoginUser = sysFramUser0;

                                                    this.Dispatcher.BeginInvoke((Action)delegate
                                                    {
                                                        txtLoginName.Text = sysFramUser0.LoginName;
                                                        txtLoginPwd.Password = PasswordEncryption.Instance.Decode(sysFramUser0.PWD);


                                                        OwnerUser.Instance.CurrentLoginUser = sysFramUser0;
                                                        OwnerUser.Instance.CurrentLoginUserII = sysFramUser0;
                                                        OwnerUser.Instance.UserLoginTempI = sysFramUser0;
                                                        OwnerUser.Instance.UserLoginTempII = sysFramUser0;
                                                        sysFramUsert = sysFramUser0;
                                                        // }
                                                        ServerLog.Instance.MainLog.Error("u1" + OwnerUser.Instance.CurrentLoginUser.EmployeeName + " - " + ftimes);
                                                        ftimes = 0;

                                                    });
                                                    break;

                                                }


                                            }
                                        }

                                        if (OwnerUser.Instance.UserLoginTempI != null)
                                        {
                                            if (!priority.Flag)
                                                priority.Close();

                                            if (bitmap != null)
                                                bitmap.Dispose();
                                            bitmap = null;
                                            if (cbitmap != null)
                                                cbitmap.Dispose();
                                            cbitmap = null;

                                            if (capture != null)
                                            {
                                                capture.Stop();
                                                capture.Dispose();
                                            }

                                            this.Dispatcher.Invoke((Action)delegate
                                            {
                                                string mssages = "";
                                                if (SysHcgMain.LoginLoad(OwnerUser.Instance.UserLoginTempI, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out mssages))
                                                {
                                                    OwnerUser.Instance.CurrentLoginUser = OwnerUser.Instance.UserLoginTempI;
                                                    OwnerUser.Instance.CurrentLoginUserII = OwnerUser.Instance.UserLoginTempI;
                                                    OwnerUser.Instance.UserLoginTempII = OwnerUser.Instance.UserLoginTempI;
                                                    SysMemory.Instance.Flag = false;
                                                    try
                                                    {
                                                        this.DialogResult = true;
                                                        this.DialogResultEx = true;
                                                        this.Close();
                                                    }
                                                    catch
                                                    {

                                                    }
                                                }
                                            });

                                        }

                                        if (OwnerUser.Instance.UserLoginTempI != null) return;
                                        if (ftimes > ftcnt)
                                        {
                                            try
                                            {
                                                OwnerUser.Instance.CurrentLoginUser = null;
                                                OwnerUser.Instance.CurrentLoginUserII = null;
                                                if (!priority.Flag)
                                                    priority.Close();
                                                if (capture != null)
                                                {
                                                    capture.Stop();
                                                    capture.Dispose();
                                                }

                                                this.Dispatcher.BeginInvoke((Action)delegate
                                                {

                                                    //this.DialogResult = false;will err
                                                    ServerLog.Instance.MainLog.Error(priority.isLock + " trytimes out  " + ftimes.ToString() + ".");
                                                    SysMemory.Instance.Flag = false;
                                                    this.Close();
                                                });
                                            }
                                            catch (Exception ex)
                                            {
                                                ServerLog.Instance.MainLog.Error(priority.isLock + " trytimes more err " + ex.ToString());
                                            }
                                        }
                                        else
                                        {
                                            System.Threading.Thread.Sleep(20);

                                        }
                                    }
                                    else
                                    {
                                        if (ftimes % 5 == 0)
                                            ServerLog.Instance.MainLog.Error(priority.isLock + " no match user " + ftimes);
                                        //ftimes++;
                                        if (bitmap != null)
                                            bitmap.Dispose();
                                        bitmap = null;
                                        if (cbitmap != null)
                                            cbitmap.Dispose();
                                        cbitmap = null;

                                        if (ftimes > ftcnt)
                                        {
                                            try
                                            {
                                                OwnerUser.Instance.CurrentLoginUser = null;
                                                OwnerUser.Instance.CurrentLoginUserII = null;
                                                if (!priority.Flag) priority.Close();
                                                if (capture != null)
                                                {
                                                    capture.Stop();
                                                    capture.Dispose();
                                                }

                                                this.Dispatcher.BeginInvoke((Action)delegate
                                                {

                                                    //this.DialogResult = false;will err
                                                    ServerLog.Instance.MainLog.Error(priority.isLock + " trytimes more  " + ftimes.ToString() + ".");
                                                    SysMemory.Instance.Flag = false;
                                                    this.Close();
                                                });
                                            }
                                            catch (Exception ex)
                                            {
                                                ServerLog.Instance.MainLog.Error(priority.isLock + " trytimes more err " + ex.ToString());
                                            }
                                        }
                                        else
                                        {
                                            System.Threading.Thread.Sleep(20);

                                        }

                                    }


                                }//isman
                                else
                                {

                                    if (ftimes > ftcnt)
                                    {
                                        try
                                        {
                                            OwnerUser.Instance.CurrentLoginUser = null;
                                            OwnerUser.Instance.CurrentLoginUserII = null;

                                            if (capture != null)
                                            {
                                                capture.Stop();
                                                capture.Dispose();
                                            }
                                            if (priority != null) priority.Close();
                                            this.Dispatcher.BeginInvoke((Action)delegate
                                            {

                                                this.DialogResult = false; //will err
                                                ServerLog.Instance.MainLog.Error(priority.isLock + " dtrytimes out  " + ftimes.ToString() + ".");
                                                SysMemory.Instance.Flag = false;
                                                this.Close();
                                            });
                                        }
                                        catch (Exception ex)
                                        {
                                            ServerLog.Instance.MainLog.Error(priority.isLock + " dtrytimes more err " + ex.ToString());
                                        }
                                    }
                                    else
                                    {
                                        System.Threading.Thread.Sleep(20);

                                    }

                                    priority.isLock = false;//
                                }


                            }
                            catch (Exception ex)
                            {
                                if (bitmap != null)
                                    bitmap.Dispose();
                                bitmap = null;
                                if (cbitmap != null)
                                    cbitmap.Dispose();
                                cbitmap = null;
                                if (priority != null)
                                {
                                    priority.isLock = false;
                                    ServerLog.Instance.MainLog.Info(priority.isLock + " QueueUserWorkItem " + ex.ToString());
                                }
                                else
                                {
                                    ServerLog.Instance.MainLog.Info(" QueueUserWorkItem Err>" + ex.ToString());
                                }

                                this.Dispatcher.Invoke((Action)delegate
                                {
                                    this.Close();
                                });
                            }
                            finally
                            {
                                if (bitmap != null)
                                {
                                    bitmap.Dispose();
                                }
                                if (priority != null)
                                    priority.isLock = false;
                            }

                            priority.isLock = false;
                            //        }));
                        }
                        catch (Exception ex)
                        {

                        }
                        finally
                        {
                            if (bitmap != null)
                            {

                                bitmap.Dispose();
                            }
                            if (priority != null)
                                priority.isLock = false;
                        }

                    }
                }
                catch (Exception al)
                {
                    ServerLog.Instance.MainLog.Info(priority.isLock + " all " + al.ToString());
                    if (cbitmap != null)
                        cbitmap.Dispose();
                    cbitmap = null;

                    if (capture != null)
                    {
                        capture.Stop();
                        capture.Dispose();
                    }
                    if (priority != null)
                    {

                        if (!priority.Flag)
                            priority.Close();
                        priority = null;
                    }

                    this.Dispatcher.Invoke((Action)delegate
                    {
                        ServerLog.Instance.MainLog.Info(priority.isLock + " all - root ex-close");
                        SysMemory.Instance.Flag = false;
                        this.Close();
                    }
                );
                }
                finally
                {
                    if (bitmap != null) bitmap.Dispose();
                    if (mat != null) mat.Dispose();
                }

            }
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
            using (System.Drawing.Bitmap source = mat.ToImage<Bgr, byte>().Bitmap)
            {
                IntPtr ptr = source.GetHbitmap();

                BitmapSource bs = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                    ptr,
                    IntPtr.Zero,
                    Int32Rect.Empty,
                    System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());

                DeleteObject(ptr);// 释放内存，否则内存泄露
                //做对比faceRes.nFace
                return bs;
            }
        }
        /// <summary>


        private void StopFcThread()
        {

            //ServerLog.Instance.MainLog.Error("StopFcThread" + priority.isLock + " - " + ftimes);

            if (capture != null)
            {
                if (priority != null)
                    capture.Stop();
                capture.Dispose();
                mat = new Mat();
            }
            if (priority != null)
            {
                if (!priority.Flag)
                {
                    priority.Close();
                    ServerLog.Instance.MainLog.Error(" logstop - " + DateTime.Now.ToString("mm:ss:fff") + priority.Flag);
                }
            }

        }


        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            //关闭摄像头,释放文件
            StopFcThread();

            //经过协商，取消 关闭登录窗体
            this.DialogResultEx = false;
            Close();

            //Environment.Exit(0);
        }

        /// <summary>
        /// 拖拽窗体
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //  base.DragMove();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            this.DialogResult = true;
        }




        void txtSearch_Loaded(object sender, RoutedEventArgs e)
        {
            _rootGrid = txtLoginName.Template.FindName("root", txtLoginName) as Grid;
            _popupSuggestion = txtLoginName.Template.FindName("PART_Popup", txtLoginName) as Popup;
            _listSuggestion = txtLoginName.Template.FindName("PART_ItemList", txtLoginName) as ListBox;
            _listSuggestion.DisplayMemberPath = "LoginName";
            _listSuggestion.MaxHeight = 150;
            txtLoginName.PreviewKeyDown += new KeyEventHandler(txtSearch_PreviewKeyDown);

            txtLoginName.LostFocus += new RoutedEventHandler(txtSearch_LostFocus);
            txtLoginName.GotFocus += txtLoginName_GotFocus;
            _listSuggestion.PreviewMouseDown += new MouseButtonEventHandler(_listSuggestion_PreviewMouseDown);
            _listSuggestion.KeyDown += new KeyEventHandler(_listSuggestion_KeyDown);

            _popupSuggestion.CustomPopupPlacementCallback += new CustomPopupPlacementCallback(Repositioning);

            bool prevState = false;
            this.Deactivated += (s1, e1) =>
            {
                prevState = _popupSuggestion.IsOpen;
                _popupSuggestion.IsOpen = false;
            };
            this.Activated += (s1, e1) => _popupSuggestion.IsOpen = prevState;

            _interval.AutoReset = true;

            _interval.Elapsed += (s1, e1) =>
            {
                _interval.Stop();
                _isKeyEvent = false;

                string input = string.Empty;
                txtLoginName.Dispatcher.Invoke(new Action(() => input = txtLoginName.Text));
                if (input != string.Empty)
                {
                    var lst = OwnerUser.Instance.SysListUser.FindAll(p => p.LoginName.ToLower().Contains(input.ToLower()));

                    //if (lst.Count > 4)
                    //{
                    //    _listSuggestion.Dispatcher.Invoke(new Action(() => _listSuggestion.Height = 150));
                    //}
                    //else
                    //{
                    //    _listSuggestion.Dispatcher.Invoke(new Action(() => _listSuggestion.MaxHeight = 150));
                    //}

                    _listSuggestion.Dispatcher.Invoke(new Action(() => _listSuggestion.ItemsSource = lst));
                    _popupSuggestion.Dispatcher.Invoke(new Action(() => _popupSuggestion.IsOpen = lst.Count > 0));

                }
            };
        }

        void txtLoginName_GotFocus(object sender, RoutedEventArgs e)
        {
            KeyBoardHelper.HideInputPanel();
        }



        private Popup _popupSuggestion;
        private ListBox _listSuggestion;
        private Grid _rootGrid;
        System.Timers.Timer _interval = new System.Timers.Timer(300);
        bool _isKeyEvent = false;

        private CustomPopupPlacement[] Repositioning(Size popupSize, Size targetSize, Point offset)
        {
            return new CustomPopupPlacement[] {
                new CustomPopupPlacement(new Point((0.01 - offset.X), (_rootGrid.ActualHeight - offset.Y)), PopupPrimaryAxis.None) };
        }

        void _listSuggestion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.OriginalSource is ListBoxItem)
            {
                ListBoxItem tb = e.OriginalSource as ListBoxItem;

                e.Handled = true;
                switch (e.Key)
                {
                    case Key.Enter:
                        txtLoginName.Text = (tb.Content as string);
                        UpdateSource();
                        break;
                    default: e.Handled = false;
                        break;
                }
                if (e.Handled)
                {
                    Keyboard.Focus(txtLoginName);
                    _popupSuggestion.IsOpen = false;
                    txtLoginName.Select(txtLoginName.Text.Length, 0);
                }
            }
        }

        void _listSuggestion_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                TextBlock tb = e.OriginalSource as TextBlock;
                if (tb != null)
                {
                    txtLoginName.Text = tb.Text;
                    txtLoginName.SelectionStart = txtLoginName.Text.Length;
                    UpdateSource();
                    _popupSuggestion.IsOpen = false;
                    e.Handled = true;
                    //启动指纹
                    txtLoginPwd.Focus();
                }
            }
        }

        void UpdateSource()
        {
            if (this.GetBindingExpression(TextBox.TextProperty) != null)
                this.GetBindingExpression(TextBox.TextProperty).UpdateSource();
        }


        void txtSearch_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            _isKeyEvent = true;

            if (_listSuggestion.Items.Count > 0 && !(e.OriginalSource is ListBoxItem))
                switch (e.Key)
                {
                    case Key.Up:
                    case Key.Down:
                    case Key.Prior:
                    case Key.Next:
                        _listSuggestion.Focus();
                        _listSuggestion.SelectedIndex = 0;
                        ListBoxItem lbi = _listSuggestion.ItemContainerGenerator.ContainerFromIndex(
                            _listSuggestion.SelectedIndex) as ListBoxItem;
                        lbi.Focus();
                        _isKeyEvent = false;
                        e.Handled = true;
                        break;

                }
        }

        void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            _isKeyEvent = false;
            _interval.Close();


        }

        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            var link = e.Source as Hyperlink;
            if (link.NavigateUri == null) return;

            System.Diagnostics.Process.Start(link.NavigateUri.AbsoluteUri);
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isKeyEvent)
            {
                _interval.Stop();
                _interval.Start();
            }
        }
        public bool? DialogResultEx
        {
            get;
            set;
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (ConfigUtil.Instance.IsCaptureLogin)
            {
                Init();
            }
        }
    }
}
