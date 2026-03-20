using Hnbc.Access.BusinessServer;
using Hnbc.DSMain.Common;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.DSMain.ViewsHandle;
using Hnbc.DSMain.Views;
using System.Threading;
using System.Threading.Tasks;
using Hnbc.DSMain.Controls;
using Hnbc.Tools.Logs;

namespace Hnbc.DSMain
{
    /// <summary>
    /// MainView.xaml 的交互逻辑
    /// </summary>
    public partial class MainView : Window, IPlugin
    {
        /// <summary>
        /// 工作区域背景
        /// </summary>
        public Workground WorkGround = new Workground();
        #region Fildes
        //public VideoHelper videoHelper = new VideoHelper();
        private static MainView instance = null;
        public static MainView Instance { get { return instance; } }
        #endregion
        /// <summary>
        /// 权限键值对集合
        /// 键：菜单编号；值：插件对象
        /// </summary>
        private Dictionary<string, object> PermissionsDictionary = new Dictionary<string, object>();
        public MainView()
        {
            InitializeComponent();        
            MessageManager.Register(this);
            this.MaxHeight = SystemParameters.PrimaryScreenHeight;
            instance = this;
            //给打印流水号初始化值
            SysMemory.Instance.PrintNum = 0;
            SysMemory.Instance.FzPrintNum = 0;
            this.Loaded += MainView_Loaded;
            // this.WindowState = WindowState.Maximized;
            this.Width = SystemParameters.WorkArea.Width;
            this.Height = SystemParameters.WorkArea.Height;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WriteBack.Instance.StartThread();//启动回传线程
            //初始化，首界面替换为
            TransItemHome.Content = WorkGround;
         
        }
        private void MainView_Loaded(object sender, RoutedEventArgs e)
        {
            if (ConfigUtil.Instance.IsVision == "1")
            {
                
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    labVer.Content = "软件版本：" + Assembly.GetExecutingAssembly().GetName().Version.ToString();
                    InitializedTime();
                    OnUserLogin();
                    MsgView msg = new MsgView();
                    msg.isUnit = true;
                    msg.msg = "设备正在初始化中，请稍候...";
                    msg.ShowDialog();
                });
            }
           
            else
            {
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    labVer.Content = "软件版本：" + Assembly.GetExecutingAssembly().GetName().Version.ToString();
                    InitializedTime();
                    OnUserLogin();

                });
            }
            
           
           

        }
        /// <summary>
        /// 加载任务栏显示的药材位置信息
        /// </summary>
        /// <param name="message"></param>
        public void LoadTaskBar(string message)
        {
            this.Dispatcher.BeginInvoke((Action)delegate { labCmd.Content = message; });
        }
        /// <summary>
        /// 用户登录
        /// </summary>
        public void OnUserLogin()
        {
            //ILogin login = new LoginView(this);
            ILogin login = null;
            if (ConfigUtil.Instance.IsCaptureLogin)
            {
                login = new LogView(this);

            }
            else
            {
                login = new LoginView(this);
            }
            //登录成功
            if (login.ShowDialog() == true)
            {
                //登录失败
                //if (login.DialogResultEx == true)
                //{
                    if (OwnerUser.Instance.CurrentLoginUser != null)
                    {
                        //该判断是为了，登录成功之后，背景图片换为PNG为无字体的背景图片
                        //ImageBrush b = new ImageBrush();
                        //b.ImageSource = new BitmapImage(new Uri("pack://application:,,,/Resources/Img/loginTile.png"));
                        //b.Stretch = Stretch.Fill;
                        //gridCenter.Background = b;
                        //开始录像
                        // videoHelper.Start();
                        //判断亮灯
                        LoadContionState();
                        labMainLogo.Content = OwnerUser.Instance.SysOrganization.OrganizationName;
                        string weldoule = string.Format("欢迎[ {0}、{1} ]使用海川智能全自动贴签系统", OwnerUser.Instance.CurrentLoginUser.EmployeeName, OwnerUser.Instance.CurrentLoginUserII.EmployeeName);
                        string welsinge = string.Format("欢迎[ {0} ]使用海川智能全自动贴签系统", OwnerUser.Instance.CurrentLoginUser.EmployeeName);
                        labUserInfo.Content = ConfigUtil.Instance.IsDoubleLock == true ? weldoule : welsinge;
                        SysMemory.Instance.curQueue.Clear();
                    }
                //}
            }
        }
        public void AddWrapanlChildren(Button btn)
        {
            //菜单加载；如果里面有则不需要添加
            foreach (var item in wrapanl.Children)
            {
                Button b = item as Button;
                if (b.Name == btn.Name)
                {
                    return;
                }
            }
            btn.Click += new RoutedEventHandler(OnButtonClick);
            wrapanl.Children.Add(btn);
        }
        /// <summary>
        /// 点击界面调整界面
        /// </summary>
        /// <param name="selectedItem">选择菜单</param>
        private void OnButtonClick(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            MSysFramRoleMenu menu = btn.Tag as MSysFramRoleMenu;
           
         
            //如果打开过选择颜色
            foreach (var item in wrapanl.Children)
            {
                Button bttemp = item as Button;
                if (bttemp.Tag != btn.Tag)
                    bttemp.Background = Brushes.Transparent;
                else
                    bttemp.Background = Brushes.CornflowerBlue;
            }
            if (menu == null) { return; }
            IPlugin plugin = null;
            ////权限键值对集合中存在
            if (PermissionsDictionary.ContainsKey(menu.MenuID))
            {
                object myObj = PermissionsDictionary[menu.MenuID];
                plugin = myObj as IPlugin;
                if (plugin == null) return;
                //如果集合中存在，直接赋值
                TransItemHome.Content = plugin;
                //然后刷新
                plugin.Refresh();
            }
            else
            {
                if (menu.LinkURL == "") { MessageBox.Show("插件配置错误!联系管理员或研发人员!"); return; }
                string namespaceStr = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Namespace;
                menu.LinkURL = namespaceStr + "." + menu.LinkURL;
                object myObj = Assembly.GetExecutingAssembly().CreateInstance(menu.LinkURL, false);
                //添加集合
                PermissionsDictionary.Add(menu.MenuID, myObj);
                plugin = myObj as IPlugin;
                //创建上下文资源
                plugin.ParentContainer = ContainerStandard.CreateContainer(TransItemHome, this, plugin, menu, OnButtonClick);
                //主界面显示
                TransItemHome.Content = plugin;
                //初始化数据，可以采用异步
                plugin.Initialize();
            }
            
        }
        /// <summary>
        /// 初始化系统时间
        /// </summary>
        private void InitializedTime()
        {
            DispatcherTimer sysTimer = new DispatcherTimer();
            sysTimer.Interval = new TimeSpan(0, 0, 1);
            sysTimer.Tick += OnGetSysTimeTick;
            sysTimer.Start();
        }
        /// <summary>
        /// 定时器事件
        /// </summary>
        void OnGetSysTimeTick(object sender, EventArgs e)
        {
            lblTime.Content = DateTime.Now.ToString();
            //在这个定时器中判断一下,自动注销的问题
            //获取电脑没有操作的时间
            long second = SysHcgMain.GetIdleTick();
            //5分钟（300）不操作电脑，则自动注销
            if (second / 1000 >= 140000)
            {
                if (wrapanl.Children.Count > 0)
                {
                    MessageForm mf = new MessageForm();
                    mf.ShowDialog();
                    if (mf.IsCancle == true)
                    {
                        //直接调用 注销按钮
                        BtnCancel_Click(null, null);
                    }
                }
            }
        }
        public void LoadContionState()
        {
            if (SerialAgrMian.Instance.IsOpen)
            {
                EllipsePort.Fill = new SolidColorBrush(Colors.Green);
                EllipsePort.ToolTip = "串口已打开";
            }
            else
            {
                EllipsePort.Fill = new SolidColorBrush(Colors.Red);
                EllipsePort.ToolTip = "串口未打开";
            }
            if (OwnerUser.Instance.CurrentMachine != null)
            {
                EllipseDB.Fill = new SolidColorBrush(Colors.Green);
                EllipseDB.ToolTip = "数据库已连接";
            }
            else
            {
                EllipseDB.Fill = new SolidColorBrush(Colors.Red);
                EllipseDB.ToolTip = "数据库连接异常";
            }
        }
        /// <summary>
        /// 退出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnColse_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult Result = MessageBox.Show("您确认要退出该系统吗，请确认贴签是否完毕?", "退出提示", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (Result == MessageBoxResult.OK)
            { // 发送结束消息，系统关闭需要根据自己需求关闭
              //  Environment.Exit(0);

                Hnbc.DSMain.Views.OCRVision.CameraTriggetGanage.Instance.StopGrab();
                //果断暴力 结束进程
                System.Diagnostics.Process process = System.Diagnostics.Process.GetProcessById(System.Diagnostics.Process.GetCurrentProcess().Id);
                process.Kill();
            }
        }
        /// <summary>
        /// 注销
        /// </summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            //因为登录用，所以必须清空该项
            OwnerUser.Instance.UserLoginTempI = null;
            OwnerUser.Instance.UserLoginTempII = null;
            // OwnerUser.Instance.CurrentLoginUser = null;
            //OwnerUser.Instance.CurrentLoginUserII = null;
            // metroTabControl.Items.Clear();
            //注意首页不能删除 ,所以索引从1开始
            wrapanl.Children.Clear();
            OwnerUser.Instance.SysListRoleMenus.Clear();
            TransItemHome.Content = WorkGround;
            labUserInfo.Content = "欢迎使用海川智能全自动贴签系统";
            //清理内存
            SysHcgMain.ClearMemory();
            foreach (IPlugin plugin in PermissionsDictionary.Values)
            {
                plugin.Destory();
            }
            //关闭所有的子窗体，防止用户停留在某个子窗体无任何操作，注销之后子窗体还停留在界面上
            foreach (Window wf in Application.Current.Windows)
            {
                //除了主窗体，其他的都关闭
                if (wf != this)
                    wf.Close();
            }
        }
        #region IP接口实现内容，主要用于接收消息
        public ContainerStandard ParentContainer { set; get; }
        public void Initialize() { }
        public void Refresh() { }
        public void Stop() { }
        public void Destory() { }
        public void ReviceMessage(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null)
        {
        }
        public string GetName()
        {
            return this.ToString();
        }
        #endregion
        private void Viewbox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (wrapanl.Children.Count == 0)
            {
                OnUserLogin();
            }
        }
        private void BtnPwd_Click(object sender, RoutedEventArgs e)
        {
            if (OwnerUser.Instance.UserLoginTempI != null)
            {
                MSysFramRoleMenu menu = new MSysFramRoleMenu() { LinkURL = "PwdSetPlugin", MenuID = "3016", MenuName = "密码设置" };
                if (PermissionsDictionary.ContainsKey(menu.MenuID))
                {
                    object myObj = PermissionsDictionary[menu.MenuID];
                    IPlugin plugin = myObj as IPlugin;
                    if (plugin == null) return;

                    //如果集合中存在，直接赋值
                    TransItemHome.Content = plugin;
                    //然后刷新
                    plugin.Refresh();
                }
                else
                {
                    IPlugin plugin = new PwdSetPlugin();

                    PermissionsDictionary.Add(menu.MenuID, plugin);
                    //创建上下文资源
                    plugin.ParentContainer = ContainerStandard.CreateContainer(TransItemHome, this, plugin, menu, OnButtonClick);
                    //主界面显示
                    TransItemHome.Content = plugin;
                    //初始化数据，可以采用异步
                    plugin.Initialize();
                }

            }
        }
    }
}
