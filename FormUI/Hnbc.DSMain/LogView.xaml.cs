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
using Hnbc.Access.BusinessServer.DS;

using System.Configuration;
using Emgu.CV;

using System.Runtime.InteropServices;
using Emgu.CV.Structure;
using AForge.Video.DirectShow;
using AForge.Video;
using System.Runtime.ExceptionServices;
//using Hnbc.Access.BusinessServer;
//using System.Windows.Forms;
//using System.Windows.Forms;


namespace Hnbc.DSMain
{
    /// <summary>
    /// LoginView.xaml 的交互逻辑
    /// </summary>
    public partial class LogView : Window, ILogin
    {

        private System.Timers.Timer timer = null;

        /// <summary>
        /// 指纹登录次数
        /// </summary>
        private int Index = 0;
        /// <summary>
        /// 指纹是否已经输入
        /// </summary>
        private bool IsfgInput = false;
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
        public LogView(MainView minWindow)
        {
            InitializeComponent();


            txtLoginName.Focus();
            KeyUp += new System.Windows.Input.KeyEventHandler(LoginView_KeyUp);

            MainForm = minWindow;

            refstr = new Byte[512];
            matstr = new Byte[512];

            //timer = new System.Timers.Timer(200);
            //timer.Elapsed += new System.Timers.ElapsedEventHandler(timer_Elapsed);
            //timer.Enabled = true;

            ////启动定时器
            //timer.Start();
            ////先打开设备
            //// OpenDevice();
            //Thread t = new Thread(OpenDevice);
            //t.IsBackground = true;
            //t.Start();

            // MainToolUtil.SetDoubleAnimation(BtnLogin, (Color)ColorConverter.ConvertFromString("#FF7bbfea"), Colors.Red);
            if (ConfigUtil.Instance.IsCaptureLogin)
            {
                //prepare();

            }
            // this.txtLoginName.Focus();
            BtnCancle.Focus();
        }





        /// <summary>
        /// 按键处理：按enter键为登陆
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void LoginView_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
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

        bool IsRegister = false;
        public void OpenDevice()
        {
            Fpengine.CloseDevice();
            if (Fpengine.OpenDevice(0, 0, 0) == 1)
            {
                if (Fpengine.LinkDevice() == 1)
                {
                    UpdateMessage("设备打开成功");
                    //Fpengine.SetTimeOut(20);
                    if (IsRegister)
                    {
                        Fpengine.EnrolFpChar();
                    }
                    else
                    {
                        Fpengine.GenFpChar();
                    }

                    if (Msg == null)
                    {
                        UpdateMessage("请录入指纹");
                    }
                    timer.Enabled = true;
                }
                else
                {
                    UpdateMessage("打开设备失败");
                    Fpengine.CloseDevice();
                    timer.Enabled = false;
                }
            }
            else
            {
                UpdateMessage("打开设备失败");
                Fpengine.CloseDevice();
                timer.Enabled = false;
            }
        }

        int tempCloseFpenging = 1;

        /// <summary>
        /// 此函数定时器时间，200毫秒执行一次
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            int type = Fpengine.GetWorkMsg();
            int rm = Fpengine.GetRetMsg();
            //Fpengine.SetTimeOut(200);
            if (tempCloseFpenging == 100)
            {
                UpdateMessage("等待超时");
                tempCloseFpenging = 1;
                Fpengine.CloseDevice();
                timer.Stop();
                timer.Enabled = false;
                timer.Close();
            }
            else
            {
                tempCloseFpenging++;
            }
            switch (type)
            {
                case Fpengine.FPM_DEVICE:
                    UpdateMessage("设备未打开");
                    timer.Stop();
                    timer.Enabled = false;
                    timer.Close();
                    break;
                case Fpengine.FPM_PLACE:
                    if (IsfgInput)
                    {
                        switch (Index)
                        {
                            case 2:
                                Msg = "请录入指纹";
                                break;
                            case 1:
                                Msg = "请再次录入指纹";
                                break;
                            default:
                                Msg = "请录入指纹";
                                break;
                        }
                        UpdateMessage(Msg);
                        Index--;
                    }
                    else
                    {
                        UpdateMessage(Msg);
                    }
                    break;
                case Fpengine.FPM_LIFT:
                    UpdateMessage("请抬起手指");
                    break;
                case Fpengine.FPM_TIMEOUT:
                    UpdateMessage("等待超时");
                    //超时，关闭指纹仪
                    Fpengine.CloseDevice();
                    timer.Enabled = false;
                    break;
                case Fpengine.FPM_CAPTURE:
                    //采集图像
                    break;
                case Fpengine.FPM_ENROLL:
                    {
                        if (rm == 1)
                        {
                            UpdateMessage("登记指纹模版成功", true);
                            Fpengine.GetFpStrByGen(ref refstr[0]);
                            RegisterData = Convert.ToBase64String(refstr);
                            //关闭指纹仪
                            Fpengine.CloseDevice();
                            timer.Enabled = false;
                        }
                        else
                        {
                            UpdateMessage("登记指纹模版失败", true);
                        }
                        //关闭指纹仪
                        Fpengine.CloseDevice();
                        timer.Enabled = false;
                    }
                    break;
                case Fpengine.FPM_GENCHAR:
                    if (rm == 1)
                    {
                        UpdateMessage("采集特征点成功", false);
                        Fpengine.GetFpStrByGen(ref matstr[0]);

                        MSysFramUser sysFramUser = SysHcgMain.ComparisonFpengin(matstr);
                        if (sysFramUser != null) //匹配成功
                        {

                            this.Dispatcher.BeginInvoke((Action)delegate
                            {
                                txtLoginName.Text = sysFramUser.LoginName;
                                txtLoginPwd.Password = PasswordEncryption.Instance.Decode(sysFramUser.PWD);
                                string mssages = "";
                                if (SysHcgMain.LoginLoad(sysFramUser, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out mssages))
                                {
                                    OwnerUser.Instance.CurrentLoginUser = sysFramUser;
                                    OwnerUser.Instance.CurrentLoginUserII = sysFramUser;
                                    OwnerUser.Instance.UserLoginTempI = sysFramUser;
                                    OwnerUser.Instance.UserLoginTempII = sysFramUser;
                                    //登录成功
                                    timer.Stop();
                                    timer.Enabled = false;
                                    timer.Close();
                                    try
                                    {
                                        //this.DialogResultEx = true;
                                        this.DialogResult = true;
                                        Close();
                                    }
                                    catch
                                    {

                                        timer.Enabled = true;
                                        timer.Start();
                                        UpdateMessage("DialogResult 失败", true);
                                    }
                                }
                                else
                                {
                                    UpdateMessage(mssages);
                                    //Fpengine.SetTimeOut(20);
                                    Fpengine.GenFpChar();
                                    timer.Enabled = true;
                                }

                            });
                        }
                        else
                        {
                            //在此处准备验证，登录验证
                            UpdateMessage("请再次验证指纹,或直接输入用户与密码", true);
                            //Fpengine.SetTimeOut(20);
                            Fpengine.GenFpChar();
                            timer.Enabled = true;
                        }

                    }
                    else
                    {
                        UpdateMessage("采集特征点失败", false);
                        Fpengine.CloseDevice();
                        timer.Enabled = false;

                    }


                    break;
                case Fpengine.FPM_NEWIMAGE:
                    //显示图片
                    break;
                default:
                    break;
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
            MSysFramUser sysFramUser = SysHcgMain.Login(name.ToLower(), pwdCode);
            if (sysFramUser != null)
            {
                string[] ms = OwnerUser.Instance.CurrentMachine.OrganizationID.Split(',');
                if (Array.IndexOf(ms, sysFramUser.OrganizationID) > -1)
                {
                    string message = "";
                    if (SysHcgMain.LoginLoad(sysFramUser, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out message))
                    {
                        progressBar.Value = 100;

                        OwnerUser.Instance.CurrentLoginUser = sysFramUser;
                        OwnerUser.Instance.CurrentLoginUserII = sysFramUser;
                        OwnerUser.Instance.UserLoginTempI = sysFramUser;
                        OwnerUser.Instance.UserLoginTempII = sysFramUser;
                        //timer.Close();
                        try
                        {
                            this.DialogResult = true;
                        }
                        catch (Exception ex)
                        {
                            string ee = ex.ToString();
                            OwnerLog.Instance.MainLog.Error("111" + ee);
                        }


                    }
                    else
                    {
                        UpdateMessage(message);
                    }
                }
                else
                {
                    UpdateMessage("用户未授权!");
                    txtLoginName.Focus();
                }
            }
            else
            {
                UpdateMessage("用户名或密码错误!");
                txtLoginName.Focus();
            }
        }




        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            ////关闭指纹,
            //Fpengine.CloseDevice();
            //timer.Stop();
            //timer.Enabled = false;
            //经过协商，取消 关闭登录窗体
            this.DialogResult = false;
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
            if (ConfigUtil.Instance.IsCaptureLogin)
            {
                StopFcThread();
            }
        }

        void txtSearch_Loaded(object sender, RoutedEventArgs e)
        {
            _rootGrid = txtLoginName.Template.FindName("root", txtLoginName) as Grid;
            _popupSuggestion = txtLoginName.Template.FindName("PART_Popup", txtLoginName) as Popup;
            _listSuggestion = txtLoginName.Template.FindName("PART_ItemList", txtLoginName) as System.Windows.Controls.ListBox;
            _listSuggestion.DisplayMemberPath = "LoginName";
            _listSuggestion.MaxHeight = 150;
            txtLoginName.PreviewKeyDown += new System.Windows.Input.KeyEventHandler(txtSearch_PreviewKeyDown);

            txtLoginName.LostFocus += new RoutedEventHandler(txtSearch_LostFocus);
            txtLoginName.GotFocus += txtLoginName_GotFocus;
            _listSuggestion.PreviewMouseDown += new MouseButtonEventHandler(_listSuggestion_PreviewMouseDown);
            _listSuggestion.KeyDown += new System.Windows.Input.KeyEventHandler(_listSuggestion_KeyDown);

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
        private System.Windows.Controls.ListBox _listSuggestion;
        private Grid _rootGrid;
        System.Timers.Timer _interval = new System.Timers.Timer(300);
        bool _isKeyEvent = false;

        private CustomPopupPlacement[] Repositioning(Size popupSize, Size targetSize, Point offset)
        {
            return new CustomPopupPlacement[] {
                new CustomPopupPlacement(new Point((0.01 - offset.X), (_rootGrid.ActualHeight - offset.Y)), PopupPrimaryAxis.None) };
        }

        void _listSuggestion_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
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
            if (this.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty) != null)
                this.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty).UpdateSource();
        }


        void txtSearch_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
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

        #region face
        //Mat mat = null;
        System.Drawing.Bitmap cbitmap = null;

        int ftcnt = 600;
        bool lf = false;
        private static object lflk = new object();


        int ftimes = 0;
        //MSysUserFramBusiness sysFramBusiness = new MSysUserFramBusiness();
     
        float ff = float.Parse(ConfigurationManager.AppSettings["flevel"].ToString());
        //public bool isFirstMap { get; set; }

        bool flag = false;

        //private void prepare()
        //{ }

  

        private static object ilk = new object();
        MSysFramUser sysFramUser = null;

        private List<string> imagePathList = new List<string>();

        //int ftimes = 0;


        //用于标记是否需要清除比对结果
        private bool isCompare = false;


        private void StopFcThread()
        {
            try
            {
                if (videoCaptureDevice == null)
                {
                    return;
                }

                videoCaptureDevice.SignalToStop();
                //if (pr != null)
                //{
                //    pr.Running = false;
                //    if (!pr.Flag)
                //    {
                //        pr.Close();

                //    }
                //}
            }
            catch (Exception ex) { }


        }

        #region 状态相关
        private int m_iCameraIndex = 0;             // 打开的摄像头索引
        private VideoCapture capture;
        int detectSize = 40 * 1024 * 1024;
        int nScale = 16;
        int nMaxFaceNum = 1;
        IntPtr detectEngine = IntPtr.Zero;
        bool Running = false; // 摄像头启动状态
        #endregion



        Mat mat = null;
        public bool isFirstMap { get; set; }




        /// <summary>
        /// 显示图像
        /// </summary>
        /// <param name="mat"></param>
        /// <returns></returns>


        private bool flg = true;

        #endregion

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (ConfigUtil.Instance.IsCaptureLogin)
            {
                if (flg)
                    Init();
            }
        }

        private VideoCaptureDevice videoCaptureDevice = null;
       
        public string checkDevice = "";//ConfigUtil.Instance.VideoCapture;   //"vid_058f&pid_0362&mi_00";

        private void Init()
        {
            FilterInfoCollection filterInfoCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (!string.IsNullOrEmpty(checkDevice))
            {
                foreach (FilterInfo filter in filterInfoCollection)
                {
                    if (filter.MonikerString.Contains(checkDevice))
                    {
                        videoCaptureDevice = new VideoCaptureDevice(filter.MonikerString);
                        video.VideoSource = videoCaptureDevice;
                        video.Start();
                        this.Dispatcher.Invoke(new Action(() =>
                {

                    bd.Visibility = Visibility;
                }));
                    }
                }

            }
            else
            {
                videoCaptureDevice = new VideoCaptureDevice(filterInfoCollection[0].MonikerString);
                
                video.VideoSource = videoCaptureDevice;
                videoCaptureDevice.Start();
                //video.Visible = true;

                this.Dispatcher.Invoke(new Action(() =>
                {
                    bd.Visibility = Visibility;
                }));
            }
        }
        #region
        private void ImageGrabbedProcess(object sender, System.Windows.Forms.PaintEventArgs arg)
        {
            //if (!string.IsNullOrEmpty(txtLoginName.Text.ToString()))
            //{
            //    return;
            //}
            //if (pr != null && pr.Flag)
            //{ return; }
            //if (!flg) return;

            //lock (ilk)
            //{
            //    System.Drawing.Bitmap bitmap = video.GetCurrentVideoFrame();

            //    flg = false;
            //    try
            //    {
            //        MSysFramUser sysFramUser2 = sysFramUser;
            //        mat = new Mat();
            //        DateTime now = DateTime.Now;
            //        // if (bm == null) return;
            //        if (isFirstMap)
            //        {
            //            isFirstMap = false;
            //            return;
            //        }
            //        if (bitmap == null)
            //        {
            //            flg = true;
            //            return;
            //        }

            //        if (pr.isLock == false)
            //        {
            //            pr.isLock = true;
            //            ftimes++;

            //            ASF_MultiFaceInfo multiFaceInfo = FaceUtil.DetectFace(pr.vEngine, bitmap);
            //            ASF_SingleFaceInfo maxFace = FaceUtil.GetMaxFace(multiFaceInfo);

            //            MRECT rect = maxFace.faceRect;
            //            System.Drawing.Graphics g = arg.Graphics;

            //            float offsetX = float.Parse(video.Width.ToString()) * 1f / bitmap.Width;
            //            float offsetY = float.Parse(video.Height.ToString()) * 1f / bitmap.Height;
            //            float x = rect.left * offsetX - 5;
            //            float width = rect.right * offsetX - x;
            //            float y = rect.top * offsetY - 10;
            //            float height = rect.bottom * offsetY - y;
            //            g.DrawRectangle(System.Drawing.Pens.CadetBlue, x, y, width, height);
            //            try
            //            {
            //                try
            //                {
            //                    bool IsMan = false;
            //                    ImageInfo imageInfo = ImageUtil.ReadBMP(bitmap);
            //                    if (imageInfo == null)
            //                    {
            //                        return;
            //                    }
            //                    int retCode_Liveness = -1;
            //                    ASF_LivenessInfo liveInfo = FaceUtil.LivenessInfo_RGB(pr.pEngine, imageInfo, multiFaceInfo, out retCode_Liveness);

            //                    if (retCode_Liveness == 0 && liveInfo.num > 0)
            //                    {
            //                        int isLive = MemoryUtil.PtrToStructure<int>(liveInfo.isLive);
            //                        IsMan = (isLive == 1) ? true : false;
            //                    }
            //                    if (imageInfo != null)
            //                    {
            //                        MemoryUtil.Free(imageInfo.imgData);
            //                    }
            //                    if (IsMan)
            //                    {

            //                        IntPtr feature = FaceUtil.ExtractFeature(pr.pEngine, bitmap, maxFace);
            //                        float similarity = 0f;
            //                        string result = pr.compareFeature(feature, ff, out similarity);
            //                        MSysFramUser sysFramUsert = null;
            //                        if (!string.IsNullOrEmpty(result))
            //                        {
            //                            foreach (MSysFramUser sysFramUser0 in OwnerUser.Instance.SysListUser)
            //                            {
            //                                if (sysFramUser0.EmployeeID == result)
            //                                {
            //                                    //sysFramUser = sysFramUser0;UserLoginTempI
            //                                    if (OwnerUser.Instance.UserLoginTempI == null)
            //                                    {
            //                                        this.Dispatcher.BeginInvoke((Action)delegate
            //                                        {
            //                                            txtLoginName.Text = sysFramUser0.LoginName;
            //                                            //txtLoginPwd.Password = PasswordEncryption.Instance.Decode(sysFramUser0.PWD);
            //                                            OwnerUser.Instance.CurrentLoginUser = sysFramUser0;
            //                                            OwnerUser.Instance.CurrentLoginUserII = sysFramUser0;
            //                                            OwnerUser.Instance.UserLoginTempI = sysFramUser0;
            //                                            OwnerUser.Instance.UserLoginTempII = sysFramUser0;
            //                                            sysFramUsert = sysFramUser0;
            //                                            // }
            //                                            // OwnerLog.Instance.MainLog.Error("u1" + OwnerUser.Instance.CurrentLoginUser.EmployeeName + " - " + ftimes);
            //                                            ftimes = 0;

            //                                            if (!pr.Flag)
            //                                                pr.Close();

            //                                            if (bitmap != null)
            //                                                bitmap.Dispose();
            //                                            bitmap = null;
            //                                            if (cbitmap != null)
            //                                                cbitmap.Dispose();
            //                                            cbitmap = null;
            //                                            string mssages = "";
            //                                            if (SysHcgMain.LoginLoad(OwnerUser.Instance.UserLoginTempI, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out mssages))
            //                                            {
            //                                                SysMemory.Instance.Flag = false;
            //                                                try
            //                                                {
            //                                                    this.DialogResult = true;
            //                                                    this.Close();
            //                                                }
            //                                                catch
            //                                                {

            //                                                }
            //                                            }

            //                                        });
            //                                        break;

            //                                    }
            //                                }
            //                            }
            //                            /*
            //                            if (OwnerUser.Instance.UserLoginTempI != null)
            //                            {
            //                                if (!pr.Flag)
            //                                    pr.Close();

            //                                if (bitmap != null)
            //                                    bitmap.Dispose();
            //                                bitmap = null;
            //                                if (cbitmap != null)
            //                                    cbitmap.Dispose();
            //                                cbitmap = null;

            //                                //if (capture != null)
            //                                //{
            //                                //    capture.Stop();
            //                                //    capture.Dispose();
            //                                //}

            //                                this.Dispatcher.Invoke((Action)delegate
            //                                {
            //                                    string mssages = "";
            //                                    if (SysHcgMain.LoginLoad(OwnerUser.Instance.UserLoginTempI, MyLoginManager_OnLoginSpeedOfProgress, MainForm, out mssages))
            //                                    {
            //                                        OwnerUser.Instance.CurrentLoginUser = OwnerUser.Instance.UserLoginTempI;
            //                                        OwnerUser.Instance.CurrentLoginUserII = OwnerUser.Instance.UserLoginTempI;
            //                                        OwnerUser.Instance.UserLoginTempII = OwnerUser.Instance.UserLoginTempI;
            //                                        SysMemory.Instance.Flag = false;
            //                                        try
            //                                        {
            //                                            this.DialogResult = true;
            //                                            //this.DialogResultEx = true;
            //                                            this.Close();
            //                                        }
            //                                        catch
            //                                        {

            //                                        }
            //                                    }
            //                                });

            //                            }*/

            //                            if (OwnerUser.Instance.UserLoginTempI != null) return;
            //                            if (ftimes > ftcnt)
            //                            {
            //                                try
            //                                {
            //                                    OwnerUser.Instance.CurrentLoginUser = null;
            //                                    OwnerUser.Instance.CurrentLoginUserII = null;
            //                                    if (!pr.Flag)
            //                                        pr.Close();
                                                
            //                                    this.Dispatcher.BeginInvoke((Action)delegate
            //                                    {
            //                                        SysMemory.Instance.Flag = false;
            //                                        this.DialogResult = false;
            //                                        this.Close();
            //                                    });
            //                                }
            //                                catch (Exception ex)
            //                                {
            //                                }
            //                            }
            //                            else
            //                            {
            //                                System.Threading.Thread.Sleep(10);

            //                            }
            //                        }
            //                        else
            //                        {
            //                            if (bitmap != null)
            //                                bitmap.Dispose();
            //                            bitmap = null;
            //                            if (cbitmap != null)
            //                                cbitmap.Dispose();
            //                            cbitmap = null;

            //                            if (ftimes > ftcnt)
            //                            {
            //                                try
            //                                {
            //                                    OwnerUser.Instance.CurrentLoginUser = null;
            //                                    OwnerUser.Instance.CurrentLoginUserII = null;
            //                                    if (!pr.Flag) pr.Close();

            //                                    this.Dispatcher.BeginInvoke((Action)delegate
            //                                    {
            //                                        SysMemory.Instance.Flag = false;
            //                                        this.DialogResult = false;
            //                                        this.Close();
            //                                    });
            //                                }
            //                                catch (Exception ex)
            //                                {
            //                                    OwnerLog.Instance.MainLog.Error(pr.isLock + " trytimes more err " + ex.ToString());
            //                                }
            //                            }
            //                            else
            //                            {
            //                                System.Threading.Thread.Sleep(10);
            //                            }
            //                        }
            //                    }
            //                    else
            //                    {

            //                        if (ftimes > ftcnt)
            //                        {
            //                            try
            //                            {
            //                                OwnerUser.Instance.CurrentLoginUser = null;
            //                                OwnerUser.Instance.CurrentLoginUserII = null;

            //                                if (pr != null) pr.Close();
            //                                this.Dispatcher.BeginInvoke((Action)delegate
            //                                {

            //                                    this.DialogResult = false; //will err
            //                                    SysMemory.Instance.Flag = false;
            //                                    this.Close();
            //                                });
            //                            }
            //                            catch (Exception ex)
            //                            {
            //                                OwnerLog.Instance.MainLog.Error(pr.isLock + " dtrytimes more err " + ex.ToString());
            //                            }
            //                        }
            //                        else
            //                        {
            //                            System.Threading.Thread.Sleep(10);
            //                        }
            //                        pr.isLock = false;//
            //                    }
            //                }
            //                catch (Exception ex)
            //                {
            //                    if (bitmap != null)
            //                        bitmap.Dispose();
            //                    bitmap = null;
            //                    if (cbitmap != null)
            //                        cbitmap.Dispose();
            //                    cbitmap = null;
            //                    if (pr != null)
            //                    {
            //                        pr.isLock = false;                                }
                               
            //                    this.Dispatcher.Invoke((Action)delegate
            //                    {
            //                        this.DialogResult = false;
            //                        this.Close();
            //                    });
            //                }
            //                finally
            //                {
            //                    if (bitmap != null)
            //                    {
            //                        bitmap.Dispose();
            //                    }
            //                    if (pr != null)
            //                        pr.isLock = false;
            //                }
            //                pr.isLock = false;
            //            }
            //            catch (Exception ex)
            //            {

            //            }
            //            finally
            //            {
            //                if (bitmap != null)
            //                {
            //                    bitmap.Dispose();
            //                }
            //                if (pr != null)
            //                    pr.isLock = false;
            //            }

            //        }
            //    }
            //    catch (Exception al)
            //    {
            //        OwnerLog.Instance.MainLog.Info(pr.isLock + " err " + al.Message);
            //        if (cbitmap != null)
            //            cbitmap.Dispose();
            //        cbitmap = null;

            //        if (capture != null)
            //        {
            //            capture.Stop();
            //            capture.Dispose();
            //        }
            //        if (pr != null)
            //        {
            //            if (!pr.Flag)
            //                pr.Close();
            //            pr = null;
            //        }
            //        this.Dispatcher.Invoke((Action)delegate
            //        {
            //            SysMemory.Instance.Flag = false;
            //            this.DialogResult = false;
            //            this.Close();
            //        }
            //    );
            //    }
            //    finally
            //    {
            //        if (bitmap != null) bitmap.Dispose();
            //        if (mat != null) mat.Dispose();
            //    }
            //}
            //flg = true;
        }
        #endregion

    }

}
