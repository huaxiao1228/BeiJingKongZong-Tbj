using Hnbc.Access.BusinessServer;
using Hnbc.Access.BusinessServer.DS;
using Hnbc.DSMain.Common;
using Hnbc.DSMain.Controls;
using Hnbc.DSMain.Print;
using Hnbc.DSMain.ViewsHandle;
using Hnbc.Models;
using Hnbc.Models.DS;
using Hnbc.Protocol.SerialCode;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Analy;
using Hnbc.Tools.Logs;
using Oracle.ManagedDataAccess.Client;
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
    /// LabelBagsPlugin.xaml 的交互逻辑
    /// </summary>
    public partial class LabelBagsPlugin : UserControl, IPlugin
    {
        #region 定义变量
        /// <summary>
        /// 数据库业务层
        /// </summary>
        private DsPrescriptionDetailBusiness _dsPrescriptionDetailBusiness = new DsPrescriptionDetailBusiness();
        private MSysDictionaryBusiness _msysDictionaryBusiness = new MSysDictionaryBusiness();
        private DsRecordBusiness _dsRecordBusiness = new DsRecordBusiness();
        private DsPrintSerialNumBusiness _dsPrintSerialNumBusiness = new DsPrintSerialNumBusiness();
        public DateTime StartTime { set; get; }
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 当前贴标批号
        /// </summary>
        private string _currentScheduleID = string.Empty;
        /// <summary>
        /// 当前选择的主药ID
        /// </summary>
        private string _currentSelectMainDrug = string.Empty;
        public LabelBagsPlugin()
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
        /// <summary>
        /// 当前打印序号
        /// </summary>
        private string _currentPrintSerial = string.Empty;
        /// <summary>
        /// 当前打印序号对象
        /// </summary>
        DsPrintSerialNum _dsPrintSerial = new DsPrintSerialNum();
        /// <summary>
        /// 点击自动贴标
        /// </summary>
        //private string _isAuto = "1";
        void LabelBagsPlugin_Loaded(object sender, RoutedEventArgs e)
        {
            _dsPrintSerial = _dsPrintSerialNumBusiness.GetPrintSerialNumByMachineId(OwnerUser.Instance.CurrentMachine.MachineID);
            if (_dsPrintSerial.RefreshTime.Day == System.DateTime.Now.Day)
            {
                _currentPrintSerial = _dsPrintSerial.PrintNum;
            }
            else
            {
                _dsPrintSerial.RefreshTime = System.DateTime.Now;
                _dsPrintSerial.PrintNum = ConfigUtil.Instance.PrintSerial;
                _currentPrintSerial = _dsPrintSerial.PrintNum;
                _dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
            }
            LabelQueueProc.Instance.OnBatchCompleteArgs = OnBatchCompleteArgs;
            //识别NG
            LabelQueueProc.Instance.OnBatchNGArgs = OnBatchNGArgs;
            LabelQueueProc.Instance.OnBatchTDArgs = OnBatchTDArgs;
            LabelQueueProc.Instance.OnBatchLabelingArgs = OnBatchLabelingArgs;
            //语音提示事件
            //LabelQueueProc.Instance.OnOrgCateGoryChange = OnOrgCateGoryChange;
            //换主药，进行提示
            LabelQueueProc.Instance.OnMainDrugChange = OnMainDrugChange;
            SerialAgrMian.Instance.OnReceivePLCNoPrint = OnReceivePLCNoPrint;
        }
        public void OnReceivePLCNoPrint(object sender, ReceiveProtocol args)
        {
            //等待下压一下出来
            Thread.Sleep(ConfigUtil.Instance.StopTime);
            Send.SendStopProtocol();
            SysMemory.Instance.ReceiveInfoTime = default(DateTime);
            MainToolUtil.VoiceMessage("打印机缺纸，请确认！");
            Dispatcher.BeginInvoke((Action)delegate
            {
                MsgView msg = new MsgView();
                msg.msg = "打印机缺纸，请确认!";
                msg.ShowDialog();
                btnAutoLabeling.Tag = "1";
                btnSearch.IsEnabled = true;
                btnAutoLabeling.Content = "自动贴签";
            });
        }
        Thread vsThread = null;
        public void StartThread()
        {
            vsThread = new Thread(SysMemory.Instance.vh.InitVision) { IsBackground = true };
            vsThread.Start();
        }
        #endregion
        #region <<Properties>>
        /// <summary>
        /// 当前已选择药理分类
        /// </summary>
        private List<MSysDictionary> _currentSelectPharmacology = new List<MSysDictionary>();
        //private string[] _currentPharmacology;
        private List<string> _currentSelectBatchNo = new List<string>();
        /// <summary>
        /// 当前处方详情信息
        /// </summary>
        private List<DsPrescriptionDetail> _currentPrescriptionDetail = new List<DsPrescriptionDetail>();
       
        private List<DsPrescriptionDetail> _currentPrescriptionDetailMainDrug = new List<DsPrescriptionDetail>();
        private List<DsPrescriptionDetail> _currentPrescriptionDetailMenstruum = new List<DsPrescriptionDetail>();
        /// <summary>
        /// 当前批次选择
        /// </summary>
        private string[] _currentBatchNo;
        private List<string> _selectedBatchNo = new List<string>();
        /// <summary>
        /// 当前科室选择
        /// </summary>
        private string[] _currentOrgCateGory;
        private List<MSysOrganization> _selectedOrgCateGory = new List<MSysOrganization>();
        public string categoryId = string.Empty;
        //当前汇总的主药信息，批次信息
        private List<MainDrugGroup> CurrentMainDrugs = new List<MainDrugGroup>();
        //当前汇总主药溶媒信息
        private List<MenstruumGroup> CurrentMenstruumGroup = null;
        //存储临常信息
        //private string[] _currentStandingOrder;
        //private List<MSysDictionary> _currentSelectStandingOrder = new List<MSysDictionary>();
        /// <summary>
        /// 当前打印的分组
        /// </summary>
        private string _dicCurrentKey = string.Empty;
        /// <summary>
        /// 当前分组完成数据
        /// </summary>
        private Dictionary<string, List<DsPrescriptionDetail>> _currentGroupDsPrescriptionDetail = new Dictionary<string, List<DsPrescriptionDetail>>();
        #endregion
        #region IPlugin 成员
        public ContainerStandard ParentContainer { get; set; }
        public void Refresh() { btnSearch.IsEnabled = true; }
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
           // List<MSysDictionary> temp = _msysDictionaryBusiness.GetMSysDictionaryDatas("YLFL");
            //List<MSysDictionary> tempStandingOrder = _msysDictionaryBusiness.GetMSysDictionaryDatas("LCYZ");
            //this.cbPharmacology.ItemsSource = temp;
            //this.cbStandingOrder.ItemsSource = tempStandingOrder;
            DateTime dateTemp = TimeUtil.GetTodayBegin();
           // this.cbBatchID.ItemsSource = SysMemory.Instance.ListDsBatchSetting;
            //科室
            dateTemp = (DateTime)txtSDate.Value;
            List<MSysOrganization> OrgCateGoryList = new MSysUserFramBusiness().GetPresOrganization(dateTemp);
            MSysOrganization orgModel = new MSysOrganization();
            //orgModel.OrganizationName = "全部";
            //OrgCateGoryList.Insert(0, orgModel);
           // this.cbOrgCateGory.ItemsSource = OrgCateGoryList;

            LabelQueueProc.Instance.OnBatchCompleteArgs = OnBatchCompleteArgs;
            LabelQueueProc.Instance.OnBatchLabelingArgs = OnBatchLabelingArgs;
            //换主药，进行提示
            LabelQueueProc.Instance.OnMainDrugChange = OnMainDrugChange;

            this._currentBatchNo = new string[SysMemory.Instance.ListDsBatchSetting.Count];
            //this._currentPharmacology = new string[temp.Count];
            this._currentOrgCateGory = new string[OrgCateGoryList.Count];

            //药理分类
            //for (int i = 0; i < temp.Count; i++)
            //{
            //    this._currentSelectPharmacology.Add(temp[i]);
            //    this.cbPharmacology.Text += temp[i].DictionaryValue + ",";
            //    this._currentPharmacology[i] = temp[i].DictionaryKey;
            //}
            ////临时长期医嘱搜索框
            //_currentStandingOrder = new string[tempStandingOrder.Count];
            //for (int i = 0; i < tempStandingOrder.Count; i++)
            //{               
            //    this._currentSelectStandingOrder.Add(tempStandingOrder[i]);
            //    this.cbStandingOrder.Text += tempStandingOrder[i].DictionaryValue + ",";
            //    this._currentStandingOrder[i] = tempStandingOrder[i].DictionaryKey;
            //}
            //科室默认勾选
            //for (int i = 0; i < OrgCateGoryList.Count; i++)
            //{
            //    this._selectedOrgCateGory.Add(OrgCateGoryList[i]);
            //    this.cbOrgCateGory.Text += OrgCateGoryList[i].OrganizationName + ",";
            //    this._currentOrgCateGory[i] = OrgCateGoryList[i].OrganizationID;
            //}
            cbBatchID_DropDownClosed(null, null);
            //初始化定时器
            InitializeTimer();

        }
        #endregion
        #region <<Event>>
    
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

        #region 查询溶媒

       
        /// <summary>
        /// 下拉框关闭时触发TEXT显示名称
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbBatchID_DropDownClosed(object sender, EventArgs e)
        {
            try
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
                //如果选了全部
                if (batchName.Contains("全部"))
                {
                    _currentSelectBatchNo = new List<string>();
                    //for (int j = 0; j < SysMemory.Instance.ListDsBatchSetting.Count; j++)
                    //{
                    //    _currentSelectBatchNo.Add(SysMemory.Instance.ListDsBatchSetting[j].ScheduleName);
                    //}
                }
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("cbBatchID_DropDownClosed：{0}", ex.Message.ToString()));
            }
        }
        /// <summary>
        /// 下拉框关闭时触发TEXT显示名称
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbOrgCateGory_DropDownClosed(object sender, EventArgs e)
        {


            this._currentOrgCateGory = new string[_selectedOrgCateGory.Count];
           
            categoryId = "";
            int i = 0;
            foreach (MSysOrganization item in _selectedOrgCateGory)
            {
               
                categoryId += "'" + item.OrganizationID + "',";
                _currentOrgCateGory[i] = item.OrganizationID;
                i++;
            }
            //去掉最后的,
            if (categoryId.Length > 0)
                categoryId = categoryId.Remove(categoryId.Length - 1);

            //如果选了全部，就用全部
            if (categoryId.Contains("全部"))
            {
               
                categoryId = "全部";
            }
            //return;
        }
        /// <summary>
        /// 选择下拉框关闭时，对TEXT赋值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbPharmacology_DropDownClosed(object sender, EventArgs e)
        {
            //this.cbPharmacology.Text = string.Empty;
            //this._currentPharmacology = new string[_currentSelectPharmacology.Count];
            //int i = 0;
            //foreach (MSysDictionary item in _currentSelectPharmacology)
            //{
            //    this.cbPharmacology.Text += item.DictionaryValue + ",";
            //    _currentPharmacology[i] = item.DictionaryKey;
            //    i++;
            //}
        }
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
                }
            }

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
        private List<MainDrugGroup> GetGroup(bool IsHistory)
        {
            List<MainDrugGroup> CurrentMainDrugsN = new List<MainDrugGroup>();
            bool isdp = false;
            //string ScheduleName = ConfigUtil.Instance.ScheduleName;
            //string[] ScheduleNames = ScheduleName.Split(',');
            //foreach (var n in ScheduleNames)
            //{
            //    if (this.cbBatchID.Text.Contains(n))
            //    {
            //        isdp = true;
            //        break;
            //    }
            //}
            if (isdp)
            {
                if (IsHistory)
                {
                    CurrentMainDrugsN = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0 && p.IsHistory != "" ).GroupBy(x => x.DocumentNumber).SelectMany(t => t.GroupBy(d => d.ScheduleID)).SelectMany(t => t.GroupBy(d => d.Pharmacology)).SelectMany(t => t.GroupBy(d => d.DrugID)).SelectMany(t => t.GroupBy(d => d.Quality)).Select(x => new MainDrugGroup
                    {
                        IsHistory = x.First().IsHistory,
                        WarkAreaName = x.First().WarkAreaName,
                        DrugName = x.First().DrugName,
                        DrugId = x.First().DrugID,
                        DrugSPEC = x.First().DrugSpec + "    (补打)",
                        ScheduleName = x.First().ScheduleName,
                        ScheduleId = x.First().ScheduleID,
                        Pharmacology = x.First().Pharmacology,
                        BatchColor = x.First().BatchColor,
                        Quality = x.First().Quality,
                        DocumentNumber = x.First().DocumentNumber,
                        ShelfNumber = x.First().Extended2,//药架货位号
                        CabinetNo = x.First().Extended4,//浙江肿瘤里这个是框码
                        TotalCountQty = x.Count(),//总数
                       
                        CurrentCountQty = 0  //已经贴标数量
                    }).OrderBy(t => t.ShelfNumber).ToList();
                }
                else
                {
                    CurrentMainDrugsN = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0 && p.IsHistory == "").GroupBy(x => x.DocumentNumber).SelectMany(t => t.GroupBy(d => d.ScheduleID)).SelectMany(t => t.GroupBy(d => d.Pharmacology)).SelectMany(t => t.GroupBy(d => d.DrugID)).SelectMany(t => t.GroupBy(d => d.Quality)).Select(x => new MainDrugGroup
                    {
                        IsHistory = x.First().IsHistory,
                        WarkAreaName = x.First().WarkAreaName,
                        DrugName = x.First().DrugName,
                        DrugId = x.First().DrugID,
                        DrugSPEC = x.First().DrugSpec,
                        DocumentNumber = x.First().DocumentNumber,
                        Quality = x.First().Quality,
                        ScheduleName = x.First().ScheduleName,
                        ScheduleId = x.First().ScheduleID,
                        Pharmacology = x.First().Pharmacology,
                        BatchColor = x.First().BatchColor,
                        ShelfNumber = x.First().ExtendDetail2,//药架货位号
                        CabinetNo = x.First().Extended4,//浙江肿瘤里这个是框码
                        TotalCountQty = x.Count(),//总数
                        CurrentCountQty = 0  //已经贴标数量
                    }).OrderBy(t => t.ShelfNumber).ToList();
                }


            }
            else
            {

                if (IsHistory)
                {
                    CurrentMainDrugsN = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 1 && p.IsHistory != "").GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.Pharmacology)).SelectMany(t => t.GroupBy(d => d.DrugID)).SelectMany(t => t.GroupBy(d => d.Quality)).Select(x => new MainDrugGroup
                    {
                        IsHistory = x.First().IsHistory,
                        DrugName = x.First().DrugName,
                        DrugId = x.First().DrugID,
                        Quality = x.First().Quality,
                        DrugSPEC = x.First().DrugSpec + "    (补打)",
                        ScheduleName = x.First().ScheduleName,
                        ScheduleId = x.First().ScheduleID,
                        Pharmacology = x.First().Pharmacology,
                        BatchColor = x.First().BatchColor,
                        DocumentNumber = x.First().DocumentNumber,
                        WarkAreaName = x.First().WarkAreaName,
                       
                        ShelfNumber = x.First().ExtendDetail2,//药架货位号
                        TotalCountQty = x.Count(),//总数
                        CurrentCountQty = 0  //已经贴标数量
                    }).OrderBy(t => t.ShelfNumber).ToList();
                }
                else
                {
                    CurrentMainDrugsN = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 1 && p.IsHistory == "").GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.Pharmacology)).SelectMany(t => t.GroupBy(d => d.DrugID)).SelectMany(t => t.GroupBy(d => d.Quality)).Select(x => new MainDrugGroup
                    {
                        IsHistory = "",
                        DrugName = x.First().DrugName,
                        DrugId = x.First().DrugID,
                        DrugSPEC = x.First().DrugSpec,
                        ScheduleName = x.First().ScheduleName,
                        ScheduleId = x.First().ScheduleID,
                        DocumentNumber = x.First().DocumentNumber,
                        Pharmacology = x.First().Pharmacology,
                        BatchColor = x.First().BatchColor,
                        WarkAreaName = x.First().WarkAreaName,
                        Quality = x.First().Quality,
                        ShelfNumber = x.First().ExtendDetail2,//药架货位号
                        TotalCountQty = x.Count(),//总数
                        CurrentCountQty = 0  //已经贴标数量
                    }).OrderBy(t => t.ShelfNumber).ToList();
                }


            }


            return CurrentMainDrugsN;
        }
      
        /// <summary>
        /// 查询溶媒
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <summary>
        /// 查询溶媒
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
           
            if (!string.IsNullOrWhiteSpace(this.txtSDate.Text))
            {
                startTime = ((DateTime)txtSDate.Value).ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                startTime = TimeUtil.GetTodayBegin().ToString("yyyy-MM-dd HH:mm:ss");
            }
            //没选时间，默认当天时间
            if (!string.IsNullOrWhiteSpace(this.txtEDate.Text))
            {
                endTime = ((DateTime)txtEDate.Value).ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                endTime = TimeUtil.GetTodayEnd().ToString("yyyy-MM-dd HH:mm:ss");
            }
            //if (_selectedBatchNo.Count == 0)
            //{
            //    MessageBox.Show("请选择批次再进行查询！");
            //    return;
            //}
            //if (_currentSelectPharmacology.Count == 0)
            //{
            //    MessageBox.Show("请选择药理分类再进行查询！");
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
            if(batchs.Length >1)
            {

                MessageBox.Show("只能选择一个统排单号");
                this.btnSearch.Content = "查询";
                btnSearch.IsEnabled = true;
                return;
            }
            btnSearch.IsEnabled = false;
            System.Threading.Tasks.Task.Factory.StartNew(() =>
            {
                this.Dispatcher.Invoke((Action)delegate
                {
                    try
                    {
                        //所有的处方信息（过滤掉长期和临时）
                        if (null != CurrentMainDrugs && CurrentMainDrugs.Count > 0)
                            CurrentMainDrugs.Clear();
                        _currentPrescriptionDetail = _dsPrescriptionDetailBusiness.GetPrescriptionDetailDatas(startTime, endTime, "0", batchName, categoryId);//.Where(p => p.Standingorder.In<string>(_currentStandingOrder)).ToList();
                        List<DsPrescriptionDetail> allDetail= _dsPrescriptionDetailBusiness.GetAllDetail(startTime, endTime, "0", batchName, categoryId);
                        SysMemory.Instance.FzPrintNumAll =string.IsNullOrEmpty(allDetail.FirstOrDefault().AllNos) ? 0 : Convert.ToInt32(allDetail.FirstOrDefault().AllNos);
                        SysMemory.Instance.allQty = allDetail.Count();
                        #region   过滤掉没有溶媒的数据
                        //所有主药
                       _currentPrescriptionDetailMenstruum = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0).ToList();
                        List<DsPrescriptionDetail> ddTemp = new List<DsPrescriptionDetail>();
                        foreach (DsPrescriptionDetail item in _currentPrescriptionDetailMenstruum)
                        {
                            List<DsPrescriptionDetail> presDatas = this._currentPrescriptionDetail.Where(p => p.PrescriptionID == item.PrescriptionID).ToList();
                            ddTemp.AddRange(presDatas);
                        }
                        //过滤后的数据进行赋值
                        _currentPrescriptionDetail = ddTemp;
                        #endregion
                        
                        //按照柜号进行排序
                        List<MainDrugGroup> CurrentMainDrugsN1 = GetGroup(true);
                        //按照柜号进行排序
                        List<MainDrugGroup> CurrentMainDrugsN = GetGroup(false);
                        foreach (var v in CurrentMainDrugsN1)
                        {
                            if (!CurrentMainDrugs.Contains(v))
                                CurrentMainDrugs.Add(v);
                        }
                        foreach (var v in CurrentMainDrugsN)
                        {
                            if (!CurrentMainDrugs.Contains(v))
                                CurrentMainDrugs.Add(v);
                        }

                        ////按照柜号进行排序
                        //CurrentMainDrugs = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 1 && p.Pharmacology.In<string>(_currentPharmacology)).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(x => new MainDrugGroup
                        //{
                        //    DrugName = x.First().DrugName,
                        //    DrugId = x.First().DrugID,
                        //    DrugSPEC = x.First().DrugSpec,
                        //    ScheduleName = x.First().ScheduleName,
                        //    ScheduleId = x.First().ScheduleID,
                        //    Pharmacology = x.First().Pharmacology,
                        //    BatchColor = x.First().BatchColor,
                        //    //ShelfNumber = x.First().Extended2,//药架货位号
                        //    TotalCountQty = x.Count(),//总数
                        //    CurrentCountQty = 0  //已经贴标数量
                        //}).OrderBy(t => t.DrugName).ToList();//按照柜号进行排序；再按照货位号进行排序
                                                             ////过滤出溶媒=>溶媒分组=>统计分组结果
                        CurrentMenstruumGroup = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0).GroupBy(s => s.Pharmacology).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(x => new MenstruumGroup
                        {
                            MenstruumDrugName =string.IsNullOrEmpty(x.First().ProducerName) ? x.First().DrugName : x.First().DrugName+"("+x.First().ProducerName+")",
                            MenstruumDrugId = x.First().DrugID,
                            MenstruumDrugSpec = x.First().DrugSpec,
                            TotalCountQty = x.Count(),
                            CurrentCountQty = 0
                        }).OrderBy(t => t.MenstruumDrugName).ToList();
                        if (CurrentMenstruumGroup != null)
                        {
                            this.btnSearch.Content = string.Format("查询({0})", CurrentMenstruumGroup.Sum(t => t.TotalCountQty));
                        }
                        else
                            this.btnSearch.Content = "查询";


                        InitIndex();
                        SelectFirstIndex(0,false);
                    }
                    catch { };
                    btnSearch.IsEnabled = true;
                });
            });



            //LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas = _currentPrescriptionDetail.Where(x => x.PrescriptionID == "11553000ll682026-01-2008:00").ToList();
            //DsPrescriptionDetail detai = _currentPrescriptionDetail.Where(x => x.PrescriptionID == "11553000ll682026-01-2008:00").FirstOrDefault();
            //PrintLabel printLabel = new PrintLabel(detai);
            //detai.PrintDateTime = DateTime.Now.ToString();
            //printLabel.Print1();



            //listWrapPanel.Items.Clear();
            //SysMemory.Instance.MenoryMainDrugs.Clear();

            //foreach (var item in CurrentMainDrugs)
            //{
            //    Drawer_dcyh btn = new Drawer_dcyh();
            //    btn.SetData(item);
            //    double znyhWidth = (gridLeft.Width.Value) - 60;
            //    btn.Width = znyhWidth;
            //    btn.OnClickDrawerEventArgs += OnClickDrawerEventArgs;
            //    listWrapPanel.Items.Add(btn);
            //    string key = item.DrugId + "-" + item.ScheduleId;
            //    SysMemory.Instance.MenoryMainDrugs.Add(key, btn);
            //}

            //每次查询都从0开始
            //SysMemory.Instance.PrintNum = 0;
            //GetPrintIndex();
        }
        public static Bitmap ConvertTo24bppTo1bpp(Bitmap original) //bmp要显示的图  pixelSize单个点大小   jg点与点间隔 ，返回转换后的图
        {
            int width = original.Width;
            int height = original.Height;
            // 将原图转换为24bpp格式以确保正确的像素访问
            using (Bitmap temp = new Bitmap(width, height, PixelFormat.Format24bppRgb))
            using (Graphics g = Graphics.FromImage(temp))
            {
                g.DrawImage(original, 0, 0);
                // 现在处理temp
                Bitmap monoBitmap = new Bitmap(width, height, PixelFormat.Format1bppIndexed);
                // 设置调色板
                ColorPalette palette = monoBitmap.Palette;
                monoBitmap.Palette = palette;
                BitmapData srcData = temp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, temp.PixelFormat);
                BitmapData destData = monoBitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format1bppIndexed);
                int srcStride = srcData.Stride;
                int destStride = destData.Stride;
                unsafe
                {
                    byte* srcPtr = (byte*)srcData.Scan0;
                    byte* destPtr = (byte*)destData.Scan0;
                    for (int y = 0; y < height; y++)
                    {
                        byte* srcLine = srcPtr + (y * srcStride);
                        byte* destLine = destPtr + (y * destStride);

                        for (int x = 0; x < width; x++)
                        {
                            byte b = srcLine[x * 3];
                            byte gg = srcLine[x * 3 + 1];
                            byte r = srcLine[x * 3 + 2];
                            int luminance = (int)(r * 0.3 + gg * 0.59 + b * 0.11);
                            if (luminance > 128)
                            {
                                int destX = x;
                                int byteIndex = destX / 8;
                                int bitIndex = 7 - (destX % 8);
                                destLine[byteIndex] |= (byte)(1 << bitIndex);
                            }
                        }
                    }
                }
                temp.UnlockBits(srcData);
                monoBitmap.UnlockBits(destData);
                return monoBitmap;
            }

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
                    //float w = (float)maxWidth / width;
                    //float h = (float)maxHeight / height;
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
                                // scaledImage.Save(filename, ImageFormat.Png);
                                // 保存缩放后的图片到文件
                                Bitmap bmp2 = ConvertTo24bppTo1bpp(scaledImage);
                                bmp2.Save(filename, ImageFormat.Bmp);
                                bmp2.Dispose();
                            }
                        }
                    }
                }
            }

        }
        public void saveBmp(DsPrescriptionDetail md)
        {
            // CreateSingleBitImage(70, 70, demo);107542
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
                            {
                                SaveScaledImage(pcBMPBuffer, path1, 140, 30);

                            }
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
                            {
                                SaveScaledImage(pcBMPBuffer, path2, 140, 30);
                            }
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
                            {
                                SaveScaledImage(pcBMPBuffer, path3, 140, 30);
                            }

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
                            {
                                SaveScaledImage(pcBMPBuffer, path4, 140, 30);
                            }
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
                            {
                                SaveScaledImage(pcBMPBuffer, path5, 140, 30);
                            }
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
                            {
                                SaveScaledImage(pcBMPBuffer, path6, 140, 30);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }

        }
        /// <summary>
        /// 从内存流中指定位置，读取数据
        /// </summary>
        /// <param name="curStream"></param>
        /// <param name="startPosition"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static int ReadData(MemoryStream curStream, int startPosition, int length)
        {
            int result = -1;

            byte[] tempData = new byte[length];
            curStream.Position = startPosition;
            curStream.Read(tempData, 0, length);
            result = BitConverter.ToInt32(tempData, 0);

            return result;
        }
        /// <summary>
        /// 向内存流中指定位置，写入数据
        /// </summary>
        /// <param name="curStream"></param>
        /// <param name="startPosition"></param>
        /// <param name="length"></param>
        /// <param name="value"></param>
        public static void WriteData(MemoryStream curStream, int startPosition, int length, int value)
        {
            curStream.Position = startPosition;
            curStream.Write(BitConverter.GetBytes(value), 0, length);
        }

        //初始化界面内存中溶媒对应索引
        void InitIndex()
        {
            bool isdp = false;
            //string ScheduleName = ConfigUtil.Instance.ScheduleName;
            //string[] ScheduleNames = ScheduleName.Split(',');
            //foreach (var n in ScheduleNames)
            //{
            //    if (this.cbBatchID.Text.Contains(n))
            //    {
            //        isdp = true;
            //        break;
            //    }
            //}
            listWrapPanel.Items.Clear();
            SysMemory.Instance.MenoryMainDrugs.Clear();
            foreach (var item in CurrentMainDrugs)
            {
               
                Drawer_dcyh btn = new Drawer_dcyh();
                btn.SetData(item, isdp);
                double znyhWidth = (gridLeft.Width.Value) - 60;
                btn.Width = znyhWidth;
                btn.OnClickDrawerEventArgs += OnClickDrawerEventArgs;
                listWrapPanel.Items.Add(btn);
                string key = item.DrugId + "-" + item.ScheduleId + "-" + item.Pharmacology+"-"+item.Quality + "-" + item.IsHistory;
                if (isdp)
                    key = item.DrugId + "-" + item.ScheduleId + "-" + item.WarkAreaName + "-" + item.Pharmacology + "-" + item.Quality + "-" + item.IsHistory;
                if (!SysMemory.Instance.MenoryMainDrugs.Keys.Contains(key))
                    SysMemory.Instance.MenoryMainDrugs.Add(key, btn);

               



            }
        }

        ////默认选择第一个主药
        //public void SelectFirstIndex(int selectIndex)
        //{
        //    if (CurrentMainDrugs.Count > 0)
        //    {
        //        //主药版本点击事件(选择第一个溶媒)         
        //        MainDrugGroup currentdata = CurrentMainDrugs[selectIndex];

        //        bool isdp = false;
        //        //string ScheduleName = ConfigUtil.Instance.ScheduleName;
        //        //string[] ScheduleNames = ScheduleName.Split(',');
        //        //foreach (var n in ScheduleNames)
        //        //{
        //        //    if (this.cbBatchID.Text.Contains(n))
        //        //    {
        //        //        isdp = true;
        //        //        break;
        //        //    }
        //        //}
        //        //点击的item
        //        string thisKey = currentdata.DrugId + "-" + currentdata.ScheduleId + "-" + currentdata.Pharmacology;
        //        if (isdp)
        //            thisKey = currentdata.DrugId + "-" + currentdata.ScheduleId + "-" + currentdata.WarkAreaName + "-" + currentdata.Pharmacology;
        //        //清楚
        //        foreach (Drawer_dcyh dcyh in SysMemory.Instance.MenoryMainDrugs.Values)
        //        {
        //            string Key = dcyh.mainDrugGroup.DrugId + "-" + dcyh.mainDrugGroup.ScheduleId + "-" + currentdata.Pharmacology;
        //            if (isdp)
        //                Key = dcyh.mainDrugGroup.DrugId + "-" + dcyh.mainDrugGroup.ScheduleId + "-" + dcyh.mainDrugGroup.WarkAreaName + "-" + dcyh.mainDrugGroup.Pharmacology;

        //            if (Key != thisKey)
        //            {
        //                //将颜色重置为原来的颜色
        //                dcyh.ClearColor();
        //            }
        //            else
        //            {
        //                dcyh.PaintColor();
        //            }
        //        }
        //        //默认选择第一个
        //        OnClickDrawerEventArgs(currentdata,false);
        //        ////点击的item
        //        //string thisKey = currentdata.DrugId + "-" + currentdata.ScheduleId;
        //        ////清楚
        //        //foreach (Drawer_dcyh dcyh in SysMemory.Instance.MenoryMainDrugs.Values)
        //        //{
        //        //    //遍历所有的溶媒数据
        //        //    string Key = dcyh.mainDrugGroup.DrugId + "-" + dcyh.mainDrugGroup.ScheduleId;
        //        //    if (Key != thisKey)
        //        //    {
        //        //        //将颜色重置为原来的颜色
        //        //        dcyh.ClearColor();
        //        //    }
        //        //    else
        //        //    {
        //        //        dcyh.PaintColor();
        //        //    }
        //        //}
        //        ////默认选择第一个
        //        //OnClickDrawerEventArgs(currentdata);
        //    }
        //    else//选择的全部批次都已经贴完以后
        //    {
        //        #region 左下文本进行赋值
        //        this.lblBatch.Text = "批次:空";
        //        this.lblComplete.Text = "0";
        //        this.lblDrugSpec.Text = "规格: ";
        //        this.lblTotal.Text = "总数:0";
        //        #endregion
        //        #region 右上文本进行赋值
        //        txtCurrentryi.Text = "当前搜索溶媒贴完啦~~";
        //        txtCurrentdurgryi.Text = "药品名称:无";
        //        txtCurrentbatchyi.Text = "批次:空";
        //        txtCurrentsumqty.Content = 0;
        //        txtCurrentendqty.Content = 0;
        //        #endregion
        //        #region 右下文本进行赋值
        //        txtNextryi.Text = "溶液名称:无";
        //        txtNextdurgryi.Text = "药品名称:无";
        //        txtNextbatchyi.Text = "批次:无";
        //        txtNextsumqty.Text = "总贴标数:无";
        //        txtNextendqty.Text = "已贴标数:无 ";
        //        #endregion
        //        //贴完以后
        //        CurrentMenstruumGroup = new List<MenstruumGroup>();
        //        this.dgSolventList.ItemsSource = CurrentMenstruumGroup;
        //    }
        //}

        //默认选择第一个主药

      
        public void SelectFirstIndex(int selectIndex, bool isFirst)
        {
            if (CurrentMainDrugs.Count > 0)
            {
                //主药版本点击事件(选择第一个溶媒)         
                MainDrugGroup currentdata = CurrentMainDrugs[selectIndex];
                bool isdp = false;
                //string ScheduleName = ConfigUtil.Instance.ScheduleName;
                //string[] ScheduleNames = ScheduleName.Split(',');
                //foreach (var n in ScheduleNames)
                //{
                //    if (this.cbBatchID.Text.Contains(n))
                //    {
                //        isdp = true;
                //        break;
                //    }
                //}
                //点击的item
                string thisKey = currentdata.DrugId + "-" + currentdata.ScheduleId + "-" + currentdata.Pharmacology + "-" + currentdata.Quality+ "-"+ currentdata.IsHistory;
                if (isdp)
                    thisKey = currentdata.DrugId + "-" + currentdata.ScheduleId + "-" + currentdata.WarkAreaName + "-" + currentdata.Pharmacology + "-" + currentdata.Quality + "-" + currentdata.IsHistory;
                //清除
                foreach (Drawer_dcyh dcyh in SysMemory.Instance.MenoryMainDrugs.Values)
                {
                    string Key = dcyh.mainDrugGroup.DrugId + "-" + dcyh.mainDrugGroup.ScheduleId + "-" + dcyh.mainDrugGroup.Pharmacology + "-" + dcyh.mainDrugGroup.Quality + "-" + dcyh.mainDrugGroup.IsHistory;
                    if (isdp)
                        Key = dcyh.mainDrugGroup.DrugId + "-" + dcyh.mainDrugGroup.ScheduleId + "-" + dcyh.mainDrugGroup.WarkAreaName + "-" + dcyh.mainDrugGroup.Pharmacology + "-" + dcyh.mainDrugGroup.Quality + "-" + dcyh.mainDrugGroup.IsHistory;

                    if (Key != thisKey)
                    {
                        //将颜色重置为原来的颜色
                        dcyh.ClearColor();
                    }
                    else
                    {
                        dcyh.PaintColor();
                    }
                }
                //默认选择第一个
               // OnClickDrawerEventArgs(currentdata);
                OnClickDrawerEventArgs(currentdata, isFirst);
            }
            else//选择的全部批次都已经贴完以后
            {
                #region 左下文本进行赋值
                this.lblBatch.Text = "批次:空";
                this.lblComplete.Text = "0";
                this.lblDrugSpec.Text = "规格: ";
                this.lblTotal.Text = "总数:0";
                #endregion
                #region 右上文本进行赋值
                txtCurrentryi.Text = "当前搜索溶媒贴完啦~~";
                txtCurrentdurgryi.Text = "药品名称:无";
                txtCurrentbatchyi.Text = "批次:空";
                txtCurrentsumqty.Content = 0;
                txtCurrentendqty.Content = 0;
                #endregion
                #region 右下文本进行赋值
                txtNextryi.Text = "溶液名称:无";
                txtNextdurgryi.Text = "药品名称:无";
                txtNextbatchyi.Text = "批次:无";
                txtNextsumqty.Text = "总贴签数:无";
                txtNextendqty.Text = "已贴签数:无 ";
                #endregion
                if (!isFirst)
                {
                    //贴完以后
                    CurrentMenstruumGroup = new List<MenstruumGroup>();
                    this.dgSolventList.ItemsSource = CurrentMenstruumGroup;
                    //等待贴标完成后，溶媒出来
                    Thread.Sleep(ConfigUtil.Instance.StopTime);
                    //完成贴标
                    byte[] buff = FactoryCommand.StopCmd();
                    SerialAgrMian.Instance.AddSendQueue(buff);
                    //重新赋初始值
                    SysMemory.Instance.ReceiveInfoTime = default(DateTime);
                }
            }
        }
        string mainDrugName = "";
        int printIndext = 0;
        int toPrintIndext = 0;
        public void OnClickDrawerEventArgs(MainDrugGroup model, bool isAuto)
        {
            try
            {
                toPrintIndext = CurrentMainDrugs.IndexOf(model);
                if (toPrintIndext != printIndext)
                    SysMemory.Instance.FzPrintNum = 0;
                if (!isAuto)
                    //如果正在贴标中，不允许切换
                    if (string.Compare(this.btnAutoLabeling.Tag.ToString(), "0") == 0) { return; }
                this.lblBatch.Text = string.Format("批号：{0}", model.ScheduleName);
                this.lblBatch.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(model.BatchColor.Replace("System.Windows.Media.Color", "")));
                this.lblComplete.Text = "0";
                this.lblDrugSpec.Text = string.Format("规格:{0}", model.DrugSPEC);
                mainDrugName = model.DrugName;
                //清空队列
                _currentGroupDsPrescriptionDetail.Clear();
                //如果队列不为空，则清空队列
                if (LabelQueueProc.Instance.QueueCount > 0)
                {
                    LabelQueueProc.Instance.ClearQueue();
                }
                bool isdp = false;
                //string ScheduleName = ConfigUtil.Instance.ScheduleName;
                //string[] ScheduleNames = ScheduleName.Split(',');
                //foreach (var n in ScheduleNames)
                //{
                //    if (this.cbBatchID.Text.Contains(n))
                //    {
                //        isdp = true;
                //        break;
                //    }
                //}
                List<DsPrescriptionDetail> LstMainDrug = this._currentPrescriptionDetail.Where(p => p.DrugID == model.DrugId && p.IsHistory == model.IsHistory && p.Quality==model.Quality && p.IsMenstruum == 1 && p.Pharmacology == model.Pharmacology && p.ScheduleID == model.ScheduleId && p.PrescriptionStatus == "0").ToList();

                if (isdp)
                    LstMainDrug = this._currentPrescriptionDetail.Where(p => p.DrugID == model.DrugId && p.IsHistory==model.IsHistory && p.Quality == model.Quality && p.IsMenstruum == 0 && p.WarkAreaName == model.WarkAreaName && p.Pharmacology == model.Pharmacology && p.ScheduleID == model.ScheduleId && p.PrescriptionStatus == "0").ToList();
                List<DsPrescriptionDetail> lstPresc = new List<DsPrescriptionDetail>();
                foreach (var item in LstMainDrug)
                {
                    lstPresc.AddRange(this._currentPrescriptionDetail.Where(p => p.PrescriptionID == item.PrescriptionID));
                }
                //过滤出溶媒=>溶媒分组=>统计分组结果
                CurrentMenstruumGroup = lstPresc.Where(p => p.IsMenstruum == 0).GroupBy(x => x.DrugID).Select(x => new MenstruumGroup
                {
                    WarkAreaName = x.First().WarkAreaName,
                    // MenstruumDrugName = x.First().DrugName,
                    MenstruumDrugName = string.IsNullOrEmpty(x.First().ProducerName) ? x.First().DrugName : x.First().DrugName + "(" + x.First().ProducerName + ")",
                    MenstruumDrugId = x.First().DrugID,
                    MenstruumDrugSpec = x.First().DrugSpec,
                    MainDrugId = model.DrugId,//主药的id
                    MainDrugName = model.DrugName,
                    Quality = model.Quality,
                    IsHistory=model.IsHistory,
                    Pharmacology = x.First().Pharmacology,
                    ScheduleId = model.ScheduleId,
                    TotalCountQty = x.Count(),
                    CurrentCountQty = 0
                }).OrderBy(t => t.MenstruumDrugName).ToList();
                this.dgSolventList.ItemsSource = CurrentMenstruumGroup;
                if (CurrentMenstruumGroup != null)
                {
                    this.lblTotal.Text = string.Format("总数:{0}", CurrentMenstruumGroup.Sum(t => t.TotalCountQty));
                }
                foreach (var item in CurrentMenstruumGroup)
                {
                    List<DsPrescriptionDetail> tempDatas = lstPresc.Where(p => p.DrugID == item.MenstruumDrugId && p.IsMenstruum == 0).ToList();
                    List<DsPrescriptionDetail> lstDetail = new List<DsPrescriptionDetail>();
                    foreach (var itemPresc in tempDatas)
                    {
                        List<DsPrescriptionDetail> list = lstPresc.Where(p => p.PrescriptionID == itemPresc.PrescriptionID).ToList();
                        foreach(var v in list)
                        {
                            v.Printnums = tempDatas.Count.ToString();
                        }
                        lstDetail.AddRange(list);
                    }
                    //进行同一种主药内的排序//排序值（特殊药品和非整支溶媒等），科室进行排序
                    //lstDetail = lstDetail.OrderBy(t => t.DoctorRemark).ThenBy(t => t.DrugOrderNum).ThenByDescending(t => t.DepartmentID).ToList();
                    _currentGroupDsPrescriptionDetail.Add(item.MenstruumDrugId, lstDetail);
                }
                //点击的item
                string thisKey = model.DrugId + "-" + model.ScheduleId + "-" + model.Pharmacology + "-"+model.Quality + "-" + model.IsHistory;
                if (isdp)
                    thisKey = model.DrugId + "-" + model.ScheduleId + "-" + model.WarkAreaName + "-" + model.Pharmacology + "-" + model.Quality + "-" + model.IsHistory;
                //清除
                foreach (Drawer_dcyh dcyh in SysMemory.Instance.MenoryMainDrugs.Values)
                {
                    string Key = dcyh.mainDrugGroup.DrugId + "-" + dcyh.mainDrugGroup.ScheduleId + "-" + dcyh.mainDrugGroup.Pharmacology + "-" + dcyh.mainDrugGroup.Quality + "-" + dcyh.mainDrugGroup.IsHistory;
                    if (isdp)
                        Key = dcyh.mainDrugGroup.DrugId + "-" + dcyh.mainDrugGroup.ScheduleId + "-" + dcyh.mainDrugGroup.WarkAreaName + "-" + dcyh.mainDrugGroup.Pharmacology + "-" + dcyh.mainDrugGroup.Quality + "-" + dcyh.mainDrugGroup.IsHistory;

                    if (Key != thisKey)
                    {
                        //将颜色重置为原来的颜色
                        dcyh.ClearColor();
                    }
                    else
                    {
                        dcyh.PaintColor();
                    }
                }
                //显示
                InitGroupPrescriptionData();
                //显示小屏信息
                SmallScreenShow();
            }
            catch (Exception ex)
            {

            }

        }
        /// <summary>
        /// 加载当前分组后的数据
        /// </summary>
        void InitGroupPrescriptionData()
        {
            if (_currentGroupDsPrescriptionDetail.Keys.Count >= 1)
            {
                string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
                List<DsPrescriptionDetail> lstDetail = _currentGroupDsPrescriptionDetail[index];
                if (lstDetail.Count > 0)
                {
                    List<DsPrescriptionDetail> dsPrescriptionMenstruum = _currentGroupDsPrescriptionDetail[index].Where(p => p.IsMenstruum == 0).ToList();
                    DsPrescriptionDetail dsPrescriptionDrug = _currentGroupDsPrescriptionDetail[index].FirstOrDefault(p => p.IsMenstruum == 1);
                    //DsPrescriptionDetail temp = lstDetail[0];
                    txtCurrentryi.Text = "溶液:" + dsPrescriptionMenstruum[0].DrugName + "(" + dsPrescriptionMenstruum[0].DrugSpec + ")";
                    //txtCurrentsumqty.Text = "总贴标数:" + dsPrescriptionMenstruum.Count.ToString();
                    txtCurrentsumqty.Content = dsPrescriptionMenstruum.Count.ToString();
                    txtCurrentbatchyi.Text = "批次:" + dsPrescriptionMenstruum[0].ScheduleName;
                    string temp1 = dsPrescriptionMenstruum[0].BatchColor.Replace("System.Windows.Media.Color", "");
                    txtCurrentbatchyi.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(temp1));
                    //txtCurrentendqty.Text = "0";// dsPrescriptionMenstruum[0].LabelCompleteQty.ToString();
                    txtCurrentendqty.Content = "0";
                    if(null != dsPrescriptionDrug)
                      txtCurrentdurgryi.Text = "药品:" + dsPrescriptionDrug.DrugName + "(" + dsPrescriptionDrug.DrugSpec + ")";
                    else
                        txtCurrentdurgryi.Text = "药品:无)";

                    //如果没有停，那么就重新传参数，再启动
                    //if (string.Compare(this.btnAutoLabeling.Tag.ToString(), "0") == 0)
                    //{
                    //    //先等上一个贴完再发参数
                    //    Thread.Sleep(ConfigUtil.Instance.StopTime);

                    //    #region 现在的逻辑03（位置）=》02(高度)=》 01(启动)
                    //    DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == dsPrescriptionMenstruum[0].DrugID);
                    //    //左标签位置，右标签位置 03（位置）
                    //    byte[] buffTime = FactoryCommand.SpecWidthCmd(setting);
                    //    SerialAgrMian.Instance.AddSendQueue(buffTime);
                    //    //贴标高度，贴标延时，感应延时02(高度)
                    //    byte[] buffHeght = FactoryCommand.SpecCmd(setting);
                    //    SerialAgrMian.Instance.AddSendQueue(buffHeght);
                    //    //01(启动) 
                    //    byte[] buff = FactoryCommand.StartCmd();
                    //    SerialAgrMian.Instance.AddSendQueue(buff);
                    //    #endregion
                    //}
                }
            }
            if (_currentGroupDsPrescriptionDetail.Keys.Count >= 2)
            {
                string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 1);
                if (string.IsNullOrWhiteSpace(index)) { return; }
                List<DsPrescriptionDetail> dsPrescriptionMenstruum = _currentGroupDsPrescriptionDetail[index].Where(p => p.IsMenstruum == 0).ToList();
                DsPrescriptionDetail dsPrescriptionDrug = _currentGroupDsPrescriptionDetail[index].FirstOrDefault(p => p.IsMenstruum == 1);
                txtNextryi.Text = "溶液:" + dsPrescriptionMenstruum[0].DrugName + "(" + dsPrescriptionMenstruum[0].DrugSpec + ")";
                txtNextsumqty.Text = "总贴签数:" + dsPrescriptionMenstruum.Count.ToString();
                txtNextbatchyi.Text = "批次:" + dsPrescriptionMenstruum[0].ScheduleName;
                string temp = dsPrescriptionMenstruum[0].BatchColor.Replace("System.Windows.Media.Color", "");
                txtNextbatchyi.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(temp));
                txtNextendqty.Text = "已贴签数: " + dsPrescriptionMenstruum[0].LabelCompleteQty.ToString();
                txtNextdurgryi.Text = "药品:" + dsPrescriptionDrug.DrugName + "(" + dsPrescriptionDrug.DrugSpec + ")";
            }
            else
            {
                txtNextryi.Text = "溶液名称:无";
                txtNextsumqty.Text = "总贴签数:无";
                txtNextbatchyi.Text = "批次:无";
                txtNextendqty.Text = "已贴签数:无 ";
                txtNextdurgryi.Text = "药品名称:无";
            }
        }
        #endregion
        #endregion
        #region 自动贴标事件

        //public void OnReceivePLCProtocolArgs(DsPrescriptionDetail _currentDsPrescriptionDetaile)
        //{
        //    ServerLog.Instance.MainLog.Error("感应.");
        //    //接收信息处，定时器时间进行赋值
        //    SysMemory.Instance.ReceiveInfoTime = DateTime.Now;
        //    try
        //    {
        //        bool isLastData = false;

        //        //获取队列中的消息，该方法按照先进先出原则返回消息对象
        //        _currentDsPrescriptionDetaile = msgQueue.Count > 0 ? msgQueue.Dequeue() as DsPrescriptionDetail : null;
        //        if (_currentDsPrescriptionDetaile != null)
        //        {
        //            #region 给打印流水号赋值
        //            SysMemory.Instance.PrintNum++;
        //            _currentDsPrescriptionDetaile.PrintNum = SysMemory.Instance.PrintNum;
        //            //打印时间
        //            _currentDsPrescriptionDetaile.PrintDateTime = DateTime.Now.ToString();
        //            #endregion
        //            //发送规格指令
        //            DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(x => x.MenstruumDrugID == _currentDsPrescriptionDetaile.DrugID);
        //            //改溶媒接收时间差
        //            _receivePLCTimeDiff = Convert.ToInt32(setting.ResponseDelayed) / 20;
        //            //打印机的打印延时
        //            Thread.Sleep(Convert.ToInt32(ConfigUtil.Instance.PrintTime));
        //            TimeSpan timeDiff = DateTime.Now - _receivePLCTime;
        //            if (timeDiff.TotalSeconds < _receivePLCTimeDiff)//小于时间差内再次接收到PLC信号，默认丢弃
        //                return;
        //            //换主药的提示
        //            if (OnMainDrugChange != null)
        //                OnMainDrugChange(_currentDsPrescriptionDetaile);

        //            bool IsPass = false;
        //            if (_currentDsPrescriptionDetaile.IsVision == 1)
        //            {
        //                ServerLog.Instance.MainLog.Error("感应");
        //                if (SysMemory.Instance.CurrentList != null && SysMemory.Instance.CurrentList.Count > 0)
        //                {
        //                    StringMessage resultmessage = new StringMessage();
        //                    for (int i = 0; i < SysMemory.Instance.CurrentList.Count; i++)
        //                    {
        //                        resultmessage.Value = DateTime.Now.ToString("HHmmss") + "," + _currentDsPrescriptionDetaile.ExtendDetail6;
        //                        SysMemory.Instance.CurrentList[i].EventArgs.Channel.Send(resultmessage);
        //                        ServerLog.Instance.MainLog.Error("发送第 [" + sendTimes + "] 次:" + resultmessage.Value);
        //                        sendTimes++;
        //                    }

        //                }

        //                DateTime cdt = DateTime.Now;
        //                while (true)
        //                {
        //                    string ret = SysMemory.Instance.curQueue.Count > 0 ? SysMemory.Instance.curQueue.Dequeue().ToString() : string.Empty;
        //                    if (!string.IsNullOrEmpty(ret))
        //                    {
        //                        ServerLog.Instance.MainLog.Info("处理数据:" + ret);
        //                        if (!ret.Contains("NG"))
        //                        {
        //                            IsPass = true;
        //                            ServerLog.Instance.MainLog.Error("成功第 【" + okTimes + "】 次");
        //                            okTimes++;
        //                        }
        //                        break;
        //                    }
        //                    TimeSpan ts = DateTime.Now.Subtract(cdt);
        //                    if (ts.TotalSeconds > 2)
        //                    {
        //                        ServerLog.Instance.MainLog.Info("WaitOutTime");//视觉测试拍照到识别最多180ms左右
        //                        break;
        //                    }
        //                    System.Threading.Thread.Sleep(100);
        //                }
        //            }
        //            if (_currentDsPrescriptionDetaile.IsVision == 0)
        //            {
        //                IsPass = true;
        //            }
        //            if (IsPass)
        //            {

        //                if (_currentDsPrescriptionDetaile != null)
        //                {
        //                    ServerLog.Instance.MainLog.Info("print: " + _currentDsPrescriptionDetaile.PrescriptionID);
        //                }
        //                else
        //                {
        //                    ServerLog.Instance.MainLog.Info("print");
        //                }
        //                #region  打印信息
        //                PrintLabel printLabel = new PrintLabel(_currentDsPrescriptionDetaile);
        //                printLabel.Print();
        //                #endregion
        //                //接收
        //                _receivePLCTime = DateTime.Now;
        //                //更新内存数据
        //                if (OnBatchLabelingArgs != null)
        //                {
        //                    OnBatchLabelingArgs(_currentDsPrescriptionDetaile);
        //                }
        //                //贴标到最后一条数据了，需要更换溶媒了
        //                if (isLastData && OnBatchCompleteArgs != null)
        //                {
        //                    OnBatchCompleteArgs(_currentDsPrescriptionDetaile);
        //                }
        //            }
        //            else
        //            {
        //                if (_currentDsPrescriptionDetaile != null)
        //                {
        //                    ServerLog.Instance.MainLog.Info("未处理准字号:" + _currentDsPrescriptionDetaile.ExtendDetail6 + "-" + _currentDsPrescriptionDetaile.PrescriptionID);
        //                    msgQueue.Enqueue(_currentDsPrescriptionDetaile);
        //                    if (null != OnBatchNGArgs)
        //                        OnBatchNGArgs(_currentDsPrescriptionDetaile);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string message = Util.ReturnExceptInfo(ex);
        //        ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
        //    }
        //}

        ///// <summary>
        /// 自动贴标
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAutoLabeling_Click(object sender, RoutedEventArgs e)
        {

            if (string.Compare(this.btnAutoLabeling.Tag.ToString(), "1") == 0)
            {

                if (_currentGroupDsPrescriptionDetail.Keys.Count > 0)
                {
                    //默认取第一个字典数据
                    string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
                    _dicCurrentKey = index;
                    List<DsPrescriptionDetail> lstPrescription = _currentGroupDsPrescriptionDetail[index].Where(p => p.PrescriptionStatus == "0").OrderBy(x => x.IsBranch).ThenBy(x => x.Quality).ToList();
                    // List<DsPrescriptionDetail> tempLstPrescription = lstPrescription.Where(p => p.IsMenstruum == 0).ToList();
                    List<DsPrescriptionDetail> tempLstPrescription = lstPrescription.Where(p => p.IsMenstruum == 0).OrderBy(t => t.DrugID).ToList();
                    LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas = lstPrescription;
                    foreach (DsPrescriptionDetail item in tempLstPrescription)
                    {
                        //当前贴标溶媒批次
                        _currentScheduleID = item.ScheduleID;


                        LabelQueueProc.Instance.TaskProc(item);
                    }
                    PrintLabel printLabel = new PrintLabel(tempLstPrescription[0]);
                    tempLstPrescription[0].PrintDateTime= DateTime.Now.ToString();
                    printLabel.Print1();
                    //foreach (DsPrescriptionDetail item in tempLstPrescription)
                    //{
                    //    LabelQueueProc.Instance.OnReceivePLCProtocolArgs(null, null);
                    //}
                    this.btnAutoLabeling.Tag = "0";
                    this.btnAutoLabeling.Content = "停止贴签";
                    //if (tempLstPrescription.Count > 0)
                    //{
                    //    SendRMJMsg(tempLstPrescription[0]);
                    //}
                    #region  之前的逻辑01(启动) =》03（位置）=》 02(高度)
                    ////01(启动) 
                    //byte[] buff = FactoryCommand.StartCmd();
                    //SerialAgrMian.Instance.AddSendQueue(buff);
                    //DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.ScheduleID == tempLstPrescription[0].DrugID);
                    ////左标签位置，右标签位置 03（位置）
                    //byte[] buffTime = FactoryCommand.SpecWidthCmd(setting);                 
                    //SerialAgrMian.Instance.AddSendQueue(buffTime);
                    ////贴标高度，贴标延时，感应延时02(高度)
                    //byte[] buffHeght = FactoryCommand.SpecCmd(setting);                   
                    //SerialAgrMian.Instance.AddSendQueue(buffHeght);
                    #endregion
                    #region 现在的逻辑03（位置）=》02(高度)=》 01(启动)
                    DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == tempLstPrescription[0].DrugID);
                    //左标签位置，右标签位置 03（位置）
                    byte[] buffTime = FactoryCommand.SpecWidthCmd(setting);
                    SerialAgrMian.Instance.AddSendQueue(buffTime);
                    //贴标高度，贴标延时，感应延时02(高度)
                    byte[] buffHeght = FactoryCommand.SpecCmd(setting);
                    SerialAgrMian.Instance.AddSendQueue(buffHeght);
                    //01(启动) 
                    byte[] buff = FactoryCommand.StartCmd();
                    SerialAgrMian.Instance.AddSendQueue(buff);
                    #endregion

                    //给定时器赋值；若20s后无操作，自动停止
                    SysMemory.Instance.ReceiveInfoTime = DateTime.Now;
                    //string temp = tempLstPrescription[0].BatchColor.Replace("System.Windows.Media.Color", "");
                    //string indexNext = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 1);
                    //if (!string.IsNullOrWhiteSpace(indexNext))
                    //{
                    //    List<DsPrescriptionDetail> lstNextPrescription = _currentGroupDsPrescriptionDetail[indexNext];
                    //    List<DsPrescriptionDetail> tempNextPrescription = lstNextPrescription.Where(p => p.IsMenstruum == 0).ToList();
                    //    string tempNext = tempNextPrescription[0].BatchColor.Replace("System.Windows.Media.Color", "");

                    //    SendSmallDisplay(tempLstPrescription[0].DrugName, tempLstPrescription.Count.ToString(), tempLstPrescription[0].ScheduleName, (tempLstPrescription.Count - tempLstPrescription[0].LabelCompleteQty).ToString(), "false", tempNextPrescription[0].DrugName, tempNextPrescription.Count.ToString(), tempNextPrescription[0].ScheduleName, (tempNextPrescription.Count - tempNextPrescription[0].LabelCompleteQty).ToString(), tempLstPrescription[0].DrugName, tempNextPrescription[0].DrugName, temp, tempNext);
                    //}
                    //else
                    //{
                    //    SendSmallDisplay(tempLstPrescription[0].DrugName, tempLstPrescription.Count.ToString(), tempLstPrescription[0].ScheduleName, (tempLstPrescription.Count - tempLstPrescription[0].LabelCompleteQty).ToString(), "false", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, temp, string.Empty);
                    //}
                    //小屏
                    SmallScreenShow();
                }
            }
            else
            {
                //如果队列不为空，则清空队列
                if (LabelQueueProc.Instance.QueueCount > 0)
                {
                    LabelQueueProc.Instance.ClearQueue();
                }
                byte[] buff = FactoryCommand.StopCmd();
                SerialAgrMian.Instance.AddSendQueue(buff);
                this.btnAutoLabeling.Tag = "1";
                this.btnAutoLabeling.Content = "自动贴签";
                SysMemory.Instance.ReceiveInfoTime = default(DateTime);//定时器停掉
            }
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
                //List<DsPrescriptionDetail> dictTemp = _currentGroupDsPrescriptionDetail[_dicCurrentKey];
                //DsPrescriptionDetail temp = dictTemp.FirstOrDefault(p => p.DrugID == detail.DrugID && p.ScheduleID == detail.ScheduleID);
                _currentGroupDsPrescriptionDetail[_dicCurrentKey].Where(p => p.PrescriptionID == detail.PrescriptionID).ForEach(t => { t.PrescriptionStatus = "2"; t.LabelCompleteQty++; });
                DsPrescriptionDetail temp = _currentGroupDsPrescriptionDetail[_dicCurrentKey].FirstOrDefault(p => p.PrescriptionID == detail.PrescriptionID && p.IsMenstruum == 1);
                if (temp == null) return;
                //temp.LabelCompleteQty++;
                //temp.PrescriptionStatus = "2";
                //temp.FinishTime = System.DateTime.Now;//溶媒关联出信息
                //当前界面数据更新
                Dispatcher.BeginInvoke((Action)delegate
                {
                    MenstruumGroup tiemp = CurrentMenstruumGroup.FirstOrDefault(p => p.MenstruumDrugId == _dicCurrentKey);
                    tiemp.CurrentCountQty++;
                    this.dgSolventList.Items.Refresh();
                });
                detail.PrintUserName = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
                if (_dsPrescriptionDetailBusiness.UpdateDsPrescription(detail))
                {
                    App.Current.Dispatcher.BeginInvoke((System.Action)(() =>
                    {
                        int completeNum = int.Parse(this.lblComplete.Text);
                        completeNum++;
                        this.lblComplete.Text = completeNum.ToString();
                        int Currentendqty = int.Parse(this.txtCurrentendqty.Content.ToString());
                        Currentendqty++;
                        //this.txtCurrentendqty.Text = Currentendqty.ToString();
                        this.txtCurrentendqty.Content = Currentendqty.ToString();
                        this.dgSolventList.Items.Refresh();
                    }));
                    //保存贴标记录
                    //SaveLabelRecord(temp);
                    //开始回传
                    //CallBackStatus(detail);
                    WriteBack.Instance.AddQueue(detail);
                    //回传状态给Pivas
                }

            }
            catch (Exception)
            {
                throw;
            }
        }
        void OnMainDrugChange(object sender)
        { }
        public delegate void delegate1();//定义委托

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
            MainToolUtil.VoiceMessage("溶媒异常！");
        }
        void OnBatchTDArgs(object sender)
        {
            MainToolUtil.VoiceMessage("溶媒间距太小");
        }
        /// <summary>
        /// 本溶媒完成事件
        /// </summary>
        /// <param name="sender"></param>
        private void OnBatchCompleteArgs(object sender)
        {
            Thread.Sleep(100);//先等上一个回传完成
            try
            {
                DsPrescriptionDetail detail = sender as DsPrescriptionDetail;
                //更新数据库
                List<DsPrescriptionDetail> lstPrescription = _currentGroupDsPrescriptionDetail[_dicCurrentKey];
                //获取第一组溶媒信息Id
                string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
                //移除第一组溶媒信息
                this._currentGroupDsPrescriptionDetail.Remove(index);
                //移除界面溶媒信息
                //获取当前第一组溶媒信息
                string indexNext = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
                if (!string.IsNullOrWhiteSpace(indexNext))
                {
                    SysMemory.Instance.FzPrintNum = 0;
                    MainToolUtil.VoiceMessage(" 请 换 筐 ！");
                    //如果队列不为空，则清空队列
                    if (LabelQueueProc.Instance.QueueCount > 0)
                    {
                        LabelQueueProc.Instance.ClearQueue();
                    }

                    _dicCurrentKey = indexNext;
                    Dispatcher.BeginInvoke(DispatcherPriority.Normal, new delegate1(UpdateUI));
                    List<DsPrescriptionDetail> lstNextPrescription = _currentGroupDsPrescriptionDetail[_dicCurrentKey].Where(p => p.PrescriptionStatus == "0").OrderBy(x => x.IsBranch).ThenBy(x => x.Quality).ToList();
                    DsPrescriptionDetail nextPrescription = lstNextPrescription[0];
                    //  MainToolUtil.VoiceMessage("请 更 改 发 药 批 次" + nextPrescription.ScheduleName);
                    if (string.Compare(_currentScheduleID, nextPrescription.ScheduleID) != 0)
                    {
                        //打印小标签
                        //PrintSamll(_currentScheduleID);
                        _currentScheduleID = nextPrescription.ScheduleID;
                    }
                    LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas = lstNextPrescription;
                    List<DsPrescriptionDetail> tempLstPrescription = lstNextPrescription.Where(p => p.IsMenstruum == 0).ToList();
                    foreach (DsPrescriptionDetail item in tempLstPrescription)
                    {
                        //当前贴标溶媒批次
                        _currentScheduleID = item.ScheduleID;
                        LabelQueueProc.Instance.TaskProc(item);
                    }
                    //先等上一个贴完再发参数
                    Thread.Sleep(ConfigUtil.Instance.StopTime);
                    #region 换溶媒的逻辑03（位置）=》02(高度)=》 01(启动)
                    //此时需要变更宽度
                    DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == tempLstPrescription[0].DrugID);
                    //左标签位置，右标签位置03（位置）
                    byte[] buffTime = FactoryCommand.SpecWidthCmd(setting);
                    SerialAgrMian.Instance.AddSendQueue(buffTime);
                    //贴标高度，贴标延时，感应延时02(高度)
                    byte[] buffHeght = FactoryCommand.SpecCmd(setting);
                    SerialAgrMian.Instance.AddSendQueue(buffHeght);
                    //01(启动) 
                    byte[] buff = FactoryCommand.StartCmd();
                    SerialAgrMian.Instance.AddSendQueue(buff);
                    #endregion
                    //小屏
                    SmallScreenShow();
                }
                else
                {
                    SysMemory.Instance.FzPrintNum = 0;
                    //获取到溶媒分组信息
                    MenstruumGroup menstrnGroup = CurrentMenstruumGroup.FirstOrDefault(p => p.MenstruumDrugId == detail.DrugID);
                    this.Dispatcher.BeginInvoke((Action)delegate
                    {
                        //this.btnAutoLabeling.Tag = "1";
                        //this.btnAutoLabeling.Content = "自动贴标";
                        ////获取到溶媒分组信息
                        ////MenstruumGroup menstrnGroup = CurrentMenstruumGroup.FirstOrDefault(p => p.MenstruumDrugId == detail.DrugID);
                        ////CurrentMainDrugs.Remove(CurrentMainDrugs.FirstOrDefault(p => p.DrugId == menstrnGroup.MainDrugId));
                        bool isdp = false;
                        //string ScheduleName = ConfigUtil.Instance.ScheduleName;
                        //string[] ScheduleNames = ScheduleName.Split(',');
                        //foreach (var n in ScheduleNames)
                        //{
                        //    if (this.cbBatchID.Text.Contains(n))
                        //    {
                        //        isdp = true;
                        //        break;
                        //    }
                        //}
                        IDrawerControl btn = null;
                        //IDrawerControl btn = SysMemory.Instance.MenoryMainDrugs[menstrnGroup.MainDrugId + "-" + menstrnGroup.ScheduleId ];
                        if (isdp)
                            btn = SysMemory.Instance.MenoryMainDrugs[menstrnGroup.MainDrugId + "-" + menstrnGroup.ScheduleId + "-" + menstrnGroup.WarkAreaName + "-" + menstrnGroup.Pharmacology+"-"+ menstrnGroup.Quality + "-" + menstrnGroup.IsHistory];
                        else
                            btn = SysMemory.Instance.MenoryMainDrugs[menstrnGroup.MainDrugId + "-" + menstrnGroup.ScheduleId + "-" + menstrnGroup.Pharmacology+"-" + menstrnGroup.Quality + "-" + menstrnGroup.IsHistory];

                        this.listWrapPanel.Items.Remove(btn);
                        this.listWrapPanel.Items.Refresh();
                        //列表清空
                        CurrentMenstruumGroup.Clear();
                        this.dgSolventList.Items.Refresh();
                    });

                    //通过主药Id去删除对象
                    MainDrugGroup mainDrug = CurrentMainDrugs.FirstOrDefault(p => p.DrugId == menstrnGroup.MainDrugId);
                    int CurrentMainDrugIndex = CurrentMainDrugs.IndexOf(mainDrug);
                    CurrentMainDrugs.Remove(mainDrug);
                    MainToolUtil.VoiceMessage(" 请 换 筐 ！");

                    if (!string.IsNullOrEmpty(mainDrug.IsHistory))
                    {
                        stropAuto(CurrentMainDrugIndex);
                    }
                    else
                    {
                        
                        MainDrugGroup maiGroup = CurrentMainDrugs.Where(x => x.IsHistory == "").FirstOrDefault();
                        if (null != maiGroup)
                        {
                           
                            CurrentMainDrugIndex = CurrentMainDrugs.IndexOf(maiGroup);
                            ServerLog.Instance.MainLog.Info("33:" + CurrentMainDrugIndex.ToString());
                            this.Dispatcher.BeginInvoke((Action)delegate
                            {
                                ////InitIndex();
                                //如果选择中间，则是该主药移除掉以后，下一个主药的index还是和这个溶媒一样
                                if (CurrentMainDrugIndex < CurrentMainDrugs.Count)
                                {
                                    ServerLog.Instance.MainLog.Info("中间:" + maiGroup.DrugId);
                                    SelectFirstIndex(CurrentMainDrugIndex, true);
                                    Auto();
                                }
                                else//如果选择的是最后一个主药，下一个主药就默认是第一个(Index为0的)
                                {
                                    ServerLog.Instance.MainLog.Info("最后:" + maiGroup.DrugId);
                                    SelectFirstIndex(0, true);
                                    Auto();
                                }
                            });
                        }

                        //Log4netManager.WriteInfo("发送针剂消息");
                        // SendZJKBMsg(_currentPrescriptionDetail.Where(p => p.DrugID == detail.DrugID && p.ScheduleID == detail.ScheduleID).ToList());
                        //小打印机
                        //PrintSamll(_currentScheduleID);
                        else
                        {
                            stropAuto(CurrentMainDrugIndex);
                           
                        }
                    }

                    ////重新赋值索引
                    //this.Dispatcher.BeginInvoke((Action)delegate
                    //{
                    //    ////InitIndex();
                    //    //如果选择中间，则是该主药移除掉以后，下一个主药的index还是和这个溶媒一样
                    //    if (CurrentMainDrugIndex < CurrentMainDrugs.Count)
                    //        SelectFirstIndex(CurrentMainDrugIndex, false);
                    //    else//如果选择的是最后一个主药，下一个主药就默认是第一个(Index为0的)
                    //        SelectFirstIndex(0, false);
                    //});


                    //Log4netManager.WriteInfo("发送针剂消息");
                    // SendZJKBMsg(_currentPrescriptionDetail.Where(p => p.DrugID == detail.DrugID && p.ScheduleID == detail.ScheduleID).ToList());

                    //小打印机
                    //PrintSamll(_currentScheduleID);

                    //MainToolUtil.VoiceMessage("当前主药贴标完成， 请 确 认 ！");
                    ////等待贴标完成后，溶媒出来
                    //Thread.Sleep(ConfigUtil.Instance.StopTime);
                    ////完成贴标//221201.传送带不停
                    //byte[] buff = FactoryCommand.StopCmd();
                    //SerialAgrMian.Instance.AddSendQueue(buff);
                    ////重新赋初始值
                    //SysMemory.Instance.ReceiveInfoTime = default(DateTime);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void stropAuto(int CurrentMainDrugIndex)
        {
            //重新赋值索引
            this.Dispatcher.BeginInvoke((Action)delegate
            {
                this.btnAutoLabeling.Tag = "1";
                this.btnAutoLabeling.Content = "自动贴签";
                btnSearch.IsEnabled = true;
              
                ////InitIndex();
                //如果选择中间，则是该主药移除掉以后，下一个主药的index还是和这个溶媒一样
                if (CurrentMainDrugIndex < CurrentMainDrugs.Count)
                {
                    SelectFirstIndex(CurrentMainDrugIndex, false);
                }
                else//如果选择的是最后一个主药，下一个主药就默认是第一个(Index为0的)
                {
                    SelectFirstIndex(0, false);
                }
            });
            //等待贴标完成后，溶媒出来
            Thread.Sleep(ConfigUtil.Instance.StopTime);
            //完成贴标//221201.传送带不停
            byte[] buff = FactoryCommand.StopCmd();
            SerialAgrMian.Instance.AddSendQueue(buff);
            //重新赋初始值
            SysMemory.Instance.ReceiveInfoTime = default(DateTime);
        }
        private void Auto()
        {
            if (_currentGroupDsPrescriptionDetail.Keys.Count > 0)
            {
                string key = _dicCurrentKey = Extend.DictionaryKeyByIndex(_currentGroupDsPrescriptionDetail, 0);
                List<DsPrescriptionDetail> list = _currentGroupDsPrescriptionDetail[key].Where((DsPrescriptionDetail p) => p.PrescriptionStatus == "0").OrderBy(x => x.ExtendDetail1).OrderByDescending(x => x.IsBranch).ThenBy(x => x.Quality).ToList();
                LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas = list;
                List<DsPrescriptionDetail> tempLstPrescription = list.Where((DsPrescriptionDetail p) => p.IsMenstruum == 0).ToList();
                //先等上一个贴完再发参数
                Thread.Sleep(ConfigUtil.Instance.SendTime);
                foreach (DsPrescriptionDetail item in tempLstPrescription)
                {
                    _currentScheduleID = item.ScheduleID;
                    LabelQueueProc.Instance.TaskProc(item);
                }
                //foreach (DsPrescriptionDetail item in tempLstPrescription)
                //{
                //    LabelQueueProc.Instance.OnReceivePLCProtocolArgs(null, null);
                //}
               
                #region 换溶媒的逻辑03（位置）=》02(高度)=》 01(启动)

                //此时需要变更宽度
                DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == tempLstPrescription[0].DrugID);
                if (null == setting)
                {
                    Thread.Sleep(ConfigUtil.Instance.StopTime);
                    Send.SendStopProtocol();
                    MainToolUtil.VoiceMessage("新溶媒未设置参数！");
                    Dispatcher.BeginInvoke((Action)delegate
                    {
                        MsgView msg = new MsgView();
                        msg.msg = "新溶媒，请设置相关参数!";
                        msg.ShowDialog();
                        btnAutoLabeling.Tag = "1";
                        btnSearch.IsEnabled = true;
                        
                        btnAutoLabeling.Content = "自动贴签";
                    });
                    return;
                }
                //左标签位置，右标签位置03（位置）
                byte[] buffTime = FactoryCommand.SpecWidthCmd(setting);
                SerialAgrMian.Instance.AddSendQueue(buffTime);
                //贴标高度，贴标延时，感应延时02(高度)
                byte[] buffHeght = FactoryCommand.SpecCmd(setting);
                SerialAgrMian.Instance.AddSendQueue(buffHeght);
                //01(启动) 
                byte[] buff = FactoryCommand.StartCmd();
                SerialAgrMian.Instance.AddSendQueue(buff);
                #endregion


                SmallScreenShow();
            }
        }

        #endregion
        #region 更新界面
        private void UpdateUI()
        {
            InitGroupPrescriptionData();
        }
        #endregion
        #region 保存贴标记录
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
            _dsRecordBusiness.AddRecord(record);
            ServerLog.Instance.MainLog.Info(string.Format("保存贴标记录：{0}；结果：{1}", detail.PrescriptionID, detail.PrescriptionStatus));
        }
        #endregion

        //#region 发送消息给针剂
        ///// <summary>
        ///// 发送针剂取药信息
        ///// </summary>
        ///// <param name="detailDatas"></param>
        //private void SendZJKBMsg(List<DsPrescriptionDetail> detailDatas)
        //{
        //    try
        //    {
        //        #region 针剂头
        //        TCPSendZJCommand command = new TCPSendZJCommand();
        //        command.MessageType = "2";
        //        command.IsCrowd = true;
        //        command.SendTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        //        command.SendToMachineType = "9";
        //        command.SendToIP = "127.0.0.1";
        //        #endregion
        //        #region 空包头
        //        TCPSendZJCommand commandKb = new TCPSendZJCommand();
        //        commandKb.MessageType = "2";
        //        commandKb.IsCrowd = true;
        //        commandKb.SendTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        //        //发送给空包打印机
        //        commandKb.SendToMachineType = "15";
        //        commandKb.SendToIP = "127.0.0.1";
        //        #endregion
        //        //获得所有处方的ID
        //        string[] list = new string[detailDatas.Count];
        //        for (int i = 0; i < detailDatas.Count; i++)
        //        {
        //            list[i] = detailDatas[i].PrescriptionID;
        //        }
        //        #region 得到所有数量
        //        List<DsPrescriptionDetail> czDrugInfos = new List<DsPrescriptionDetail>();
        //        foreach (string prescriptionId in list)
        //        {
        //            //得到所有处方的非溶媒子信息
        //            List<DsPrescriptionDetail> presDatas = this._currentPrescriptionDetail.Where(p => p.PrescriptionID == prescriptionId && p.IsMenstruum != 0).ToList();
        //            czDrugInfos.AddRange(presDatas);
        //        }
        //        #endregion
        //        //去掉只发送主药 p.DrugID == _currentSelectMainDrug;
        //        List<DsPrescriptionDetail> lstTemp = czDrugInfos.Where(p => p.PrescriptionID.In<string>(list)).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(ss => new DsPrescriptionDetail
        //        {
        //            Qty = ss.Sum(z => (int)z.Quantity),
        //            PrescriptionStatus = ss.First().PrescriptionStatus,
        //            DrugName = ss.First().DrugName,
        //            DrugID = ss.First().DrugID,
        //            DrugSPEC = ss.First().DrugSPEC,
        //            IsMenstruum = ss.First().IsMenstruum,
        //            ScheduleName = ss.First().ScheduleName,
        //            ScheduleID = ss.First().ScheduleID,
        //            Diagnostic = ss.First().Diagnostic
        //        }).ToList();
        //        foreach (DsPrescriptionDetail item in lstTemp)
        //        {
        //            if (item.IsMenstruum != 0)
        //            {
        //                #region 针剂内容
        //                Data d = new Data();
        //                d.DrugId = item.DrugID;
        //                //d.Qty = item.UseQty;
        //                d.ScheduleID = item.ScheduleName;
        //                d.DrugName = item.DrugName;
        //                if (!string.IsNullOrWhiteSpace(item.DrugAttribute))
        //                {
        //                    d.DrugAttribute = item.DrugAttribute;
        //                }
        //                else
        //                {
        //                    d.DrugAttribute = "0";
        //                }
        //                d.SendMachineType = "TBJ";
        //                d.PrintNum = _currentPrintSerial;
        //                command.Datas.Add(d);
        //                #endregion
        //                #region 空包内容
        //                if (item.IsMenstruum == 1)
        //                {
        //                    Data kb = new Data();
        //                    kb.DrugId = item.DrugID;
        //                    kb.ScheduleName = item.ScheduleName;
        //                    kb.ScheduleID = item.ScheduleID;
        //                    kb.DrugName = item.DrugName;
        //                    kb.SendMachineType = "TBJ";
        //                    kb.MachineChildType = "KB";
        //                    kb.StartTime = startTime;
        //                    kb.FinishTime = endTime;
        //                    commandKb.Datas.Add(kb);
        //                }
        //                #endregion
        //            }
        //        }
        //        #region 发送针剂内容
        //        string msg = JSON.ToJSON(command);
        //        TCPClientManage.Instance.SendMsg(msg);
        //        #endregion
        //        #region 发送给空包内容
        //        string msgKb = JSON.ToJSON(commandKb);
        //        TCPClientManage.Instance.SendMsg(msgKb);
        //        #endregion
        //        czDrugInfos = new List<DsPrescriptionDetail>();
        //        //打印
        //        StartSmallPrint(lstTemp);

        //        //保存本序号
        //        int printSerial = int.Parse(_currentPrintSerial);
        //        printSerial++;
        //        _currentPrintSerial = printSerial.ToString();
        //        _dsPrintSerial.PrintNum = printSerial.ToString();
        //        _dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
        //    }
        //    catch (Exception ex)
        //    {
        //        ServerLog.Instance.MainLog.Info("发送针剂失败："+ ex);
        //        //throw;
        //    }
        //}
        //#endregion

        //#region 发送消息给溶媒架
        ///// <summary>
        ///// 发送溶媒架信息
        ///// </summary>
        ///// <param name="detailData"></param>
        //private void SendRMJMsg(DsPrescriptionDetail detailData)
        //{
        //    if (detailData == null) return;
        //    TCPSendZJCommand command = new TCPSendZJCommand();
        //    command.MessageType = "2";
        //    command.IsCrowd = true;
        //    command.SendTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        //    command.SendToMachineType = "4";
        //    command.SendToIP = OwnerUser.Instance.CurrentMachine.NetworkIP;
        //    Data d = new Data();
        //    d.DrugId = detailData.DrugID;
        //    // d.Qty = detailData.UseQty;
        //    d.MachineChildType = "RM";
        //    d.ScheduleID = detailData.ScheduleID;
        //    command.Datas.Add(d);
        //    string msg = JSON.ToJSON(command);
        //    TCPClientManage.Instance.SendMsg(msg);
        //    //TCPSendManagerProc.Instance.TaskProc(msg);
        //}
        //#endregion

        #region 小打印机打印
        /// <summary>
        /// 小打印机
        /// </summary>
        /// <param name="currentScheduleID"></param>
        private void PrintSamll(string currentScheduleID)
        {
            List<DsPrescriptionDetail> tempList = _currentPrescriptionDetail.Where(p => p.ScheduleID == currentScheduleID).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(ss => new DsPrescriptionDetail
            {
                Qty = ss.Sum(z => Convert.ToInt32(System.Text.RegularExpressions.Regex.Replace(z.Quality, @"[^0-9]+", ""))),//提取数字，转换成数字，求和
                PrescriptionStatus = ss.First().PrescriptionStatus,
                DrugName = ss.First().DrugName,
                DrugID = ss.First().DrugID,
                DrugSpec = ss.First().DrugSpec,
                IsMenstruum = ss.First().IsMenstruum,
                ScheduleName = ss.First().ScheduleName,
                ScheduleID = ss.First().ScheduleID,
                Diagnostic = ss.First().Diagnostic
            }).ToList();
            //保存本序号
            int printSerial = int.Parse(_currentPrintSerial);
            printSerial++;
            _currentPrintSerial = printSerial.ToString();
            _dsPrintSerial.PrintNum = printSerial.ToString();
            _dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
            //打印小标签
            // StartSmallPrint(tempList);
        }
        /// <summary>
        /// 小打印机打印条码
        /// </summary>
        /// <param name="labelInfoDatas"></param>
        private void StartSmallPrint(List<DsPrescriptionDetail> labelInfoDatas)
        {
            try
            {
                SmallPrint.Instance.Close();
                //打印机串口打开
                SmallPrint.Instance.Open();
                //设置对其方式
                SmallPrint.Instance.SetAlignment(Alignment.CENTER_ALIGN);
                //设置字体
                SmallPrint.Instance.SetAlignment(Alignment.LEFT_ALIGN);
                //设置字体
                // SmallPrint.Instance.PrintString("--------------------------------");
                foreach (DsPrescriptionDetail item in labelInfoDatas)
                {
                    SmallPrint.Instance.SetFontSize(0, 0);
                    SmallPrint.Instance.PrintString("********************************");
                    SmallPrint.Instance.SetFontSize(1, 0);
                    SmallPrint.Instance.PrintString("序列号：" + _currentPrintSerial);
                    SmallPrint.Instance.SetFontSize(0, 0);
                    SmallPrint.Instance.PrintString("批次：" + item.ScheduleName);
                    SmallPrint.Instance.PrintString("名称：" + item.DrugName);
                    SmallPrint.Instance.PrintString("规格：" + item.DrugSpec);
                    SmallPrint.Instance.PrintString("数量：" + item.UseQty.ToString());
                    SmallPrint.Instance.PrintString("********************************");
                }
                ////切纸,半切纸
                SmallPrint.Instance.CutPaper(0);
                ////让纸往前面推一段时间，将上一张纸推出来；
                //设置自动返回
                SmallPrint.Instance.SetAutoReturnState();
                //回调结果没来之前我就等待
                int n = 0;
                //等待回调
                while (!SmallPrint.Instance.IsCallBackComple)
                {
                    Thread.Sleep(100);
                    n++;
                    //3s还没有完成，那就应该跳出来了；不然要卡界面了;用户体验不好
                    if (n > 20)
                    {
                        break;
                    }
                }
                //这是把回调状态重置为false
                SmallPrint.Instance.IsCallBackComple = false;
                //如果这时候有状态（），那么就将状态打印出来；缺纸
                if (!string.IsNullOrEmpty(SmallPrint.Instance.receivStatus))
                {
                    MessageBox.Show(SmallPrint.Instance.receivStatus);
                    //缺纸状态重置为空；
                    SmallPrint.Instance.receivStatus = "";
                    //为空，就不再继续往下执行
                    return;
                }
                //关闭打印机串口
                SmallPrint.Instance.Close();
            }
            catch (Exception ex)
            {
                //OwnerLog.Instance.MainLog.Info(ex.Message + ex.StackTrace);
            }
        }
        #endregion
        #region 小屏幕显示更新--还有BUG未修复
        /// <summary>
        /// 修改小屏的参数数据信息
        /// </summary>
        private void SendSmallDisplay(string currentName, string currentCount, string currentBatch, string currentWaitCount,
            string isChange, string nextName, string nextCount, string nextBatch, string nextWaitCount, string currentDrugName, string nextDrugName, string currentColor, string nextColor)
        {
            currentDrugName = mainDrugName;
            nextDrugName = mainDrugName;
            byte[] buffName = ConvertUtil.StrToGB(string.Format("t0.txt=\"{0}\"", "溶媒：" + currentName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffName);
            byte[] buffCount = ConvertUtil.StrToGB(string.Format("t1.txt=\"{0}\"", "总贴签数：" + currentCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffCount);
            byte[] buffWaitCount = ConvertUtil.StrToGB(string.Format("t2.txt=\"{0}\"", "待贴签数：" + currentWaitCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffWaitCount);
            byte[] buffBatch = ConvertUtil.StrToGB(string.Format("t3.txt=\"{0}\"", "批次名称：" + currentBatch));
            SmallDisPlaySerialPortService.Instance.SendContent(buffBatch);
            byte[] buffDrugName = ConvertUtil.StrToGB(string.Format("t4.txt=\"{0}\"", "药品名称：" + currentDrugName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffDrugName);
            byte[] buffIsChange = ConvertUtil.StrToGB(string.Format("t5.txt=\"{0}\"", "是否换筐：" + isChange));
            SmallDisPlaySerialPortService.Instance.SendContent(buffIsChange);
            byte[] buffNextName = ConvertUtil.StrToGB(string.Format("t6.txt=\"{0}\"", "下一溶媒：" + nextName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextName);
            byte[] buffNextCount = ConvertUtil.StrToGB(string.Format("t7.txt=\"{0}\"", "总贴签数：" + nextCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextCount);
            byte[] buffNextWaitCount = ConvertUtil.StrToGB(string.Format("t8.txt=\"{0}\"", "待贴签数：" + nextCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextWaitCount);
            byte[] buffNextBatch = ConvertUtil.StrToGB(string.Format("t9.txt=\"{0}\"", "批次名称：" + nextBatch));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextBatch);
            byte[] buffNextDrugName = ConvertUtil.StrToGB(string.Format("t10.txt=\"{0}\"", "药品名称：" + nextDrugName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextDrugName);
            byte[] buffCurrColor = ConvertUtil.StrToGB(string.Format("t0.pco={0}", currentColor));
            SmallDisPlaySerialPortService.Instance.SendContent(buffCurrColor);
            byte[] buffNextColor = ConvertUtil.StrToGB(string.Format("t6.pco={0}", nextColor));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextColor);
        }
        #endregion
        #region 小屏幕显示
        /// <summary>
        /// 修改小屏的参数数据信息
        /// </summary>

        void SmallScreenShow()
        {

            if (_currentGroupDsPrescriptionDetail.Keys.Count > 0)
            {
                string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
                List<DsPrescriptionDetail> lstDetail = _currentGroupDsPrescriptionDetail[index];
                if (lstDetail.Count > 0)
                {
                    List<DsPrescriptionDetail> dsPrescriptionMenstruum = _currentGroupDsPrescriptionDetail[index].Where(p => p.IsMenstruum == 0).ToList();
                    DsPrescriptionDetail dsPrescriptionDrug = _currentGroupDsPrescriptionDetail[index].FirstOrDefault(p => p.IsMenstruum == 1);
                    SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t0.txt=\"{0}\"", "溶媒：" + dsPrescriptionMenstruum[0].DrugName + "  " + dsPrescriptionMenstruum[0].DrugSpec)));
                    if(null != dsPrescriptionDrug)
                        SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t1.txt=\"{0}\"", "主药：" + dsPrescriptionDrug.DrugName)));
                    else
                        SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t1.txt=\"{0}\"", "主药：无" )));
                    SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t2.txt=\"{0}\"", "对应溶媒数量：" + dsPrescriptionMenstruum.Count.ToString())));
                }
            }
            else
            {
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t0.txt=\"{0}\"", "溶媒：无")));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t1.txt=\"{0}\"", "主药：无")));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t2.txt=\"{0}\"", "对应溶媒数量：无")));
            }

            if (_currentGroupDsPrescriptionDetail.Keys.Count > 1)
            {
                string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 1);
                if (string.IsNullOrWhiteSpace(index)) { return; }
                List<DsPrescriptionDetail> dsPrescriptionMenstruum = _currentGroupDsPrescriptionDetail[index].Where(p => p.IsMenstruum == 0).ToList();
                DsPrescriptionDetail dsPrescriptionDrug = _currentGroupDsPrescriptionDetail[index].FirstOrDefault(p => p.IsMenstruum == 1);
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t3.txt=\"{0}\"", "溶媒：" + dsPrescriptionMenstruum[0].DrugName + "  " + dsPrescriptionMenstruum[0].DrugSpec)));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t4.txt=\"{0}\"", "主药：" + dsPrescriptionDrug.DrugName)));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t5.txt=\"{0}\"", "对应溶媒数量：" + dsPrescriptionMenstruum.Count.ToString())));
            }
            else
            {
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t3.txt=\"{0}\"", "溶媒：无")));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t4.txt=\"{0}\"", "主药：无")));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t5.txt=\"{0}\"", "对应溶媒数量：无")));
            }


            //List<DsPrescriptionDetail> dsPrescriptionMenstruum = new List<DsPrescriptionDetail>();
            //DsPrescriptionDetail dsPrescriptionDrug = new DsPrescriptionDetail();
            //if (_currentGroupDsPrescriptionDetail.Keys.Count >= 1)
            //{
            //    string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
            //    dsPrescriptionMenstruum = _currentGroupDsPrescriptionDetail[index].Where(p => p.IsMenstruum == 0).ToList();
            //    dsPrescriptionDrug = _currentGroupDsPrescriptionDetail[index].FirstOrDefault(p => p.IsMenstruum == 1);
            //}
            //SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t0.txt=\"{0}\"", "溶媒：" + dsPrescriptionMenstruum[0].DrugName + "  " + dsPrescriptionMenstruum[0].DrugSPEC)));
            //SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t1.txt=\"{0}\"", "主药：" + dsPrescriptionDrug.DrugName)));
            //SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t2.txt=\"{0}\"", "对应溶媒数量：" + dsPrescriptionMenstruum.Count.ToString())));

            //if (_currentGroupDsPrescriptionDetail.Keys.Count >= 2)
            //{
            //    string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 1);
            //    dsPrescriptionMenstruum = _currentGroupDsPrescriptionDetail[index].Where(p => p.IsMenstruum == 0).ToList();
            //    dsPrescriptionDrug = _currentGroupDsPrescriptionDetail[index].FirstOrDefault(p => p.IsMenstruum == 1);
            //}
            //SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t3.txt=\"{0}\"", "溶媒：" + dsPrescriptionMenstruum[0].DrugName + "  " + dsPrescriptionMenstruum[0].DrugSPEC)));
            //SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t4.txt=\"{0}\"", "主药：" + dsPrescriptionDrug.DrugName)));
            //SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t5.txt=\"{0}\"", "对应溶媒数量：" + dsPrescriptionMenstruum.Count.ToString())));


        }
        #endregion

        #region 回传状态给Pivas
        void CallBackStatus(DsPrescriptionDetail pre)
        {
            string pUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
            string pPreId = pre.Extended1;
            int errorno = 0;
            string erromsg = "";
            CheckPreCALL(pPreId, pUserId, 5, out errorno, out erromsg);
        }
        public void CheckPreCALL(string aPreId, string bUserId, int cPreStatus, out int errno, out string errmsg)
        {
            string sqlstatem = string.Format("CALL interface.p_hc_prescription('{0}','{1}',5)", aPreId, bUserId);
            using (OracleConnection conn = new OracleConnection(ConfigUtil.Instance.OracleConnectionString))
            {
                try
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand(sqlstatem, conn);
                    int rows = cmd.ExecuteNonQuery();
                    errno = 1;
                    errmsg = "OK";
                }
                catch (Exception ex)
                {
                    errno = 3;
                    errmsg = ex.Message;
                    ServerLog.Instance.MainLog.Error("贴标机回传失败;失败原因：" + ex.Message + ex.StackTrace);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        #endregion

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

        private void txtSDate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            try
            {
                StartTime = Convert.ToDateTime(e.NewValue);
                List<DsPrescriptionDetail> tpNums = _dsPrescriptionDetailBusiness.getNums(StartTime.ToString(), EndTime.ToString(), ConfigUtil.Instance.MachineNo).ToList();
                this.cbBatchID.ItemsSource = tpNums;
                this._currentOrgCateGory = new string[tpNums.Count];
                this.cbBatchID.Text = "";
                batchName = "";
                _currentSelectBatchNo.Clear();
                this.cbBatchID.Items.Refresh();
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Info("txtSDate_ValueChanged:" + ex.Message.ToString());
            }
        }
        /// <summary>
        /// 时间选择
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtEDate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            DateTime dateTemp = TimeUtil.GetTodayEnd();
            if (!string.IsNullOrWhiteSpace(this.txtSDate.Text))
            {
                dateTemp = (DateTime)txtSDate.Value;
                EndTime = Convert.ToDateTime(e.NewValue);
            }

            List<DsPrescriptionDetail> tpNums = _dsPrescriptionDetailBusiness.getNums(StartTime.ToString(), EndTime.ToString(), ConfigUtil.Instance.MachineNo).ToList();
            this.cbBatchID.ItemsSource = tpNums;
            this._currentOrgCateGory = new string[tpNums.Count];
            this.cbBatchID.Text = "";
            batchName = "";
            _currentSelectBatchNo.Clear();
            this.cbBatchID.Items.Refresh();
        }
    }
}
