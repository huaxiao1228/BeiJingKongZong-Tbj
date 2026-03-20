using Hnbc.Access.BusinessServer;
using Hnbc.Access.BusinessServer.DS;
using Hnbc.DSMain.Common;
using Hnbc.DSMain.Controls;
using Hnbc.DSMain.GroupModel;
using Hnbc.DSMain.ViewsHandle;
using Hnbc.Models;
using Hnbc.Models.DS;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Analy;
using Hnbc.Tools.Logs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
namespace Hnbc.DSMain.Views
{
    /// <summary>
    /// LabelBagsByMenstruum.xaml 的交互逻辑
    /// </summary>
    public partial class LabelBagsByMenstruum : UserControl, IPlugin
    {
        #region 定义变量
        /// <summary>
        /// 数据库业务层
        /// </summary>
        private DsPrescriptionDetailBusiness _dsPrescriptionDetailBusiness = new DsPrescriptionDetailBusiness();
        private MSysDictionaryBusiness _msysDictionaryBusiness = new MSysDictionaryBusiness();
        private DsPrintSerialNumBusiness _dsPrintSerialNumBusiness = new DsPrintSerialNumBusiness();
        private DsRecordBusiness _dsRecordBusiness = new DsRecordBusiness();
     
        /// <summary>
        /// 当前选择的主药ID
        /// </summary>
        public LabelBagsByMenstruum()
        {
            InitializeComponent();
            this.Width = SystemParameters.PrimaryScreenWidth;
            this.Height = SystemParameters.PrimaryScreenHeight - 120;
            this.txtSDate.Value = TimeUtil.GetDateBegin(System.DateTime.Now);
            this.txtEDate.Value = TimeUtil.GetDateEnd(System.DateTime.Now.AddDays(1));
            //界面启动后加载数据
            this.Loaded += LabelBagsPlugin_Loaded;
            if (ConfigUtil.Instance.IsVision == "1")
            {
                //启动线程
                StartThread();
            }
            
        }
        Thread vsThread = null;
        public void StartThread()
        {
            vsThread = new Thread(SysMemory.Instance.vh.InitVision) { IsBackground = true };
            vsThread.Start();
        }
        public DateTime StartTime { set; get; }
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 当前打印序号
        /// </summary>
        private string _currentPrintSerial = string.Empty;
        /// <summary>
        /// 当前打印序号对象
        /// </summary>
        DsPrintSerialNum _dsPrintSerial = new DsPrintSerialNum();
        void LabelBagsPlugin_Loaded(object sender, RoutedEventArgs e)
        {
            _dsPrintSerial = _dsPrintSerialNumBusiness.GetPrintSerialNumByMachineId(OwnerUser.Instance.CurrentMachine.MachineID);
            if (_dsPrintSerial.RefreshTime.Day == DateTime.Now.Day)
            {
                _currentPrintSerial = _dsPrintSerial.PrintNum;
            }
            else
            {
                _dsPrintSerial.RefreshTime = DateTime.Now;
                _dsPrintSerial.PrintNum = ConfigUtil.Instance.PrintSerial;
                _currentPrintSerial = _dsPrintSerial.PrintNum;
                _dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
            }
            //贴标完成事件
            LabelQueueProc.Instance.OnBatchCompleteArgs = OnBatchCompleteArgs;
            //贴标中事件
            LabelQueueProc.Instance.OnBatchLabelingArgs = OnBatchLabelingArgs;
            //语音提示事件
            LabelQueueProc.Instance.OnOrgCateGoryChange = OnOrgCateGoryChange;
            //换主药，进行提示
            LabelQueueProc.Instance.OnMainDrugChange = OnMainDrugChange;
            //识别NG
            LabelQueueProc.Instance.OnBatchNGArgs = OnBatchNGArgs;

        }
      
        #endregion
        #region <<Properties>>
        ///// <summary>
        ///// 当前已选择药理分类
        ///// </summary>
        //private string[] _currentPharmacology;
        private List<MSysDictionary> _currentSelectPharmacology = new List<MSysDictionary>();
        /// <summary>
        /// 当前批次选择
        /// </summary>
        private string[] _currentBatchNo;
        private List<string> _currentSelectBatchNo = new List<string>();
        /// <summary>
        /// 当前科室选择
        /// </summary>
        private string[] _currentOrgCateGory;
        private List<MSysOrganization> _selectedOrgCateGory = new List<MSysOrganization>();
        public string categoryId = string.Empty;

        /// <summary>
        /// 当前处方详情信息
        /// </summary>
        private List<DsPrescriptionDetail> _currentPrescriptionDetail = new List<DsPrescriptionDetail>();
        //当前汇总主药溶媒信息
        private List<MenstruumGroup> CurrentMenstruumGroup = null;
        //主药数量list
        List<MainDrugGroupCount> mainDrugCountList = new List<MainDrugGroupCount>();
        /// <summary>
        /// 当前分组完成数据
        /// </summary>
        private Dictionary<MenstruumGroup, List<DsPrescriptionDetail>> _currentGroupDsPrescriptionDetail = new Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>();
        #endregion
        #region IPlugin 成员
        public ContainerStandard ParentContainer { get; set; }
        public void Refresh() { }
        public void Stop() { }
        public void Destory() { }
        public void ReviceMessage(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null) { }
        public string GetName() { return this.ToString(); }
        public string startTime = string.Empty;
        public string endTime = string.Empty;
        public string batchName = string.Empty;
        public void Initialize()
        {
            double WidthCoefficient = 0.5;
            gridLeft.Width = new GridLength(SystemParameters.WorkArea.Width * WidthCoefficient);
            //药理分类字典信息
            //List<MSysDictionary> temp = _msysDictionaryBusiness.GetMSysDictionaryDatas("YLFL");
            
           //this.cbBatchID.ItemsSource = SysMemory.Instance.ListDsBatchSetting;
            //科室
            /*List<MSysOrganization> OrgCateGoryList = new MSysUserFramBusiness().GetALLSysOrganization().Where(p => Convert.ToInt32(p.ParentID) > 0).ToList();
            MSysOrganization orgModel = new MSysOrganization();
            orgModel.OrganizationName = "全部";
            OrgCateGoryList.Insert(0, orgModel);
           // this.cbOrgCateGory.ItemsSource = OrgCateGoryList;*/
            DateTime dateTemp = TimeUtil.GetTodayBegin();
            if (!string.IsNullOrWhiteSpace(this.txtSDate.Text))
                dateTemp = (DateTime)txtSDate.Value;
            //List<MSysOrganization> OrgCateGoryList = new MSysUserFramBusiness().GetPresOrganization(dateTemp);

            //this.cbOrgCateGory.ItemsSource = OrgCateGoryList;
            //贴标完成事件
            LabelQueueProc.Instance.OnBatchCompleteArgs = OnBatchCompleteArgs;
            //贴标中事件
            LabelQueueProc.Instance.OnBatchLabelingArgs = OnBatchLabelingArgs;
            //语音提示事件
            LabelQueueProc.Instance.OnOrgCateGoryChange = OnOrgCateGoryChange;
            //换主药，进行提示
            LabelQueueProc.Instance.OnMainDrugChange = OnMainDrugChange;
            this._currentBatchNo = new string[SysMemory.Instance.ListDsBatchSetting.Count];
            //this._currentPharmacology = new string[temp.Count];
            ////this._currentOrgCateGory = new string[OrgCateGoryList.Count];

            ////药理分类默认勾选
            //for (int i = 0; i < temp.Count; i++)
            //{
            //    this._currentSelectPharmacology.Add(temp[i]);
            //    this.cbPharmacology.Text += temp[i].DictionaryValue + ",";
            //    this._currentPharmacology[i] = temp[i].DictionaryKey;
            //}
            ////批次默认勾选
            //for (int i = 0; i < SysMemory.Instance.ListDsBatchSetting.Count; i++)
            //{
            //    _currentSelectBatchNo.Add(SysMemory.Instance.ListDsBatchSetting[i].ScheduleName);
            //}
            //科室默认勾选
            //for (int i = 0; i < OrgCateGoryList.Count; i++)
            //{
            //    this._selectedOrgCateGory.Add(OrgCateGoryList[i]);
            //    //this.cbOrgCateGory.Text += OrgCateGoryList[i].OrganizationName + ",";
            //    this._currentOrgCateGory[i] = OrgCateGoryList[i].OrganizationID;
            //}
            cbBatchID_DropDownClosed(null, null);
            //初始化定时器
            InitializeTimer();
        }
        #endregion
        #region 初始化定时器
        void InitializeTimer()
        {
            DispatcherTimer stopBeltTimer = new DispatcherTimer() { Interval = new TimeSpan(0, 0, 5) /*每隔5s检测一下*/ };
            stopBeltTimer.Tick += StopBelt;
            stopBeltTimer.Start();
        }
        //停掉传送带
        void StopBelt(object sender, EventArgs e)
        {
            //未进行任何时间赋值时，ReceiveInfoTime.Year的值是1；
            if (SysMemory.Instance.ReceiveInfoTime.Year != 1)
            {
                TimeSpan span = DateTime.Now - SysMemory.Instance.ReceiveInfoTime;
                //如果时间大于 20s ，就将传送带给停掉；避免串口接收处的停止
                if (span.TotalSeconds > 20)
                {
                    this.Dispatcher.BeginInvoke((Action)delegate
                    {
                        this.btnAutoLabeling.Tag = "1";
                        this.btnAutoLabeling.Content = "自动贴签";
                    });
                    if (LabelQueueProc.Instance.QueueCount > 0)
                    {
                        LabelQueueProc.Instance.ClearQueue();
                    }
                    //等待下压一下出来
                    //Thread.Sleep(ConfigUtil.Instance.StopTime);
                    byte[] buff = FactoryCommand.StopCmd();
                    SerialAgrMian.Instance.AddSendQueue(buff);
                    //重新赋初始值
                    SysMemory.Instance.ReceiveInfoTime = default(DateTime);
                }
            }
        }
        #endregion
        #region  查询溶媒
        public static Bitmap LoadImageAsBitmap(string imagePath)
        {
            // 使用Image.FromFile方法加载图像
            System.Drawing.Image image = System.Drawing.Image.FromFile(imagePath);
            // 将Image对象转换为Bitmap对象
            Bitmap bitmap = new Bitmap(image);
            return bitmap;
        }
        /// <summary>
        /// 取源图像R通道数据，并转化为8位灰度图像。
        /// </summary>
        /// <param name="original"> 源图像。 </param>
        /// <returns> 8位灰度图像。 </returns>
        public static Bitmap RgbToR8(Bitmap original)
        {
            if (original != null)
            {
                // 将源图像内存区域锁定
                Rectangle rect = new Rectangle(0, 0, original.Width, original.Height);
                BitmapData bmpData = original.LockBits(rect, ImageLockMode.ReadOnly,
                        PixelFormat.Format24bppRgb);

                // 获取图像参数
                int width = bmpData.Width;
                int height = bmpData.Height;
                int stride = bmpData.Stride;  // 扫描线的宽度,比实际图片要大
                int offset = stride - width * 3;  // 显示宽度与扫描线宽度的间隙
                IntPtr ptr = bmpData.Scan0;   // 获取bmpData的内存起始位置的指针                
                int scanBytesLength = stride * height;  // 用stride宽度，表示这是内存区域的大小

                // 分别设置两个位置指针，指向源数组和目标数组
                int posScan = 0, posDst = 0;
                byte[] rgbValues = new byte[scanBytesLength];  // 为目标数组分配内存
                System.Runtime.InteropServices.Marshal.Copy(ptr, rgbValues, 0, scanBytesLength);  // 将图像数据拷贝到rgbValues中
                // 分配灰度数组
                byte[] grayValues = new byte[width * height]; // 不含未用空间。
                // 计算灰度数组

                byte blue, green, red;



                for (int i = 0; i < height; i++)
                {
                    for (int j = 0; j < width; j++)
                    {

                        blue = rgbValues[posScan];
                        green = rgbValues[posScan + 1];
                        red = rgbValues[posScan + 2];
                        grayValues[posDst] = red;
                        posScan += 3;
                        posDst++;

                    }
                    // 跳过图像数据每行未用空间的字节，length = stride - width * bytePerPixel
                    posScan += offset;
                }

                // 内存解锁
                System.Runtime.InteropServices.Marshal.Copy(rgbValues, 0, ptr, scanBytesLength);
                original.UnlockBits(bmpData);  // 解锁内存区域

                // 构建8位灰度位图
                Bitmap retBitmap = BuiltGrayBitmap(grayValues, width, height);
                return retBitmap;
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// 用灰度数组新建一个8位灰度图像。
        /// </summary>
        /// <param name="rawValues"> 灰度数组(length = width * height)。 </param>
        /// <param name="width"> 图像宽度。 </param>
        /// <param name="height"> 图像高度。 </param>
        /// <returns> 新建的8位灰度位图。 </returns>
        private static Bitmap BuiltGrayBitmap(byte[] rawValues, int width, int height)
        {
            // 新建一个8位灰度位图，并锁定内存区域操作
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
            System.Drawing.Imaging.BitmapData bmpData = bitmap.LockBits(new Rectangle(0, 0, width, height),
                 ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);

            // 计算图像参数
            int offset = bmpData.Stride - bmpData.Width;        // 计算每行未用空间字节数
            IntPtr ptr = bmpData.Scan0;                         // 获取首地址
            int scanBytes = bmpData.Stride * bmpData.Height;    // 图像字节数 = 扫描字节数 * 高度
            byte[] grayValues = new byte[scanBytes];            // 为图像数据分配内存

            // 为图像数据赋值
            int posSrc = 0, posScan = 0;                        // rawValues和grayValues的索引
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    grayValues[posScan++] = rawValues[posSrc++];
                }
                // 跳过图像数据每行未用空间的字节，length = stride - width * bytePerPixel
                posScan += offset;
            }

            // 内存解锁
            System.Runtime.InteropServices.Marshal.Copy(grayValues, 0, ptr, scanBytes);
            bitmap.UnlockBits(bmpData);  // 解锁内存区域

            // 修改生成位图的索引表，从伪彩修改为灰度
            System.Drawing.Imaging.ColorPalette palette;
            // 获取一个Format8bppIndexed格式图像的Palette对象
            using (Bitmap bmp = new Bitmap(1, 1, PixelFormat.Format8bppIndexed))
            {
                palette = bmp.Palette;
            }
            for (int i = 0; i < 256; i++)
            {
                palette.Entries[i] = System.Drawing.Color.FromArgb(i, i, i);
            }
            // 修改生成位图的索引表
            bitmap.Palette = palette;

            return bitmap;
        }
        public void SaveScaledImage(byte[] imageData, string filename, int maxWidth, int maxHeight)
        {
            using (var ms = new MemoryStream(imageData))
            {
                using (System.Drawing.Image image = System.Drawing.Image.FromStream(ms))
                {
                    int width = image.Width;
                    int height = image.Height;

                    // 计算缩放比例
                    float ratio = Math.Min((float)maxWidth / width, (float)maxHeight / height);
                    if (ratio < 1)
                    {
                        width = (int)(width * ratio);
                        height = (int)(height * ratio);

                        // 创建缩放后的图片
                        using (Bitmap scaledImage = new Bitmap(width, height))
                        {
                            using (Graphics graphics = Graphics.FromImage(scaledImage))
                            {
                                graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                                graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                                using (var attributes = new ImageAttributes())
                                {
                                    attributes.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipXY);
                                    Rectangle rect = new Rectangle(0, 0, width, height);
                                    graphics.DrawImage(image, rect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);

                                    // 保存缩放后的图片到文件
                                    scaledImage.Save(filename, ImageFormat.Png);
                                }
                            }
                        }
                    }
                    else
                    {
                        // 如果原始图片尺寸小于等于最大尺寸，不缩放直接保存
                        image.Save(filename, ImageFormat.Png);
                    }
                }
            }
        }
        public void saveBmp(DsPrescriptionDetail md)
        {
            // CreateSingleBitImage(70, 70, demo);
            try
            {
                if (!string.IsNullOrEmpty(md.Pharmacist))
                {
                    string path1 = AppDomain.CurrentDomain.BaseDirectory + md.Pharmacist + ".BMP";

                    if (!File.Exists(path1))
                    {
                        string sqlW = string.Format(" and e.EmployeeID='{0}'", md.Pharmacist);
                        List<MSysFramUser> list = new MSysEmployeeBusiness().GetSysFramUsers(sqlW);
                        if (list.Count > 0)
                        {
                            byte[] pcBMPBuffer = list.FirstOrDefault().dzqm;
                            if (null != pcBMPBuffer)
                                SaveScaledImage(pcBMPBuffer, path1, 140, 30);
                            // File.WriteAllBytes(path1, pcBMPBuffer);
                            //Bitmap bmp = RgbToR8(LoadImageAsBitmap(demo));
                            //// Bitmap bmp = CreateBitmap(pcBMPBuffer, 70, 70);
                            //bmp.Save(path1);
                            //bmp.Dispose();
                        }
                    }
                }
                if (!string.IsNullOrEmpty(md.pyr))
                {
                    string path2 = AppDomain.CurrentDomain.BaseDirectory + md.pyr + ".BMP";
                    if (!File.Exists(path2))
                    {
                        string sqlW = string.Format(" and e.EmployeeID='{0}'", md.pyr);
                        List<MSysFramUser> list = new MSysEmployeeBusiness().GetSysFramUsers(sqlW);
                        if (list.Count > 0)
                        {
                            byte[] pcBMPBuffer = list.FirstOrDefault().dzqm;
                            if (null != pcBMPBuffer)
                                SaveScaledImage(pcBMPBuffer, path2, 140, 30);
                        }
                    }
                }
                if (!string.IsNullOrEmpty(md.pyhdr))
                {
                    string path3 = AppDomain.CurrentDomain.BaseDirectory + md.pyhdr + ".bmp";
                    if (!File.Exists(path3))
                    {
                        string sqlW = string.Format(" and e.EmployeeID='{0}'", md.pyhdr);
                        List<MSysFramUser> list = new MSysEmployeeBusiness().GetSysFramUsers(sqlW);
                        if (list.Count > 0)
                        {
                            byte[] pcBMPBuffer = list.FirstOrDefault().dzqm;
                            if (null != pcBMPBuffer)
                                SaveScaledImage(pcBMPBuffer, path3, 140, 30);

                        }
                    }
                }
                if (!string.IsNullOrEmpty(md.cpr))
                {
                    string path4 = AppDomain.CurrentDomain.BaseDirectory + md.cpr + ".bmp";
                    if (!File.Exists(path4))
                    {
                        string sqlW = string.Format(" and e.EmployeeID='{0}'", md.cpr);
                        List<MSysFramUser> list = new MSysEmployeeBusiness().GetSysFramUsers(sqlW);
                        if (list.Count > 0)
                        {
                            byte[] pcBMPBuffer = list.FirstOrDefault().dzqm;
                            if (null != pcBMPBuffer)
                                SaveScaledImage(pcBMPBuffer, path4, 140, 30);
                        }
                    }
                }
                if (!string.IsNullOrEmpty(md.fhr))
                {
                    string path5 = AppDomain.CurrentDomain.BaseDirectory + md.fhr + ".bmp";
                    if (!File.Exists(path5))
                    {
                        string sqlW = string.Format(" and e.EmployeeID='{0}'", md.fhr);
                        List<MSysFramUser> list = new MSysEmployeeBusiness().GetSysFramUsers(sqlW);
                        if (list.Count > 0)
                        {
                            byte[] pcBMPBuffer = list.FirstOrDefault().dzqm;
                            if (null != pcBMPBuffer)
                                SaveScaledImage(pcBMPBuffer, path5, 140, 30);
                        }
                    }
                }
                if (!string.IsNullOrEmpty(md.Doctor))
                {
                    string path6 = AppDomain.CurrentDomain.BaseDirectory + md.Doctor + ".bmp";
                    if (!File.Exists(path6))
                    {
                        List<MSysDoctor> list = new MSysEmployeeBusiness().GetMSysDoctorList(md.Doctor);
                        if (list.Count > 0)
                        {
                            byte[] pcBMPBuffer = list.FirstOrDefault().dzqm;
                            if (null != pcBMPBuffer)
                                SaveScaledImage(pcBMPBuffer, path6, 140, 30);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }

        }

        /// <summary>
        /// 下拉框关闭时触发TEXT显示名称
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbBatchID_DropDownClosed(object sender, EventArgs e)
        {
            this._currentBatchNo = new string[_currentSelectBatchNo.Count];
            this.cbBatchID.Text = string.Empty;
            batchName = "";
            int i = 0;
            foreach (string item in _currentSelectBatchNo)
            {
                this.cbBatchID.Text += item + ",";
                batchName += string.Format("'{0}',", item);
                _currentBatchNo[i] = item;
                i++;
            }
            if (batchName.Length > 0)
                batchName = batchName.Remove(batchName.Length - 1);
            //如果选了全部，就用全部，这样可以让选了全部和部分批次时，查询到所有数据
            if (batchName.Contains("全部"))
            {
                this.cbBatchID.Text = "全部";
                batchName = "全部";
            }
            ////如果选了全部
            //if (batchName.Contains("全部"))
            //{
            //    _currentSelectBatchNo = new List<string>();
            //    for (int j = 0; j < SysMemory.Instance.ListDsBatchSetting.Count; j++)
            //    {
            //        _currentSelectBatchNo.Add(SysMemory.Instance.ListDsBatchSetting[j].ScheduleName);
            //    }
            //}
        }

        /// <summary>
        /// 病理分析
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbPharmacology_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox cbs = sender as CheckBox;
            MSysDictionary temp = cbs.Tag as MSysDictionary;
            if (cbs.IsChecked == true)
            {
                if (_currentSelectPharmacology.FirstOrDefault(p => p.DictionaryKey == temp.DictionaryKey) == null)
                {
                    _currentSelectPharmacology.Add(temp);
                }
            }
            else if (cbs.IsChecked == false)
            {
                MSysDictionary model = _currentSelectPharmacology.FirstOrDefault(p => p.DictionaryKey == temp.DictionaryKey);
                if (model != null)
                {
                    _currentSelectPharmacology.Remove(model);
                }
            }
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            //CheckInput();
            if (!string.IsNullOrWhiteSpace(this.txtSDate.Text))
                startTime = ((DateTime)txtSDate.Value).ToString("yyyy-MM-dd HH:mm:ss");
            else
                startTime = TimeUtil.GetTodayBegin().ToString("yyyy-MM-dd HH:mm:ss");
            //没选时间，默认当天时间
            if (!string.IsNullOrWhiteSpace(this.txtEDate.Text))
                endTime = ((DateTime)txtEDate.Value).ToString("yyyy-MM-dd HH:mm:ss");
            else
                endTime = TimeUtil.GetTodayEnd().ToString("yyyy-MM-dd HH:mm:ss");
            //if (_currentSelectBatchNo.Count == 0)
            //{
            //    MessageBox.Show("请选择批次再进行查询！");
            //    return;
            //}
            //if (_currentSelectPharmacology.Count == 0)
            //{
            //    MessageBox.Show("请选择药理分类再进行查询！");
            //    return;
            //}
            //if (_selectedOrgCateGory.Count == 0)
            //{
            //    MessageBox.Show("请选择科室再进行查询！");
            //    return;
            //}
            if (string.IsNullOrEmpty(batchName))
            {
                MessageBox.Show("请选择统排单号");
                this.btnSearch.Content = "查询";
                btnSearch.IsEnabled = true;
                return;
            }
            string[] batchs = batchName.Split(',');
            if (batchs.Length > 1)
            {

                MessageBox.Show("只能选择一个统排单号");
                this.btnSearch.Content = "查询";
                btnSearch.IsEnabled = true;
                return;
            }
            _currentPrescriptionDetail = _dsPrescriptionDetailBusiness.GetPrescriptionDetailDatas(startTime, endTime, "0", batchName, categoryId).ToList();
            //赋值贴标数据
            SysMemory.Instance.CurrentDsPrescriptionDetailDatas = _currentPrescriptionDetail;
            //找到所有溶媒信息
            CurrentMenstruumGroup = Search.GetMenstruumGroup(_currentPrescriptionDetail);
            InitIndex();
            //默认选择第一个溶媒
            SelectFirstIndex(0);
        }

        ///// <summary>
        ///// 选择下拉框关闭时，对TEXT赋值
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void cbPharmacology_DropDownClosed(object sender, EventArgs e)
        //{
        //    this.cbPharmacology.Text = string.Empty;
        //    this._currentPharmacology = new string[_currentSelectPharmacology.Count];
        //    int i = 0;
        //    foreach (MSysDictionary item in _currentSelectPharmacology)
        //    {
        //        this.cbPharmacology.Text += item.DictionaryValue + ",";
        //        _currentPharmacology[i] = item.DictionaryKey;
        //        i++;
        //    }
        //}

        /// <summary>
        /// 批号选择
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <summary>
        /// 批号选择
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbBatch_Checked(object sender, RoutedEventArgs e)
        {
            int i = 0;
            CheckBox cbs = sender as CheckBox;
            DsPrescriptionDetail temp = cbs.Tag as DsPrescriptionDetail;
            string DocumentNumber = temp.DocumentNumber;
            if (cbs.IsChecked == true)
            {
                System.Threading.Tasks.Task.Factory.StartNew(() =>
                {
                    bool isUsed = _dsPrescriptionDetailBusiness.getIsUsed(StartTime.ToString(), ConfigUtil.Instance.MachineNo, DocumentNumber);
                    if (isUsed)
                    {
                        if (!_currentSelectBatchNo.Contains(temp.DocumentNumber))
                        {
                            _currentSelectBatchNo.Add(temp.DocumentNumber);
                            _dsPrescriptionDetailBusiness.Update(ConfigUtil.Instance.MachineNo, DocumentNumber);
                        }
                    }
                    else
                    {
                        Dispatcher.Invoke((Action)delegate
                        {
                            MsgView msg = new MsgView();
                            msg.msg = "该单据号正在贴签中...";
                            msg.ShowDialog();
                            //cbs.IsChecked = false;
                            btnRefresh_Click(null, null);
                        });
                    }
                });
            }
            else if (cbs.IsChecked == false)
            {
                System.Threading.Tasks.Task.Factory.StartNew(() =>
                {
                    if (_currentSelectBatchNo.Contains(temp.DocumentNumber))
                    {
                        _currentSelectBatchNo.Remove(temp.DocumentNumber);
                        _dsPrescriptionDetailBusiness.Update("", DocumentNumber);
                    }

                });

            }
        }

        //初始化界面内存中溶媒对应索引
        void InitIndex()
        {
            listWrapPanel.Items.Clear();
            SysMemory.Instance.MenoryMenstruum.Clear();
            //每个溶媒的排序索引
            int index = 0;
            foreach (var item in CurrentMenstruumGroup)
            {
                Drawer_dcyh btn = new Drawer_dcyh();
                item.Index = index.ToString();
                btn.SetData(item);
                btn.Width = gridLeft.Width.Value - 60;
                btn.OnClickMenstruumDrawerEventArgs += OnClickMenstruumDrawerEventArgs;
                listWrapPanel.Items.Add(btn);
                SysMemory.Instance.MenoryMenstruum.Add(item.Index, btn);
                index++;
            }
        }
       
        //默认选择第一个溶媒
        public void SelectFirstIndex(int selectIndex)
        {
            if (CurrentMenstruumGroup.Count > 0)
            {
                //溶媒版本点击事件(选择第一个溶媒)         
                MenstruumGroup currentdata = CurrentMenstruumGroup[selectIndex];
                //点击的item
                string thisKey = currentdata.Index;
                //清楚
                foreach (Drawer_dcyh dcyh in SysMemory.Instance.MenoryMenstruum.Values)
                {
                    //遍历所有的溶媒数据
                    string Key = dcyh.menstruumGroup.Index;
                    if (Key != thisKey)
                    {
                        dcyh.ClearColor(); //将颜色重置为原来的颜色
                    }
                    else
                    {
                        dcyh.PaintColor();
                    }
                }
                SysMemory.Instance.ClickIndex = thisKey;
                //默认选择第一个
                OnClickMenstruumDrawerEventArgs(currentdata);
            }
            else//选择的全部批次都已经贴完以后
            {
                #region 右上文本进行赋值
                txtCurrentryi.Text = "当前搜索溶媒贴完啦~~";
                txtCurrentsumqty.Content = 0;
                txtCurrentendqty.Content = 0;
                txtCurrentbatchyi.Text = "批次:空";
                #endregion
                #region 清空右下
                mainDrugCountList = new List<MainDrugGroupCount>();
                this.dgMainDrugList.ItemsSource = mainDrugCountList;
                #endregion
            }
        }
        //检查输入
        void CheckInput()
        {
            if (!string.IsNullOrWhiteSpace(this.txtSDate.Text))
                startTime = ((DateTime)txtSDate.Value).ToString("yyyy-MM-dd HH:mm:ss");
            else
                startTime = TimeUtil.GetTodayBegin().ToString("yyyy-MM-dd HH:mm:ss");
            //没选时间，默认当天时间
            if (!string.IsNullOrWhiteSpace(this.txtEDate.Text))
                endTime = ((DateTime)txtEDate.Value).ToString("yyyy-MM-dd HH:mm:ss");
            else
                endTime = TimeUtil.GetTodayEnd().ToString("yyyy-MM-dd HH:mm:ss");
            if (_currentSelectBatchNo.Count == 0)
            {
                MessageBox.Show("请选择批次再进行查询！");
                return;
            }
            if (_currentSelectPharmacology.Count == 0)
            {
                MessageBox.Show("请选择药理分类再进行查询！");
                return;
            }
        }
        #endregion
        #region 点击单个溶媒事件
       /* public void OnClickMenstruumDrawerEventArgs(MenstruumGroup model)
        {
            //清空队列
            _currentGroupDsPrescriptionDetail.Clear();
            //根据溶媒找出所有的处方子信息//去掉条件 && p.PrescriptionStatus == "0"
            List<string> listPre = this._currentPrescriptionDetail.Where(p => p.DrugID == model.MenstruumDrugId && p.IsMenstruum == 0 && p.Pharmacology==model.Pharmacology && p.ScheduleID == model.ScheduleId).ToList().Select(t => t.PrescriptionID).ToList();
            //查询所有处方,将已经贴过的处方过滤掉(p.PrescriptionStatus == "0")
            //找到所有的溶媒
            List<DsPrescriptionDetail> MenstruumPre = this._currentPrescriptionDetail.Where(p => p.DrugID == model.MenstruumDrugId && p.IsMenstruum == 0 && p.ScheduleID == model.ScheduleId && p.Pharmacology == model.Pharmacology && p.PrescriptionStatus == "0").ToList();
            List<DsPrescriptionDetail> lstPresc = this._currentPrescriptionDetail.Where(q => q.PrescriptionID.In<string>(MenstruumPre.Select(t => t.PrescriptionID).ToArray())).ToList();
            _currentGroupDsPrescriptionDetail.Add(model, lstPresc);
            //显示
            InitGroupPrescriptionData();
            mainDrugCountList = ClickStickLabel.GetMainDrugList(ref lstPresc, _currentGroupDsPrescriptionDetail.Keys.First());
            ShowSmallScream.SendSmallDisplay(mainDrugCountList, model);
            this.dgMainDrugList.ItemsSource = mainDrugCountList;
        }*/
        public void OnClickMenstruumDrawerEventArgs(MenstruumGroup model)
        {
            //清空队列
            _currentGroupDsPrescriptionDetail.Clear();
            //根据溶媒找出所有的处方子信息//去掉条件 && p.PrescriptionStatus == "0"
            List<string> listPre = this._currentPrescriptionDetail.Where(p => p.DrugID == model.MenstruumDrugId && p.IsMenstruum == 0 && p.ScheduleID == model.ScheduleId).ToList().Select(t => t.PrescriptionID).ToList();
            //查询所有处方,将已经贴过的处方过滤掉(p.PrescriptionStatus == "0")
            //找到所有的溶媒
            List<DsPrescriptionDetail> MenstruumPre = this._currentPrescriptionDetail.Where(p => p.DrugID == model.MenstruumDrugId && p.IsMenstruum == 0 && p.ScheduleID == model.ScheduleId && p.PrescriptionStatus == "0").ToList();
            List<DsPrescriptionDetail> lstPresc = this._currentPrescriptionDetail.Where(q => q.PrescriptionID.In<string>(MenstruumPre.Select(t => t.PrescriptionID).ToArray())).ToList();
            _currentGroupDsPrescriptionDetail.Add(model, lstPresc);
            //显示
            InitGroupPrescriptionData();
            mainDrugCountList = ClickStickLabel.GetMainDrugList(ref lstPresc, _currentGroupDsPrescriptionDetail.Keys.First());
            ShowSmallScream.SendSmallDisplay(mainDrugCountList, model);
            this.dgMainDrugList.ItemsSource = mainDrugCountList;
        }
        //右侧内容动态变化
        void InitGroupPrescriptionData()
        {
            MenstruumGroup nowMenstruumInfo = _currentGroupDsPrescriptionDetail.Keys.First();//当前溶媒信息
            txtCurrentryi.Text = string.Format("{0} {1}", nowMenstruumInfo.MenstruumDrugName, nowMenstruumInfo.MenstruumDrugSpec);
            txtCurrentsumqty.Content = nowMenstruumInfo.TotalCountQty;
            txtCurrentendqty.Content = nowMenstruumInfo.CurrentCountQty;
            txtCurrentbatchyi.Text = "批次:" + nowMenstruumInfo.ScheduleName;
            string temp1 = nowMenstruumInfo.BatchColor.Replace("System.Windows.Media.Color", "");
            txtCurrentbatchyi.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(temp1));
            txtCurrentendqty.Content = nowMenstruumInfo.CurrentCountQty;
            //如果队列不为空，则清空队列；不停传送带，但是需要重新点击自动贴标，保证对列的完备性
            if (LabelQueueProc.Instance.QueueCount > 0)
            {
                LabelQueueProc.Instance.ClearQueue();
            }
            this.btnAutoLabeling.Tag = "1";
            this.btnAutoLabeling.Content = "自动贴签";
        }
        #endregion
        
        #region 选择科室事件
        /// <summary>
        /// 分组选择
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbOrgCateGory_Checked(object sender, RoutedEventArgs e)
        {
           
            CheckBox cbs = sender as CheckBox;
            MSysOrganization temp = cbs.Tag as MSysOrganization;

            //if (cbs.IsChecked == true)
            //{
            //    if (!_selectedOrgCateGory.Contains(temp.OrganizationName))
            //    {
            //        _selectedOrgCateGory.Add(temp.OrganizationName);
            //    }
            //}
            //else if (cbs.IsChecked == false)
            //{
            //    if (_selectedOrgCateGory.Contains(temp.OrganizationName))
            //    {
            //        _selectedOrgCateGory.Remove(temp.OrganizationName);
            //    }
            //}

            if (cbs.IsChecked == true)
            {
                if (_selectedOrgCateGory.FirstOrDefault(p => p.OrganizationID == temp.OrganizationID) == null)
                {
                    _selectedOrgCateGory.Add(temp);
                }
            }
            else if (cbs.IsChecked == false)
            {
                MSysOrganization model = _selectedOrgCateGory.FirstOrDefault(p => p.OrganizationID == temp.OrganizationID);
                if (model != null)
                {
                    _selectedOrgCateGory.Remove(model);
                    //if(model.OrganizationName.Contains("全部"))
                    //{

                    //    _selectedOrgCateGory.Clear();
                    //    foreach (var item in cbOrgCateGory.Items)
                    //    {
                    //        CheckBox ck = item as CheckBox;
                    //        ck.IsChecked = false;
                    //    }
                    //}
                }
            }

        }
        /// <summary>
        /// 下拉框关闭时触发TEXT显示名称
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbOrgCateGory_DropDownClosed(object sender, EventArgs e)
        {
            //this._currentOrgCateGory = new string[_selectedOrgCateGory.Count];
            //this.cbOrgCateGory.Text = string.Empty;
            //categoryId = "";
            //int i = 0;
            //foreach (MSysOrganization item in _selectedOrgCateGory)
            //{
            //    this.cbOrgCateGory.Text += item.OrganizationName + ",";
            //    categoryId += "'" + item.OrganizationID + "',";
            //    _currentOrgCateGory[i] = item.OrganizationID;
            //    i++;
            //}
            ////去掉最后的,
            //if (categoryId.Length > 0)
            //    categoryId = categoryId.Remove(categoryId.Length - 1);

            ////如果选了全部，就用全部
            //if (categoryId.Contains("全部"))
            //{
            //    this.cbOrgCateGory.Text = "全部";
            //    categoryId = "全部";
            //}
            //return;
        }
        #endregion

        #region 选择药理分类
       
        
        #endregion
        #region 点击自动贴标
        private void btnAutoLabeling_Click(object sender, RoutedEventArgs e)
        {
            if (string.Compare(this.btnAutoLabeling.Tag.ToString(), "1") == 0)
            {
                if (_currentGroupDsPrescriptionDetail.Keys.Count > 0)
                {
                    //发送
                    List<DsPrescriptionDetail> tempListPrescription = new List<DsPrescriptionDetail>();
                    HandlePreDetail(ref tempListPrescription);
                    this.btnAutoLabeling.Tag = "0";
                    this.btnAutoLabeling.Content = "停止贴签";
                    if (tempListPrescription.Count > 0)
                    {
                        //发送指令
                        Send.SendStartUpProtocol(tempListPrescription[0].DrugID);
                        ShowSmallScream.ShowScream(_currentGroupDsPrescriptionDetail, CurrentMenstruumGroup, tempListPrescription[0]);
                        //给定时器赋值；若20s后无操作，自动停止
                        SysMemory.Instance.ReceiveInfoTime = DateTime.Now;
                    }
                }
            }
            else
            {
                StopStickLabel();
            }
        }
        void HandlePreDetail(ref List<DsPrescriptionDetail> tempListPrescription)
        {
            //点击开始的时候，将药品名称置为空
            SysMemory.Instance.strOldMainDrug = "";
            //该溶媒所有处方信息（且为没有贴过标的信息）(防止贴过数据以后，点击两次自动贴标按钮)    
            List<DsPrescriptionDetail> listPrescription = _currentGroupDsPrescriptionDetail[_currentGroupDsPrescriptionDetail.Keys.First()].Where(p => p.PrescriptionStatus == "0").OrderBy(x=>x.IsBranch).ThenBy(x=>x.Quality).ToList();
            mainDrugCountList = ClickStickLabel.GetMainDrugList(ref listPrescription, _currentGroupDsPrescriptionDetail.Keys.First());
            this.dgMainDrugList.ItemsSource = mainDrugCountList;
            //主药品数量进行赋值
            foreach (MainDrugGroupCount preInfo in mainDrugCountList)
            {
                //主药品名称赋值
                listPrescription.Where(p => p.MainDrugName == preInfo.MainDrugName).ForEach(t => t.MainDrugCount = preInfo.MenstruumCount);
            }
            //先通过数量排序，再通过名称排序(必须要有名称排序)//.OrderByDescending(t => t.MainDrugCount)//数量排序的话，中间一停，排序可能就变了
            tempListPrescription = listPrescription.Where(p => p.IsMenstruum == 0).OrderBy(t => t.DrugID).ToList();
            //tempListPrescription = listPrescription.Where(p => p.IsMenstruum == 0).OrderBy(t => t.PivasPrintNum).ToList();
            LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas = listPrescription;
            //重新将未贴标处方添加到对列
            foreach (DsPrescriptionDetail item in tempListPrescription)
            {
                LabelQueueProc.Instance.TaskProc(item);
            }
        }
        //发送关闭贴标机指令
        void StopStickLabel()
        {
            Send.SendStopProtocol();
            this.btnAutoLabeling.Tag = "1";
            this.btnAutoLabeling.Content = "自动贴签";
            SysMemory.Instance.ReceiveInfoTime = default(DateTime);//定时器停掉
        }
        #endregion
        #region 返回事件
        /// <summary>
        /// 贴标中
        /// </summary>
        /// <param name="sender"></param>
        private void OnBatchLabelingArgs(object sender)
        {
            try
            {
                DsPrescriptionDetail detail = sender as DsPrescriptionDetail;
                // 拿到溶媒的，然后将 得到该处方信息 更新子信息内存状态，更改为已经贴标
                MenstruumGroup nowMenstruumInfo = _currentGroupDsPrescriptionDetail.Keys.First();
                //将内存状态更新为2//处方id相同，且批次相同，（不然有问题；因为郑州数据中处方id会重复;不需要加批次id，因为前面的分组已经过滤掉不同批次相同处方id的数据了）
                _currentGroupDsPrescriptionDetail[nowMenstruumInfo].Where(p => p.PrescriptionID == detail.PrescriptionID).ForEach(t => t.PrescriptionStatus = "2");
                DsPrescriptionDetail temp = _currentGroupDsPrescriptionDetail[nowMenstruumInfo].FirstOrDefault(p => p.PrescriptionID == detail.PrescriptionID && p.IsMenstruum == 0);
                if (temp == null) return;
                //当前界面数据更新
                //申明一个字典，将数据都传输进队列
                //Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail> dicValue = new Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail>();
                //dicValue.Add(_currentGroupDsPrescriptionDetail, detail);
                detail.PrintUserName = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
              

                if (_dsPrescriptionDetailBusiness.UpdateDsPrescription(detail))
                {
                    nowMenstruumInfo.CurrentCountQty++;
                    ChangeView(nowMenstruumInfo, detail);
                    ////贴标记录
                    //SaveLabelRecord(detail);
                    ////回传
                    //CallBackStatus(detail);
                    WriteBack.Instance.AddQueue(detail);
                }
                ShowSmallScream.ShowScream(_currentGroupDsPrescriptionDetail, CurrentMenstruumGroup, temp);
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }
        //界面更改
        void ChangeView(MenstruumGroup nowMenstruumInfo, DsPrescriptionDetail detail)
        {
            App.Current.Dispatcher.BeginInvoke((Action)(() =>
            {
                this.txtCurrentendqty.Content = nowMenstruumInfo.CurrentCountQty.ToString();
            }));
        }
        //换主药的时候，对其进行切换
        void OnMainDrugChange(object sender)
        {
            DsPrescriptionDetail detail = sender as DsPrescriptionDetail;
            //拿到溶媒的，然后将
            DsPrescriptionDetail temp = _currentGroupDsPrescriptionDetail[_currentGroupDsPrescriptionDetail.Keys.First()].FirstOrDefault(p => p.PrescriptionID == detail.PrescriptionID && p.IsMenstruum == 0);
            bool isChangeDrug = false;
            string oldMainDrugName = SysMemory.Instance.strOldMainDrug;
            CommonMethod.Instance.MentionDrugChange(temp, ref isChangeDrug);
            if (isChangeDrug)
            {
                App.Current.Dispatcher.BeginInvoke((Action)(() =>
                {
                    MainDrugGroupCount mainDrugInfo = mainDrugCountList.FirstOrDefault(t => t.MainDrugName == oldMainDrugName);
                    //打印
                    //SmallPrinterPrint.PrintDrugInfo(mainDrugInfo, _currentGroupDsPrescriptionDetail.Keys.First());
                    mainDrugCountList.Remove(mainDrugInfo);
                    //刷新界面   
                    dgMainDrugList.Items.Refresh();
                    //显示小屏信息
                    ShowSmallScream.SendSmallDisplay(mainDrugCountList, _currentGroupDsPrescriptionDetail.Keys.First());
                }));
            }
        }
        //语音提示医生(只针对于孝感中心医院)
        bool OnOrgCateGoryChange(DsPrescriptionDetail sender, bool isStop)
        {
            DsPrescriptionDetail detail = sender;
            //拿到溶媒的，然后将
            DsPrescriptionDetail temp = _currentGroupDsPrescriptionDetail[_currentGroupDsPrescriptionDetail.Keys.First()].FirstOrDefault(p => p.PrescriptionID == detail.PrescriptionID && p.IsMenstruum == 0);
            CommonMethod.Instance.MentionOrgnizationChange(temp, ref isStop);
            if (isStop)
            {
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    this.btnAutoLabeling.Tag = "1";
                    this.btnAutoLabeling.Content = "自动贴签";
                });
                //等待下压一下出来
                Thread.Sleep(ConfigUtil.Instance.StopTime);
                Send.SendStopProtocol();
            }
            return isStop;
        }
        void OnBatchNGArgs(object sender)
        {
            if (ConfigUtil.Instance.IsShow == "1")
            {
                Send.SendStopProtocol();
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    this.btnAutoLabeling.Tag = "1";
                    this.btnAutoLabeling.Content = "自动贴签";
                    MsgView msg = new MsgView();
                    msg.ShowDialog();
                });
            }
            MainToolUtil.VoiceMessage("溶媒错误！");
        }
        /// <summary>
        /// 本溶媒完成事件
        /// </summary>
        /// <param name="sender"></param>
        private void OnBatchCompleteArgs(object sender)
        {
            try
            {
                ServerLog.Instance.MainLog.Fatal(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, "进入OnBatchCompleteArgs"));

                //获取当前溶媒分组信息
                MenstruumGroup menstrnGroup = _currentGroupDsPrescriptionDetail.Keys.First();
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    this.btnAutoLabeling.Tag = "1";
                    this.btnAutoLabeling.Content = "自动贴签";
                    //删除界面数据
                    IDrawerControl btn = SysMemory.Instance.MenoryMenstruum[menstrnGroup.Index];
                    this.listWrapPanel.Items.Remove(btn);
                    this.listWrapPanel.Items.Refresh();
                });
                //移除溶媒分组数据
                CurrentMenstruumGroup.Remove(CurrentMenstruumGroup.FirstOrDefault(t => t.Index == menstrnGroup.Index));
                //重新赋值索引
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    InitIndex();
                    //如果选择中间，则是该溶媒移除掉以后，下一个溶媒的index还是和这个溶媒一样
                    if (Util.TryInt(SysMemory.Instance.ClickIndex) < CurrentMenstruumGroup.Count)
                        SelectFirstIndex(Util.TryInt(SysMemory.Instance.ClickIndex));
                    else//如果选择的是最后一个溶媒，下一个溶媒就默认是第一个溶媒(Index为0的溶媒)
                        SelectFirstIndex(0);
                });
                //语音播报
                MainToolUtil.VoiceMessage("当前批次溶媒贴签完成， 请 确 认 ！");
                //将全局变量变为空
                SysMemory.Instance.strOldPharmacology = "";
                SysMemory.Instance.strOldOrgCateGory = "";
                SysMemory.Instance.strOldMainDrug = "";
                //等待溶媒出来
                Thread.Sleep(ConfigUtil.Instance.StopTime);
                //完成贴标
                Send.SendStopProtocol();
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }

        /// <summary>
        /// 数据回传-弃用(同步回传时，如果回传失败，会影响下一条贴标)
        /// </summary>
        /// <param name="pre"></param>
        //private void CallBackStatus(DsPrescriptionDetail pre)
        //{
        //    PrescriptionCallBack pcallBack = new PrescriptionCallBack();
        //    switch (Config.Instance.HospitalType)
        //    {
        //        case HospitalType.XuChang:
        //            var pUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
        //            var pPreId = pre.Extended1;
        //            var errorno = 0;
        //            var erromsg = "";
        //            pcallBack.CheckPreCALLMsSql(pPreId, pUserId, 5, out errorno, out erromsg);
        //            break;
        //        //昆明儿童医院
        //        case HospitalType.KunMinErtong:
        //            string UserGH = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
        //            string RQ = pre.RefreshTime;//Convert.ToDateTime(pre.FinishTime).ToString("yyyy-mm-dd");//pre.FinishTime;
        //            string CurKeShiBH = pre.OrganizationID;
        //            string CurPiCiS = pre.ScheduleID;
        //            string HisBarCode = pre.LabelBarCode;
        //            string Result = pcallBack.CheckPre(UserGH, RQ, CurKeShiBH, CurPiCiS, HisBarCode);
        //            string plog = string.Format("回传：{0} {1}", pre.LabelBarCode, Result);
        //            ServerLog.Instance.MainLog.Info(plog);
        //            break;
        //        //顺德
        //        case HospitalType.ShunDe:
        //            string Result2;
        //            string Msg;
        //            string BarCode = pre.LabelBarCode;
        //            string PrintUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
        //            pcallBack.CheckPre(BarCode, PrintUserId, out Result2, out Msg);
        //            string message = string.Format("回传：{0} {1}", pre.LabelBarCode, Result2);
        //            ServerLog.Instance.MainLog.Info(message + Msg);
        //            break;
        //        case HospitalType.Default:
        //            break;
        //    }
        //}

        /// <summary>
        /// 保存贴标记录
        /// </summary>
        /// <param name="detail"></param>
        private void SaveLabelRecord(DsPrescriptionDetail detail)
        {
            DsRecord record = new DsRecord();
            record.RecordID = Guid.NewGuid().ToString("N");
            record.OpUserID = OwnerUser.Instance.CurrentLoginUser.UserID;
            record.LabelID = detail.PrescriptionID;
            record.LabelState = detail.PrescriptionStatus;
            record.CreateTime = DateTime.Now;
            record.DrugID = detail.DrugID;
            record.PrescriptionID = detail.PrescriptionID;
            record.BatchName = detail.ScheduleName;
            record.PrintNum = detail.PrintNum.ToString();
            _dsRecordBusiness.AddRecord(record);
            ServerLog.Instance.MainLog.Info(string.Format("保存贴标记录：{0}；结果：{1}", detail.PrescriptionID, detail.PrescriptionStatus));
        }
        #endregion

        private void txtSDate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            StartTime = Convert.ToDateTime(e.NewValue);
            cbBatchID.ItemsSource = _dsPrescriptionDetailBusiness.getNums(StartTime.ToString(), EndTime.ToString(), ConfigUtil.Instance.MachineNo);

            cbBatchID.Items.Refresh();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.cbBatchID.Text = "";
                batchName = "";
                _currentSelectBatchNo.Clear();
                List<DsPrescriptionDetail> tpNums = _dsPrescriptionDetailBusiness.getNums(StartTime.ToString(), EndTime.ToString(), ConfigUtil.Instance.MachineNo).ToList();
                this.cbBatchID.ItemsSource = tpNums;
                this.cbBatchID.Items.Refresh();
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Info("btnRefresh_Click:" + ex.Message.ToString());
            }

        }

        private void txtEDate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            EndTime = Convert.ToDateTime(e.NewValue);
            cbBatchID.ItemsSource = _dsPrescriptionDetailBusiness.getNums(StartTime.ToString(), EndTime.ToString(), ConfigUtil.Instance.MachineNo);

            cbBatchID.Items.Refresh();
        }
    }
}
